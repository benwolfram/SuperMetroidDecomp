namespace Rebirth.Values;

/// <summary>How the window closes back onto the world's map.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SaveMapReturnData
{
    /// <summary>How many updates pass before it closes.</summary>
    public int SetupUpdates { get; set; }

    /// <summary>How far inside the screen it begins to close.</summary>
    public int Inset { get; set; }

    /// <summary>How many updates fewer it closes for than it opened.</summary>
    public int FewerUpdates { get; set; }
}
