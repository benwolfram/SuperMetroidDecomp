namespace SuperMetroid.Core.Frontend.CeresCinematics.Artwork;

/// <summary>One editable initial screen placement for a fixed rear-view Ceres actor; coordinates are signed screen pixels, not motion parameters.</summary>
public sealed partial record CeresFlightActorPlacement
{
    /// <summary>The actor the placement places, by what it shows (#1768): its written key, not an editable animation or behavior selector.</summary>
    public required CeresRearViewActorRole Role { get; init; }
    /// <summary>The actor's starting screen X, in whole pixels: negative lies left of the screen (#1627).</summary>
    public required int X { get; init; }
    /// <summary>The actor's starting screen Y, in whole pixels: negative lies above the screen (#1627).</summary>
    public required int Y { get; init; }
}
