namespace Rebirth.Values;

/// <summary>How the saved game is loaded from the map.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SaveMapLoadData
{
    /// <summary>How many updates pass before the fade.</summary>
    public int PreludeUpdates { get; set; }

    /// <summary>How many updates the screen is black after it.</summary>
    public int BlackUpdates { get; set; }
}
