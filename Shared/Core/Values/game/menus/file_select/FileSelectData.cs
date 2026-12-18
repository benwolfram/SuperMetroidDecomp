namespace Rebirth.Values;

/// <summary>The choice of saved game: its pages, headings, fields, places, timelines and sounds.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class FileSelectData
{
    /// <summary>The colour behind it.</summary>
    public string Backdrop { get; set; } = "";

    /// <summary>Its background.</summary>
    public string Background { get; set; } = "";

    /// <summary>The width of the stars the background repeats beyond the screen.</summary>
    public int BackgroundStarsWidth { get; set; }

    /// <summary>Each page's picture, by the page.</summary>
    public Dictionary<string, WordedPictureData> Pages { get; set; } = [];

    /// <summary>Each heading's border, by the heading.</summary>
    public Dictionary<string, PlacedPictureData> Borders { get; set; } = [];


    /// <summary>The lettering a saved game's figures and the stop of its time are written in.</summary>
    public string Lettering { get; set; } = "";

    /// <summary>
    /// The words of a saved game's fields, by name ("energy", "no_data", "hard"), each where it lies from its field's
    /// place, in its lettering.
    /// </summary>
    public Dictionary<string, PlacedWordsData> FieldWords { get; set; } = [];

    /// <summary>
    /// The names of the words that name each saved game, in order (A, B, C), which a page's questions write in their
    /// placeholders <c>{source}</c> and <c>{destination}</c>.
    /// </summary>
    public List<string> SlotNames { get; set; } = [];




    /// <summary>A full tank.</summary>
    public string TankFilled { get; set; } = "";

    /// <summary>An empty tank.</summary>
    public string TankEmpty { get; set; } = "";




    /// <summary>Each saved game's fields on the main page.</summary>
    public List<FileSlotData> MainSlots { get; set; } = [];

    /// <summary>Each saved game's fields on the pages of copying and clearing.</summary>
    public List<FileSlotData> DataSlots { get; set; } = [];

    /// <summary>Where things lie, by name.</summary>
    public Dictionary<string, PlaceData> Places { get; set; } = [];

    /// <summary>The copy arrow's timeline for each copy, by the copy.</summary>
    public Dictionary<string, string> Arrows { get; set; } = [];

    /// <summary>The width of a digit.</summary>
    public int GlyphWidth { get; set; }

    /// <summary>The column of a play time's colon.</summary>
    public int ColonColumn { get; set; }

    /// <summary>The largest number of hours shown.</summary>
    public int LargestTimePart { get; set; }

    /// <summary>The energy of a tank.</summary>
    public int EnergyPerTank { get; set; }

    /// <summary>The size of a tank's picture.</summary>
    public int TankSize { get; set; }

    /// <summary>The column of the first tank.</summary>
    public int TankColumn { get; set; }

    /// <summary>The row of the first tank.</summary>
    public int TankRow { get; set; }

    /// <summary>How many tanks a row holds.</summary>
    public int TanksPerRow { get; set; }

    /// <summary>How many updates the screen is black as it is entered.</summary>
    public int EntryBlackUpdates { get; set; }

    /// <summary>How many levels of darkness it fades through.</summary>
    public int FadeLevels { get; set; }

    /// <summary>How many updates each level of the fade takes.</summary>
    public int FadeUpdatesPerLevel { get; set; }

    /// <summary>The cursor moving.</summary>
    public string MoveSound { get; set; } = "";

    /// <summary>A saved game chosen.</summary>
    public string SelectSound { get; set; } = "";

    /// <summary>A choice confirmed.</summary>
    public string ConfirmSound { get; set; } = "";

    /// <summary>Its timelines, by name.</summary>
    public Dictionary<string, TimelineData> Timelines { get; set; } = [];
}
