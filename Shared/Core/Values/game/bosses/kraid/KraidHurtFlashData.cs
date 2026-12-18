namespace Rebirth.Values;

/// <summary>Kraid's flash on being hurt.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class KraidHurtFlashData
{
    /// <summary>How many updates pass before it.</summary>
    public int Wait { get; set; }

    /// <summary>Its steps.</summary>
    public List<KraidFlashStepData> Steps { get; set; } = [];
}
