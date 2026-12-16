using System.Formats.Tar;
using System.IO.Compression;
using System.Threading;

namespace Game.Menus;

/// <summary>
/// Puts a newer release's game for Windows (its zip) or Linux (its tar.gz) in place of the running game's own files, in
/// the game's own folder, once the release key has vouched for the archive (<see cref="ReleaseCheck"/>): RESTART TO
/// UPDATE. Nothing but what the archive carries is touched: the assets the game made from the player's ROM, and the
/// copy of the ROM kept beside them, stay as they are.
/// </summary>
/// <remarks>
/// Windows lets no running program, nor a library it has loaded, be written over or deleted, but lets either be renamed:
/// so each file the archive replaces is first renamed aside, with <see cref="AsideSuffix"/>, and the new one moved into
/// its name. What was put aside is listed in <see cref="AsideList"/>, and deleted as the next game starts
/// (<see cref="ForgetAside"/>), the old one gone by then. Where any of that fails, every file is put back as it was.
/// </remarks>
public static class DesktopUpdate
{
    /// <summary>The folder of the game's own folder an archive is unpacked into, before its files are put in place.</summary>
    public const string Staging = ".rebirth-update";

    /// <summary>The file of the game's own folder that lists the files put aside, to be deleted as the next game starts.</summary>
    public const string AsideList = ".rebirth-update-aside.txt";

    /// <summary>What a file put aside is named, after its own name.</summary>
    public const string AsideSuffix = ".old";

    /// <summary>
    /// Unpacks <paramref name="archive"/>, a zip or a tar.gz, into <paramref name="staging"/>, emptied first: only files
    /// and folders, each within it (<see cref="UpdateRules.EntryPath"/>); on Linux, each file's leave to run as the
    /// archive gives it.
    /// </summary>
    /// <exception cref="InvalidDataException">The archive holds something other than files and folders, or a name that reaches outside.</exception>
    /// <exception cref="IOException">It could not be read or written.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancel"/> was cancelled.</exception>
    public static void Unpack(string archive, string staging, CancellationToken cancel)
    {
        if (Directory.Exists(staging))
            Directory.Delete(staging, recursive: true);
        Directory.CreateDirectory(staging);
        if (archive.EndsWith(".tar.gz", StringComparison.Ordinal))
        {
            using var gzip = new GZipStream(File.OpenRead(archive), CompressionMode.Decompress);
            using var reader = new TarReader(gzip);
            while (reader.GetNextEntry() is { } entry)
            {
                cancel.ThrowIfCancellationRequested();
                string target = Path.Join(staging, UpdateRules.EntryPath(entry.Name));
                if (entry.EntryType == TarEntryType.Directory)
                {
                    Directory.CreateDirectory(target);
                    continue;
                }

                if (entry.EntryType is not (TarEntryType.RegularFile or TarEntryType.V7RegularFile))
                    throw new InvalidDataException($"The update's archive holds {entry.Name}, which is no file or folder ({entry.EntryType}).");
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                entry.ExtractToFile(target, overwrite: false);
                if (!OperatingSystem.IsWindows())
                    File.SetUnixFileMode(target, entry.Mode);
            }

            return;
        }

        using ZipArchive zip = ZipFile.OpenRead(archive);
        foreach (ZipArchiveEntry entry in zip.Entries)
        {
            cancel.ThrowIfCancellationRequested();
            if (entry.FullName.EndsWith('/') || entry.FullName.EndsWith('\\'))
                continue;
            string target = Path.Join(staging, UpdateRules.EntryPath(entry.FullName));
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            entry.ExtractToFile(target, overwrite: false);
        }
    }

