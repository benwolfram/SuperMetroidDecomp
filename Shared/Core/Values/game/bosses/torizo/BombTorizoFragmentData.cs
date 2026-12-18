namespace Rebirth.Values;

/// <summary>A fragment that falls from the Bomb Torizo's hand.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class BombTorizoFragmentData
{
    /// <summary>How far across it falls from, from the hand's place.</summary>
    public int X { get; set; }

    /// <summary>How far down it falls from, from the hand's place.</summary>
    public int Y { get; set; }

    /// <summary>The shot it falls as, by its data file.</summary>
    public string Shot { get; set; } = "";
}
