using SuperMetroid.Core.Enemies;

namespace SuperMetroid.Core.Bosses.Torizo;

/// <summary>
/// The reactions of the Torizos's own that its frames' hitboxes name (#1759). Only the Torizos's handlers tell them apart; a
/// definition names only the engine's shared reactions.
/// </summary>
internal static partial class TorizoReactions
{
    /// <summary>The Torizos' touch reaction.</summary>
    internal static EnemyReaction Touch => SpeciesOwnReactions.TorizoTouch;

    /// <summary>Bomb Torizo's shot reaction, which Golden Torizo's ordinary body hitboxes also name.</summary>
    internal static EnemyReaction Shot => SpeciesOwnReactions.TorizoShot;

    /// <summary>The shot reaction of the frames that stand up and sit down.</summary>
    internal static EnemyReaction StandUpSitDownShot { get; } = EnemyReaction.OfSpecies("Torizo.StandUpSitDownShot");
}
