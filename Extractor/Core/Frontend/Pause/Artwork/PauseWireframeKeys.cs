namespace SuperMetroid.Core.Frontend.Pause.Artwork;

/// <summary>
/// The written key of each <see cref="PauseWireframe"/> (#2520, #2560): its suit's key and its boots' key, each
/// written out so renaming a member never changes a name the assets or an extracted document spells it by.
/// </summary>
internal static partial class PauseWireframeKeys
{
    /// <summary>Each wireframe suit's written key.</summary>
    internal static WrittenKeys<PauseWireframeSuit> Suits { get; } = new(new Dictionary<PauseWireframeSuit, string>
    {
        [PauseWireframeSuit.PowerSuit] = "PowerSuit",
        [PauseWireframeSuit.VariaSuit] = "VariaSuit",
    });

    /// <summary>Each wireframe boots' written key.</summary>
    internal static WrittenKeys<PauseWireframeBoots> Boots { get; } = new(new Dictionary<PauseWireframeBoots, string>
    {
        [PauseWireframeBoots.RegularBoots] = "RegularBoots",
        [PauseWireframeBoots.HiJumpBoots] = "HiJumpBoots",
    });

    /// <summary>The written key of <paramref name="wireframe"/>: its suit's key, a dot, and its boots' key.</summary>
    internal static string Of(PauseWireframe wireframe) => $"{Suits.Of(wireframe.Suit)}.{Boots.Of(wireframe.Boots)}";
}