    /// <summary>
    /// Puts every file of <paramref name="staging"/> in its place in <paramref name="game"/>, the file there before put
    /// aside and listed in <see cref="AsideList"/>; then deletes <paramref name="staging"/>, as far as it can. Where a
    /// file cannot be put in place, or the list written, every file already put is taken back out and every file put
    /// aside put back, and the failure thrown.
    /// </summary>
    /// <exception cref="IOException">A file could not be put aside or in place, or the list written; the game's folder is as it was.</exception>
    /// <exception cref="UnauthorizedAccessException">The game's folder may not be written; it is as it was.</exception>
    public static void Swap(string staging, string game)
    {
        // Each file reached, what it put aside, and how many of them are in place: the last reached may not be.
        var placed = new List<(string Target, string? Aside)>();
        int inPlace = 0;
        try
        {
            foreach (string file in Directory.EnumerateFiles(staging, "*", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
            {
                string target = Path.Join(game, Path.GetRelativePath(staging, file));
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                string? aside = null;
                if (File.Exists(target))
                {
                    aside = target + AsideSuffix;
                    Move(target, aside);
                }

                placed.Add((target, aside));
                Move(file, target);
                inPlace++;
            }

            // Listed before the update counts as done: an aside never listed would never be deleted.
            File.AppendAllLines(Path.Join(game, AsideList),
                placed.Where(file => file.Aside is not null).Select(file => Path.GetRelativePath(game, file.Aside!)));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            Undo(placed, inPlace);
            throw;
        }

        try
        {
            Directory.Delete(staging, recursive: true);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // The update is in place; what is left of the staging goes as the next game starts (ForgetAside).
            Godot.GD.PrintErr($"An update's unpacking could not be deleted: {exception.Message}");
        }
    }

    /// <summary>
    /// Moves <paramref name="from"/> to <paramref name="to"/>, replacing it, tried again a few times a moment apart where
    /// Windows says another holds the file open: as a virus scanner does a moment after a file is written, or Godot does
    /// the running program while it reads a resource of the pack it carries.
    /// </summary>
    /// <exception cref="IOException">It still could not be moved.</exception>
    private static void Move(string from, string to)
    {
        for (int tries = 1; ; tries++)
        {
            try
            {
                File.Move(from, to, overwrite: true);
                return;
            }
            catch (IOException exception) when (tries < MoveTries && exception is not (FileNotFoundException or DirectoryNotFoundException))
            {
                Thread.Sleep(MoveWait);
            }
        }
    }

    /// <summary>How many times a file is tried to be moved, and how long apart, in milliseconds.</summary>
    private const int MoveTries = 10, MoveWait = 100;

    /// <summary>
    /// Takes back out the first <paramref name="inPlace"/> files of <paramref name="placed"/> that were put in place,
    /// and puts back every file put aside, last first; each step tried whatever came of the one before, so that one
    /// file that cannot be put back leaves the rest as they were.
    /// </summary>
    private static void Undo(List<(string Target, string? Aside)> placed, int inPlace)
    {
        for (int at = placed.Count - 1; at >= 0; at--)
        {
            (string target, string? aside) = placed[at];
            try
            {
                // A new file put in place is the staging's copy, not running: it may go.
                if (at < inPlace)
                    File.Delete(target);
                if (aside is not null)
                    Move(aside, target);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Godot.GD.PrintErr($"{target} could not be put back as it was: {exception.Message}");
            }
        }
    }

    /// <summary>
    /// As the game starts: deletes the files an update put aside (<see cref="Swap"/>), and an unpacking left part done.
    /// What cannot be deleted yet, as the game before may still be closing, stays listed for the next start. Nothing here
    /// ever stops the game starting: a failure is logged and leaves things for the next start.
    /// </summary>
    public static void ForgetAside(string game)
    {
        try
        {
            string staging = Path.Join(game, Staging);
            if (Directory.Exists(staging))
                Directory.Delete(staging, recursive: true);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            Godot.GD.PrintErr($"An update's unpacking left part done could not be deleted: {exception.Message}");
        }

        try
        {
            string list = Path.Join(game, AsideList);
            if (!File.Exists(list))
                return;
            var left = new List<string>();
            foreach (string name in File.ReadAllLines(list).Where(line => line.Length > 0).Distinct(StringComparer.Ordinal))
            {
                string relative;
                try
                {
                    // Only files put aside: what the list names is never trusted to reach past the game's folder.
                    relative = UpdateRules.EntryPath(name);
                }
                catch (InvalidDataException)
                {
                    continue;
                }

                if (!relative.EndsWith(AsideSuffix, StringComparison.Ordinal))
                    continue;
                try
                {
                    File.Delete(Path.Join(game, relative));
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    left.Add(name);
                }
            }

            if (left.Count == 0)
                File.Delete(list);
            else
                File.WriteAllLines(list, left);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            Godot.GD.PrintErr($"What an update put aside could not be deleted: {exception.Message}");
        }
    }
}
