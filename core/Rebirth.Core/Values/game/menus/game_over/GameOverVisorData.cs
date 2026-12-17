namespace Rebirth.Values;

/// <summary>How the visor lights the game over page, with the VISOR HUD: the reach of the larva's egg and the cursor, in pixels, and its pace while play is its own.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class GameOverVisorData
{
    /// <summary>How far either side of the larva's place its egg reaches.</summary>
    public int EggHalfWidth { get; set; }

    /// <summary>How far above the larva's place its egg begins.</summary>
    public int EggAbove { get; set; }

    /// <summary>How tall its egg is.</summary>
    public int EggHeight { get; set; }

    /// <summary>How far the cursor's picture reaches from its place each way.</summary>
    public int CursorReach { get; set; }

    /// <summary>How many updates apart its lines power on, at the visor's own pace.</summary>
    public double LinesApart { get; set; }

    /// <summary>How many updates a line takes until its flare has all but settled.</summary>
    public double SettledUpdates { get; set; }
}
