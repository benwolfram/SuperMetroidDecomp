namespace SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;

/// <summary>The ending's colour resources the extractor decodes from the cartridge (#1544).</summary>
public enum EndingPaletteId
{
    /// <summary>256-color image extracted for the initial escape view and its atmospheric cloud sprites.</summary>
    Escape,
    /// <summary>256-color reward-scene image; post-credits restoration preserves colors 0 through 3.</summary>
    PostCredits,
    /// <summary>256-color resource whose first 128 colors supply the scrolling credits backgrounds and text.</summary>
    Credits,
    /// <summary>256-color resource whose background and sprite halves are loaded separately during destruction and flyaway scenes.</summary>
    Explosion,
    /// <summary>16 background colors restored at colour index 80 for the final gunship view before the operation text.</summary>
    FinalGunship,
    /// <summary>16 colors initially loaded into sprite palette 7 for the assembling logo.</summary>
    LogoInitial,
    /// <summary>Sixteen successive background and sprite palette pairs of the logo crossfade, flattened as [step][background then sprites][16 colors].</summary>
    LogoCrossfade,
}
