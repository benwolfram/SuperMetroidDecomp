namespace Rebirth.Values;

/// <summary>What the data file of an eye door spit gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class EyeDoorSpitValues
{
    /// <summary>The timeline of its burst, by its data file.</summary>
    public string BurstTimeline { get; set; } = "";
}
