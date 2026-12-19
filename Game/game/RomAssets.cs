#if GODOT_ANDROID
using Engine.Content;
using Made = global::SuperMetroid.AssetExtraction.Engine.RebirthAssets;
using MadeProgress = global::Rebirth.Values.RebirthAssetsProgress;

namespace Game;

/// <summary>
/// Makes this game's assets from the player's own ROM, on the device. A handheld has no computer beside it to make
/// them on, so the Android game carries the asset extractor and has it make them. This is the one place the game
/// touches the extractor, and it is built into the Android game alone.
/// </summary>
public sealed class RomAssets : ExtractorAssets
{
    /// <inheritdoc/>
    public override string Version => Made.Version;

    /// <inheritdoc/>
    protected override IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> SetupWords() => Made.SetupWords();

    /// <inheritdoc/>
    public override void Make(string source, string folder, Engine.Shared.GameText words, IProgress<MakingProgress> steps)
    {
        try
        {
            Made.Make(source, folder, new Told(new Bar(words, steps)), refuseCopies: false);
        }
        catch (global::SuperMetroid.AssetExtraction.Cartridge.UnsupportedCartridgeException notTheRom)
        {
            throw new WrongSourceException(words.Get(Made.RefusalWords(notTheRom)));
        }
        finally
        {
            // What the making held, gigabytes of it, goes back to the device before the game plays on in the same process:
            // any other collection keeps the memory for the game's own use, and Android ends the game to have it (#4898).
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Aggressive, blocking: true, compacting: true);
        }
    }

    /// <summary>Hands the extractor's reports to the bar.</summary>
    private sealed class Told(Bar bar) : IProgress<MadeProgress>
    {
        /// <inheritdoc/>
        public void Report(MadeProgress value) => bar.Report(value.Doing, value.Part, value.Parts, value.Files);
    }
}
#endif
