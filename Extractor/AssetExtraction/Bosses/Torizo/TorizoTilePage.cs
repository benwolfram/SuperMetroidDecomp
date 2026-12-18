namespace SuperMetroid.AssetExtraction.Bosses.Torizo;

/// <summary>The pages of extracted Torizo characters, in the extracted manifest and content-hash order.</summary>
internal enum TorizoTilePage
{
    /// <summary>Characters shared by the death and recovery swaps.</summary>
    SharedDeath,
    /// <summary>The four stages of the eyes' glow, which the Torizos copy as their eyes light up.</summary>
    StatueCrumble,
    /// <summary>Left-facing attack and death characters.</summary>
    LeftAttack,
    /// <summary>Right-facing attack and death characters.</summary>
    RightAttack,
    /// <summary>Golden Torizo's awakening characters.</summary>
    GoldenAwakening,
    /// <summary>Golden Torizo's alternate left attack characters.</summary>
    GoldenLeftAttack,
    /// <summary>Golden Torizo's alternate right attack characters.</summary>
    GoldenRightAttack,
    /// <summary>Bomb Torizo's PLM-shown Chozo debris characters.</summary>
    ChozoDebris,
}
