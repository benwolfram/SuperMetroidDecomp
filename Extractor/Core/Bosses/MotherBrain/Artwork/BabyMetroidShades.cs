using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Enemies.Corpses.Artwork;

namespace SuperMetroid.Core.Bosses.MotherBrain.Artwork;

/// <summary>
/// The shades the extractor pre-colours the Baby Metroid's encounter in (#1512): the colours its room's entry fades the victim
/// Sidehopper and the Baby Metroid to, and each phase of the Baby Metroid's membrane pulse.
/// </summary>
public static partial class BabyMetroidShades
{
    /// <summary>The Baby Metroid's membrane at pulse phase <paramref name="pulse"/> (#2259).</summary>
    public static PictureShade Membrane(BabyMetroidMembranePulse pulse) => new("shitroid-membrane", pulse.Step);
}
