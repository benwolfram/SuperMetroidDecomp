namespace Rebirth.Values;

/// <summary>A power of Samus's body: the harm it does, and its kinds of hit.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class BodyPowerData
{
    /// <summary>The damage it does.</summary>
    public int Damage { get; set; }

    /// <summary>Its kinds of hit.</summary>
    public List<string> Kinds { get; set; } = [];
}
