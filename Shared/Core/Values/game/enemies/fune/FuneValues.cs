namespace Rebirth.Values;

/// <summary>What the data file of a fune gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class FuneValues : EnemyValues
{
    /// <summary>How far below its middle its mouth is, in pixels.</summary>
    public int MouthDrop { get; set; }
}
