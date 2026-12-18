namespace Rebirth.Values;

/// <summary>Crocomire's volley of spit.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class CrocomireVolleyData
{
    /// <summary>How far it reaches.</summary>
    public int Reach { get; set; }

    /// <summary>Its gradients.</summary>
    public List<int> Gradients { get; set; } = [];
}
