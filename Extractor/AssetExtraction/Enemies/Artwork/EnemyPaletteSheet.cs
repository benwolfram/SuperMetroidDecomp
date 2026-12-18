using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Enemies.Artwork;

/// <summary>One enemy's sixteen-colour palette, which its sheets are coloured in (#1512).</summary>
public sealed partial class EnemyPaletteSheet
{
    /// <summary>The colours of an enemy palette: a complete four-bit OBJ palette, colour zero included.</summary>
    internal const int ColorCount = 16;

    /// <summary>Owned RGB5 palette entries in OBJ color-index order.</summary>
    internal readonly RgbColor[] colors;
    /// <summary>Keeps the sixteen colours.</summary>
    internal EnemyPaletteSheet(RgbColor[] colors) => this.colors = colors;

    /// <summary>The sixteen colours, colour zero first, which the enemy's sheets are coloured in where its graphics set loads them.</summary>
    public ReadOnlySpan<RgbColor> Colours => colors;
}
