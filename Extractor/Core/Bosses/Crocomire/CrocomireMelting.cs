using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.BossBodies;
using SuperMetroid.Core.Bosses.Crocomire.Artwork;
using SuperMetroid.Core.Rooms;

namespace SuperMetroid.Core.Bosses.Crocomire;

/// <summary>Crocomire melting in the acid: the melt images and the dissolve passes.</summary>
internal sealed partial class CrocomireMelting
{
    /// <summary>
    /// The updates of one round of <paramref name="pass"/>'s bands: its image's six bands, one an update, and for the bare
    /// skull an update after them that shows none.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="pass"/> is not a melt image.</exception>
    internal static int BandRound(CrocomireMeltingIllustration pass) => pass switch
    {
        CrocomireMeltingIllustration.Flesh => CrocomireMeltingDefinitions.FirstPassBandRound,
        CrocomireMeltingIllustration.BareSkull => CrocomireMeltingDefinitions.SecondPassBandRound,
        _ => throw new ArgumentOutOfRangeException(nameof(pass), pass, $"Undefined {nameof(CrocomireMeltingIllustration)}."),
    };
}
