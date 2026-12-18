namespace SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;

/// <summary>The limit on the equipment selector's animation the extractor reads.</summary>
public static partial class PauseSelectorFormat
{
    /// <summary>The most phases the cartridge decoder reads before the selector's animation stream must end: its terminator search limit.</summary>
    public const int MaximumPhases = 255;
}
