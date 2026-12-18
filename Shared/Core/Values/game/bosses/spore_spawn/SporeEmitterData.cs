namespace Rebirth.Values;

/// <summary>A place Spore Spawn's spores are emitted from.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SporeEmitterData
{
    /// <summary>How far across it lies from Spore Spawn's place.</summary>
    public int X { get; set; }

    /// <summary>How far down it lies from Spore Spawn's place.</summary>
    public int Y { get; set; }

    /// <summary>The way its spores drift: "left" or "right".</summary>
    public string Drift { get; set; } = "";
}
