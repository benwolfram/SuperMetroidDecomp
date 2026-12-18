using System.Globalization;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Makes the assets of Super Metroid Rebirth, the Godot game, from the player's own ROM: the one door by which the
/// program beside the Windows game and the Android game itself have them made.
/// </summary>
/// <remarks>
/// Everything behind the door runs in the invariant culture (<see cref="InvariantCulture"/>), whatever the
/// player's own is: what the extractor writes is the same on every machine.
/// </remarks>
public static partial class RebirthAssets
{
    /// <summary>
    /// Makes the assets from the ROM at <paramref name="rom"/> into the folder <paramref name="assets"/>, telling
    /// <paramref name="progress"/> how far it has come each time that changes. The ROM is read and never changed.
    /// </summary>
    /// <remarks>
    /// The folder holds all of the assets or is not touched: they are written into a folder beside it, named as it is
    /// with <c>.making</c> after, which takes its place only once every file is written. It is removed whatever happens,
    /// and one left by a run that was cut short is removed first; it lies beside the assets so that it is on the same
    /// storage, which on a handheld is the one place the game may write this much.
    /// </remarks>
    /// <param name="rom">The ROM file.</param>
    /// <param name="assets">The folder the game reads its assets from.</param>
    /// <param name="progress">Told how far the making has come, one report at a time, from whichever thread did the work.</param>
    /// <param name="refuseCopies">
    /// Whether the making fails on a picture drawn twice, with an error naming both (#1635, #4749): true where the
    /// extractor is worked on, false in the games, which make their assets on the player's machine and are spared the cost.
    /// </param>
    public static void Make(string rom, string assets, IProgress<RebirthAssetsProgress> progress, bool refuseCopies)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rom);
        ArgumentException.ThrowIfNullOrWhiteSpace(assets);
        ArgumentNullException.ThrowIfNull(progress);
        assets = Path.TrimEndingDirectorySeparator(Path.GetFullPath(assets));
        string making = assets + ".making";
        Remove(making);
        var tally = new Tally(progress);
        try
        {
            using (new InvariantCulture())
                EngineAssetWriter.Write(rom, making, tally, tally.Step, tally.Wrote, refuseCopies);
            Remove(assets);
            Directory.Move(making, assets);
        }
        finally
        {
            Remove(making);
        }
    }

    /// <summary>
    /// The words the game's setup shows while it has the assets made, in every language the assets are made in (#4834):
    /// one object of each language's words by name, under the language's name, each language's locale with them. The
    /// setup shows them before there are any assets to read words from.
    /// </summary>
    /// <exception cref="InvalidDataException">A translation the extractor carries lacks one of the setup's words, or has one the English has not.</exception>
    public static string SetupWords()
    {
        using var culture = new InvariantCulture();
        var data = new Rebirth.Json.JsonWriter();
        data.BeginObject();
        foreach ((string language, SortedDictionary<string, string> words) in EngineAssetWriter.SetupWordsByLanguage())
        {
            data.Name(language);
            data.BeginObject();
            foreach ((string name, string text) in words)
            {
                data.Name(name);
                data.String(text);
            }

            data.EndObject();
        }

        data.EndObject();
        return data.ToString();
    }

    /// <summary>The name, among the setup's words (<see cref="SetupWords"/>), of the words that say why <paramref name="refusal"/> refused the file.</summary>
    public static string RefusalWords(Cartridge.UnsupportedCartridgeException refusal)
    {
        using var culture = new InvariantCulture();
        return EngineAssetWriter.RefusalWords(refusal);
    }

    /// <summary>
    /// What tells the assets one extractor makes from another's (#4566): the identity of this code and of the shared
    /// library it decodes the cartridge with, with the encoder and generators they run, and of the old game's code they
    /// read their definitions from, as their tokens are, and of the data the shared library carries in itself, byte for
    /// byte. Assets made under another are to be made again. It is the same for the same code however it is built: an
    /// assembly's own identity changes with every build of it.
    /// </summary>
    public static string Version { get; } =
        $"{CodeIdentity.Value} {AssetExtraction.CodeIdentity.Value} {Core.CodeIdentity.Value} {CarriedData()}";

    /// <summary>
    /// The SHA-256, in hexadecimal, of the names and bytes of every resource the shared library and this one carry in
    /// themselves: the shared library's data and this one's translations (#4834).
    /// </summary>
    private static string CarriedData()
    {
        var hash = new Sha256Hash();
        foreach (System.Reflection.Assembly carrier in (System.Reflection.Assembly[])[typeof(DecodedCartridge).Assembly, typeof(RebirthAssets).Assembly])
        {
            foreach (string name in carrier.GetManifestResourceNames().Order(StringComparer.Ordinal))
            {
                hash.Append(System.Text.Encoding.UTF8.GetBytes(name + "\0"));
                using Stream resource = carrier.GetManifestResourceStream(name) ?? throw new InvalidOperationException($"The extractor's resource {name} could not be opened.");
                using var bytes = new MemoryStream();
                resource.CopyTo(bytes);
                hash.Append(bytes.ToArray());
            }
        }

        return Convert.ToHexStringLower(hash.Finish());
    }

    /// <summary>Removes a folder and all in it, if it is there.</summary>
    private static void Remove(string folder)
    {
        if (Directory.Exists(folder))
            Directory.Delete(folder, recursive: true);
    }

    /// <summary>
    /// The invariant culture as the current one while it is held, the caller's put back after, as it is held behind every
    /// door that runs the extractor's code. What the extractor writes is read by the game in the invariant culture, so a
    /// player's own culture may change none of it: in Norwegian, a negative number is written with a minus sign the game
    /// cannot read (#5215). The culture flows to every thread and task the work starts, and the extractor's own statics
    /// are first reached behind a door, so they are made in it too.
    /// </summary>
    private readonly ref struct InvariantCulture : IDisposable
    {
        private readonly CultureInfo _caller;

        /// <summary>Makes the invariant culture the current one.</summary>
        public InvariantCulture()
        {
            _caller = CultureInfo.CurrentCulture;
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        }

        /// <summary>Puts the caller's culture back.</summary>
        public void Dispose() => CultureInfo.CurrentCulture = _caller;
    }

    /// <summary>
    /// Keeps how far a making has come and tells its watcher each time that changes, one report at a time however
    /// many threads are at work. It is the listener the writing names its parts to.
    /// </summary>
    private sealed partial class Tally(IProgress<RebirthAssetsProgress> progress) : IProgress<string>
    {
        /// <summary>Taken around each change and its report.</summary>
        private readonly Lock _gate = new();
        private string _doing = "";
        private int _part;
        private int _files;

        /// <summary>Takes the part of the writing now starting.</summary>
        public void Report(string value)
        {
            lock (_gate)
            {
                _doing = value;
                _part++;
                Tell();
            }
        }

        /// <summary>Takes a step of the writing that begins no part (<see cref="EngineAudio.Steps"/>).</summary>
        internal void Step()
        {
            lock (_gate)
            {
                _part++;
                // A step taken before the first part is begun is told with that part: there are no words for it yet.
                if (_doing.Length > 0)
                    Tell();
            }
        }

        /// <summary>Takes how many files have been written.</summary>
        internal void Wrote(int files)
        {
            lock (_gate)
            {
                // A picture's file written again tells the count as it was when it was given, which others may be past.
                _files = Math.Max(_files, files);
                Tell();
            }
        }

        private void Tell() => progress.Report(new RebirthAssetsProgress { Doing = _doing, Part = _part, Parts = EngineAssetWriter.PartCount, Files = _files });
    }
}
