namespace Rebirth.Values;

/// <summary>A run of the binary digits of a random draw, read as a number.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DigitFieldData
{
    /// <summary>The lowest digit of the run.</summary>
    public int From { get; set; }

    /// <summary>How many digits the run holds.</summary>
    public int Digits { get; set; }
}
