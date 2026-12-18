namespace Rebirth.Values;

/// <summary>The speeds an eye door's sweat is launched at, facing each way.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class EyeDoorLaunchData
{
    /// <summary>Its speed facing left.</summary>
    public FinePoint Left { get; set; } = new();

    /// <summary>Its speed facing right.</summary>
    public FinePoint Right { get; set; } = new();
}
