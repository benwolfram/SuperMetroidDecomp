namespace Rebirth.Values;

/// <summary>A step of the flash of Samus's death.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DeathFlashStepData
{
    /// <summary>The step of her death's colours shown.</summary>
    public int Shade { get; set; }

    /// <summary>How many updates it shows for.</summary>
    public int Updates { get; set; }
}
