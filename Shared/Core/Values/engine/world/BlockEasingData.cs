namespace Rebirth.Values;

/// <summary>What eases a block's contact, and how.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class BlockEasingData
{
    /// <summary>The equipment that eases it.</summary>
    public List<string> By { get; set; } = [];

    /// <summary>Its contact speed eased.</summary>
    public Pixels ContactSpeed { get; set; }

    /// <summary>Its moving contact speed eased.</summary>
    public Pixels MovingContactSpeed { get; set; }

    /// <summary>Its rise limit eased.</summary>
    public Pixels RiseLimit { get; set; }
}
