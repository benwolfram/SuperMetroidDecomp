using System.Formats.Tar;
using System.IO.Compression;
using System.Threading;
using Engine.Tests;
using Game.Menus;

namespace Game.Tests;

/// <summary>Checks of RESTART TO UPDATE on Windows and Linux: a release's archive unpacked, put in place of the game's files, and what it put aside deleted.</summary>
public sealed class DesktopUpdateChecks
{
    /// <summary>A folder of its own for one check, deleted after.</summary>
    private static string Folder() => Directory.CreateDirectory(Path.Join(Path.GetTempPath(), $"rebirth-update-{Guid.NewGuid():N}")).FullName;

    /// <summary>A zip's files are unpacked within the staging folder, folders made as they are named.</summary>
    [Check]
    public void AZipIsUnpackedWithinItsFolder()
    {
        string root = Folder();
        try
        {
            string archive = Path.Join(root, "game.zip");
            using (ZipArchive zip = ZipFile.Open(archive, ZipArchiveMode.Create))
            {
                using (var writer = new StreamWriter(zip.CreateEntry("SuperMetroidRebirth.exe").Open()))
                    writer.Write("new game");
                using (var writer = new StreamWriter(zip.CreateEntry("data/Engine.dll").Open()))
                    writer.Write("new engine");
            }

            string staging = Path.Join(root, "staging");
            DesktopUpdate.Unpack(archive, staging, CancellationToken.None);
            Expect.Equal("new game", File.ReadAllText(Path.Join(staging, "SuperMetroidRebirth.exe")));
            Expect.Equal("new engine", File.ReadAllText(Path.Join(staging, "data", "Engine.dll")));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    /// <summary>A zip naming a file above its folder is refused, and nothing is written there.</summary>
    [Check]
    public void AZipReachingOutsideIsRefused()
    {
        string root = Folder();
        try
        {
            string archive = Path.Join(root, "game.zip");
            using (ZipArchive zip = ZipFile.Open(archive, ZipArchiveMode.Create))
            using (var writer = new StreamWriter(zip.CreateEntry("../outside.txt").Open()))
                writer.Write("escaped");
            Expect.Throws<InvalidDataException>(() => DesktopUpdate.Unpack(archive, Path.Join(root, "staging"), CancellationToken.None));
            Expect.False(File.Exists(Path.Join(root, "outside.txt")));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    /// <summary>A tar.gz's files are unpacked, each program's leave to run kept; a link in one is refused.</summary>
    [Check]
    public void ATarKeepsLeaveToRunAndHoldsNoLinks()
    {
        string root = Folder();
        try
        {
            string archive = Path.Join(root, "game.tar.gz");
            WriteTar(archive, writer =>
            {
                writer.WriteEntry(new PaxTarEntry(TarEntryType.Directory, "data") { Mode = (UnixFileMode)0b111_101_101 });
                writer.WriteEntry(new PaxTarEntry(TarEntryType.RegularFile, "SuperMetroidRebirth.x86_64")
                {
                    Mode = (UnixFileMode)0b111_101_101, DataStream = new MemoryStream("new game"u8.ToArray()),
                });
                writer.WriteEntry(new PaxTarEntry(TarEntryType.RegularFile, "data/notes.txt")
                {
                    Mode = (UnixFileMode)0b110_100_100, DataStream = new MemoryStream("notes"u8.ToArray()),
                });
            });
            string staging = Path.Join(root, "staging");
            DesktopUpdate.Unpack(archive, staging, CancellationToken.None);
            Expect.Equal("new game", File.ReadAllText(Path.Join(staging, "SuperMetroidRebirth.x86_64")));
            Expect.Equal("notes", File.ReadAllText(Path.Join(staging, "data", "notes.txt")));
            if (!OperatingSystem.IsWindows())
            {
                Expect.True(File.GetUnixFileMode(Path.Join(staging, "SuperMetroidRebirth.x86_64")).HasFlag(UnixFileMode.UserExecute));
                Expect.False(File.GetUnixFileMode(Path.Join(staging, "data", "notes.txt")).HasFlag(UnixFileMode.UserExecute));
            }

            string linked = Path.Join(root, "linked.tar.gz");
            WriteTar(linked, writer => writer.WriteEntry(new PaxTarEntry(TarEntryType.SymbolicLink, "SuperMetroidRebirth.x86_64") { LinkName = "/bin/sh" }));
            Expect.Throws<InvalidDataException>(() => DesktopUpdate.Unpack(linked, Path.Join(root, "staging2"), CancellationToken.None));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    /// <summary>
    /// Each file unpacked takes its place in the game's folder, the file before put aside and listed; the next start
    /// deletes what was put aside, and the list, and leaves the player's own files alone.
    /// </summary>
    [Check]
    public void TheNewGameTakesTheOldOnesPlaceAndTheOldIsDeletedNextStart()
    {
        string root = Folder();
        try
        {
            string game = Path.Join(root, "game"), staging = Path.Join(game, DesktopUpdate.Staging);
            Directory.CreateDirectory(Path.Join(staging, "data"));
            File.WriteAllText(Path.Join(game, "SuperMetroidRebirth.exe"), "old game");
            File.WriteAllText(Path.Join(game, "rom.sfc"), "the player's own");
            File.WriteAllText(Path.Join(staging, "SuperMetroidRebirth.exe"), "new game");
            File.WriteAllText(Path.Join(staging, "data", "Engine.dll"), "new engine");

            DesktopUpdate.Swap(staging, game);
            Expect.Equal("new game", File.ReadAllText(Path.Join(game, "SuperMetroidRebirth.exe")));
            Expect.Equal("new engine", File.ReadAllText(Path.Join(game, "data", "Engine.dll")));
            Expect.Equal("old game", File.ReadAllText(Path.Join(game, "SuperMetroidRebirth.exe" + DesktopUpdate.AsideSuffix)));
            Expect.False(Directory.Exists(staging));

            DesktopUpdate.ForgetAside(game);
            Expect.False(File.Exists(Path.Join(game, "SuperMetroidRebirth.exe" + DesktopUpdate.AsideSuffix)));
            Expect.False(File.Exists(Path.Join(game, DesktopUpdate.AsideList)));
            Expect.Equal("the player's own", File.ReadAllText(Path.Join(game, "rom.sfc")));
            Expect.Equal("new game", File.ReadAllText(Path.Join(game, "SuperMetroidRebirth.exe")));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    /// <summary>Where a file cannot be put in place, every file is put back as it was, and the failure thrown.</summary>
    [Check]
    public void AFailedSwapLeavesTheGameAsItWas()
    {
        string root = Folder();
        try
        {
            string game = Path.Join(root, "game"), staging = Path.Join(root, "staging");
            Directory.CreateDirectory(staging);
            Directory.CreateDirectory(Path.Join(game, "x"));
            File.WriteAllText(Path.Join(game, "a.exe"), "old game");
            File.WriteAllText(Path.Join(staging, "a.exe"), "new game");
            File.WriteAllText(Path.Join(staging, "b.dll"), "new library");
            // A folder stands where the archive's last file goes, so it cannot be put in place.
            File.WriteAllText(Path.Join(staging, "x"), "blocked");

            Expect.Throws<IOException>(() => DesktopUpdate.Swap(staging, game));
            Expect.Equal("old game", File.ReadAllText(Path.Join(game, "a.exe")));
            Expect.False(File.Exists(Path.Join(game, "a.exe" + DesktopUpdate.AsideSuffix)));
            Expect.False(File.Exists(Path.Join(game, "b.dll")));
            Expect.False(File.Exists(Path.Join(game, DesktopUpdate.AsideList)));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    /// <summary>The list of what was put aside deletes nothing it names outside the game's folder, nor any file not put aside.</summary>
    [Check]
    public void TheAsideListDeletesOnlyWhatWasPutAside()
    {
        string root = Folder();
        try
        {
            string game = Path.Join(root, "game");
            Directory.CreateDirectory(game);
            File.WriteAllText(Path.Join(root, "outside.old"), "not the game's");
            File.WriteAllText(Path.Join(game, "save.dat"), "the player's");
            File.WriteAllLines(Path.Join(game, DesktopUpdate.AsideList), ["../outside.old", "save.dat", Path.Join(root, "outside.old")]);
            DesktopUpdate.ForgetAside(game);
            Expect.True(File.Exists(Path.Join(root, "outside.old")));
            Expect.True(File.Exists(Path.Join(game, "save.dat")));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    /// <summary>Where the list of what was put aside cannot be written, the update is undone, and the game is as it was.</summary>
    [Check]
    public void AnUpdateWhoseListCannotBeWrittenIsUndone()
    {
        string root = Folder();
        try
        {
            string game = Path.Join(root, "game"), staging = Path.Join(root, "staging");
            Directory.CreateDirectory(staging);
            // A folder where the list goes: it cannot be written.
            Directory.CreateDirectory(Path.Join(game, DesktopUpdate.AsideList));
            File.WriteAllText(Path.Join(game, "a.exe"), "old game");
            File.WriteAllText(Path.Join(staging, "a.exe"), "new game");

            Expect.Throws<UnauthorizedAccessException>(() => DesktopUpdate.Swap(staging, game));
            Expect.Equal("old game", File.ReadAllText(Path.Join(game, "a.exe")));
            Expect.False(File.Exists(Path.Join(game, "a.exe" + DesktopUpdate.AsideSuffix)));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    /// <summary>
    /// Two updates before a start that deletes what the first put aside: the second puts the first's new game aside in
    /// the old one's place, and the start after deletes it once.
    /// </summary>
    [Check]
    public void TwoUpdatesBeforeAStartEachPutTheirOwnAside()
    {
        string root = Folder();
        try
        {
            string game = Path.Join(root, "game");
            Directory.CreateDirectory(game);
            File.WriteAllText(Path.Join(game, "a.exe"), "1");
            foreach (string version in new[] { "2", "3" })
            {
                string staging = Path.Join(game, DesktopUpdate.Staging);
                Directory.CreateDirectory(staging);
                File.WriteAllText(Path.Join(staging, "a.exe"), version);
                DesktopUpdate.Swap(staging, game);
            }

            Expect.Equal("3", File.ReadAllText(Path.Join(game, "a.exe")));
            Expect.Equal("2", File.ReadAllText(Path.Join(game, "a.exe" + DesktopUpdate.AsideSuffix)));
            DesktopUpdate.ForgetAside(game);
            Expect.False(File.Exists(Path.Join(game, "a.exe" + DesktopUpdate.AsideSuffix)));
            Expect.False(File.Exists(Path.Join(game, DesktopUpdate.AsideList)));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    /// <summary>A start whose list of what was put aside cannot be read starts all the same, and an unpacking left part done goes.</summary>
    [Check]
    public void AStartNeverFailsOnWhatAnUpdateLeft()
    {
        string root = Folder();
        try
        {
            string game = Path.Join(root, "game");
            Directory.CreateDirectory(Path.Join(game, DesktopUpdate.AsideList));
            Directory.CreateDirectory(Path.Join(game, DesktopUpdate.Staging, "data"));
            DesktopUpdate.ForgetAside(game);
            Expect.False(Directory.Exists(Path.Join(game, DesktopUpdate.Staging)));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private static void WriteTar(string path, Action<TarWriter> entries)
    {
        using FileStream file = File.Create(path);
        using var gzip = new GZipStream(file, CompressionLevel.Fastest);
        using var writer = new TarWriter(gzip, TarEntryFormat.Pax);
        entries(writer);
    }
}
