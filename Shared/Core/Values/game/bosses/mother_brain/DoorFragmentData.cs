namespace Rebirth.Values;

/// <summary>One fragment of the door of Mother Brain's room breaking for the escape.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DoorFragmentData
{
    /// <summary>How far down it lies.</summary>
    public int Down { get; set; }

    /// <summary>Its speed up.</summary>
    public Pixels Rise { get; set; }
}
