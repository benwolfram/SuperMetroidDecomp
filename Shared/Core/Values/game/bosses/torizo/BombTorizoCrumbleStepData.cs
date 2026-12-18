namespace Rebirth.Values;

/// <summary>One step of the Bomb Torizo's hand crumbling.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class BombTorizoCrumbleStepData
{
    /// <summary>The picture shown.</summary>
    public string Picture { get; set; } = "";

    /// <summary>How many updates it lasts.</summary>
    public int Updates { get; set; }

    /// <summary>The fragment that falls from it, by name.</summary>
    public string Fragment { get; set; } = "";
}
