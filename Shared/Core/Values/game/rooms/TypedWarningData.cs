namespace Rebirth.Values;

/// <summary>How a warning is laid out and typed.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class TypedWarningData
{
    /// <summary>The data file of its font.</summary>
    public string Font { get; set; } = "";

    /// <summary>How far across it is typed.</summary>
    public int X { get; set; }

    /// <summary>How far down it is typed.</summary>
    public int Y { get; set; }

    /// <summary>How many updates each letter takes.</summary>
    public int UpdatesPerLetter { get; set; }

    /// <summary>How many letters are typed at once at the start.</summary>
    public int UndelayedLetters { get; set; }

    /// <summary>How many letters each sound of typing is for.</summary>
    public int LettersPerSound { get; set; }

    /// <summary>The sound of typing.</summary>
    public string LetterSound { get; set; } = "";

    /// <summary>Its second wordings, by the name of each.</summary>
    public Dictionary<string, SecondWordingData>? SecondWordings { get; set; }
}
