namespace SuperMetroid.Core.Frontend.CeresCinematics.Artwork;

/// <summary>
/// Editable actor placements unique to the destruction of Ceres and the following Zebes reveal. The Ceres source artwork,
/// the flight's map slices, the destruction's maps and the Zebes reveal's layout and source artwork are the extractor's, which
/// pictures the floor and the planet from them (#1467, #1616).
/// </summary>
public sealed partial class CeresDestructionArtwork
{
    /// <summary>Retains the actor placements the extractor validated.</summary>
    internal CeresDestructionArtwork(CeresRevealActorPlacements revealActors, CeresDestructionActorPlacements destructionActors)
    {
        RevealActors = revealActors;
        DestructionActors = destructionActors;
    }

    /// <summary>Initial screen-pixel placements of the six Zebes-reveal actors; animations, slide acceleration, deletion, and phase transitions are the cinematic's own behavior.</summary>
    public CeresRevealActorPlacements RevealActors { get; }
    /// <summary>Initial screen-pixel placements of the three persistent destruction-background actors; their motion round the drift loop is not editable through this layout.</summary>
    public CeresDestructionActorPlacements DestructionActors { get; }
}
