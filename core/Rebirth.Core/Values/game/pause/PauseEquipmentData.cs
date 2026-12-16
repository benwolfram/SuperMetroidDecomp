namespace Rebirth.Values;

/// <summary>The pause screen's equipment page.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PauseEquipmentData
{
    /// <summary>Its base.</summary>
    public PlacedPictureData Base { get; set; } = new();

    /// <summary>The hyper beam, in the place of the beams.</summary>
    public PlacedPictureData Hyper { get; set; } = new();

    /// <summary>The side of the page the beams the hyper beam closes lie on.</summary>
    public string HyperSide { get; set; } = "";

    /// <summary>The equipment the selector enters on moving right from the beams.</summary>
    public string BeamsRightEnters { get; set; } = "";

    /// <summary>
    /// The groups of equipment that are not on together: one of a group switched on from the column its control lies
    /// in switches the others of the group off. The cartridge keeps the spazer and the plasma beam apart.
    /// </summary>
    public List<List<string>> Apart { get; set; } = [];

    /// <summary>Its controls, each by the equipment it switches, in the order the selector moves along those of a column.</summary>
    public Dictionary<string, EquipmentControlData> Controls { get; set; } = [];

    /// <summary>Its selector.</summary>
    public EquipmentSelectorData Selector { get; set; } = new();

    /// <summary>Samus's wireframe for each set of what she wears, by its name.</summary>
    public Dictionary<string, PlacedPictureData> Wireframes { get; set; } = [];

    /// <summary>How it shows her reserves.</summary>
    public ReserveData Reserve { get; set; } = new();

    /// <summary>
    /// What is laid on the page beside what the cartridge's shows, each by a name of its own, so that mods add theirs beside
    /// one another: a picture, if it has one, and words, which may write [the figures](names.md#figures) of the game so far.
    /// The cartridge's page has none.
    /// </summary>
    public Dictionary<string, PlacedPictureData> Panels { get; set; } = [];
}
