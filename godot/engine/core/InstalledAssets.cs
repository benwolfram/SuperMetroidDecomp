using System.IO.Compression;
using System.IO.Enumeration;
using Engine.Content;
using Engine.Shared;

namespace Engine.Core;

/// <summary>
/// The assets installed in a folder, as a game's <see cref="AssetsMaker"/> makes them: whether they have to be made, the
/// file they are made from, kept beside the folder, and the making itself, which notes the maker's version once it is
/// done. Both ways an exported game's assets are made go through it: the setup screen (<see cref="AssetsSetup"/>) and
/// the step a launcher runs without a window (<see cref="AssetsPreparation"/>).
/// </summary>
/// <remarks>
/// Beside the folder it keeps two files, named as the folder is: one with <c>.source</c> after, the file the assets are
/// made from, and one with <c>.made</c> after, the version of the maker the assets there were made by.
/// </remarks>
public sealed class InstalledAssets
{
    /// <summary>The assets in <paramref name="folder"/>, made by <paramref name="maker"/>.</summary>
    public InstalledAssets(AssetsMaker maker, string folder)
    {
        ArgumentNullException.ThrowIfNull(maker);
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        (Maker, Folder) = (maker, folder);
    }

    /// <summary>How the assets are made.</summary>
    public AssetsMaker Maker { get; }

    /// <summary>The folder the game reads its assets from.</summary>
    public string Folder { get; }

    /// <summary>The file that says which version of the maker made the assets: the folder's name, <c>.made</c> after.</summary>
    public string MadeFile => Folder + ".made";

    /// <summary>The kept file the assets are made from: the folder's name, <c>.source</c> after.</summary>
    public string SourceFile => Folder + ".source";

    /// <summary>
    /// Whether the assets have to be made before the game can begin: there are none, or those there were made by
    /// another version of the maker.
    /// </summary>
    public bool IsNeeded => !Directory.Exists(Folder) || !File.Exists(MadeFile) || File.ReadAllText(MadeFile) != Maker.Version;

    /// <summary>Whether a file to make the assets from is kept.</summary>
    public bool HasSource => File.Exists(SourceFile);

    /// <summary>Whether the kept file holds <paramref name="source"/>.</summary>
    public bool Keeps(byte[] source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return HasSource && File.ReadAllBytes(SourceFile).AsSpan().SequenceEqual(Unzipped(source));
    }

    /// <summary>Keeps <paramref name="source"/> as the file the assets are made from, in place of any kept before.</summary>
    public void Keep(byte[] source)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source.Length == 0)
            throw new ArgumentException("A file to make the assets from has something in it.", nameof(source));
        File.WriteAllBytes(SourceFile, Unzipped(source));
    }

    /// <summary>The file chooser's name for a zip, which may be chosen as well as the maker's own files.</summary>
    public const string ZipFilter = "*.zip";

    /// <summary>The most a file taken out of a zip may hold, so a zip that unpacks to far more is not unpacked.</summary>
    private const long MostUnzipped = 64L << 20;

    /// <summary>
    /// The file the assets are made from in <paramref name="source"/>: when it is a zip holding one file the maker's
    /// <see cref="AssetsMaker.Filters"/> name (or holding only one file), that file; otherwise <paramref name="source"/>
    /// as it is, for the maker to make from or refuse.
    /// </summary>
    private byte[] Unzipped(byte[] source)
    {
        if (!source.AsSpan().StartsWith("PK\u0003\u0004"u8))
            return source;
        try
        {
            using var zip = new ZipArchive(new MemoryStream(source), ZipArchiveMode.Read);
            ZipArchiveEntry[] files = [.. zip.Entries.Where(entry => !entry.FullName.EndsWith('/'))];
            ZipArchiveEntry[] named = [.. files.Where(entry => Maker.Filters.Any(filter => FileSystemName.MatchesSimpleExpression(filter, entry.Name)))];
            ZipArchiveEntry? file = named.Length == 1 ? named[0] : files.Length == 1 ? files[0] : null;
            if (file is null || file.Length is 0 or > MostUnzipped)
                return source;
            using var unzipped = new MemoryStream((int)file.Length);
            using (Stream stream = file.Open())
                stream.CopyTo(unzipped);
            return unzipped.ToArray();
        }
        catch (InvalidDataException)
        {
            return source;
        }
    }

    /// <summary>
    /// Makes the assets from the kept file, telling <paramref name="steps"/> how far it has come in <paramref name="words"/>, and notes the maker's
    /// version once they are all there. What notes them made goes first, so that from here until the making ends they
    /// are no version's. A kept file the maker cannot make them from is not kept to be tried again.
    /// </summary>
    /// <exception cref="WrongSourceException">The kept file is not one the assets can be made from.</exception>
    public void Make(GameText words, IProgress<MakingProgress> steps)
    {
        ArgumentNullException.ThrowIfNull(words);
        ArgumentNullException.ThrowIfNull(steps);
        if (!HasSource)
            throw new InvalidOperationException($"No file is kept to make the assets from: {SourceFile}");
        File.Delete(MadeFile);
        try
        {
            Maker.Make(SourceFile, Folder, words, steps);
        }
        catch (WrongSourceException)
        {
            File.Delete(SourceFile);
            throw;
        }

        File.WriteAllText(MadeFile, Maker.Version);
    }
}
