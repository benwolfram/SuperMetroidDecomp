namespace Rebirth.Values;

/// <summary>One step of Kraid's flash on being hurt.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class KraidFlashStepData
{
    /// <summary>Whether he is shown hurt in it.</summary>
    public bool Hurt { get; set; }

    /// <summary>How many updates it lasts.</summary>
    public int Updates { get; set; }
}
