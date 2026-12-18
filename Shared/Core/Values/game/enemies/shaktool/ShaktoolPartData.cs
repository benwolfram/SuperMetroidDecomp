namespace Rebirth.Values;

/// <summary>One part of Shaktool.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ShaktoolPartData
{
    /// <summary>The angle it starts at.</summary>
    public int Angle { get; set; }

    /// <summary>The turn it starts with.</summary>
    public int Turn { get; set; }

    /// <summary>Its look.</summary>
    public string Look { get; set; } = "";

    /// <summary>Its bob.</summary>
    public string Bob { get; set; } = "";
}
