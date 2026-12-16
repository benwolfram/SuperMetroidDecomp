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
    /// Whether looking down the suits' column for something she has can find its last place. The cartridge's search
    /// gives up before it ($82:B4C4 CPX #$000A, two bytes a place, for the six places' $000C), so a search that passes
    /// a spring ball she has not got never finds the screw attack: moving right from the beams or her reserves, or down
    /// the column from above the spring ball. Only down from the spring ball itself, or up from the boots, reaches it.
    /// </summary>
    public bool SuitsSearchReachesLast { get; set; }

    /// <summary>
    /// The groups of equipment that are not on together: one of a group switched on from the column its control lies
    /// in switches the others of the group off. The cartridge keeps the spazer and the plasma beam apart.
    /// </summary>
    public List<List<string>> Apart { get; set; } = [];

    /// <summary>Its controls.</summary>
    public List<EquipmentControlData> Controls { get; set; } = [];

    /// <summary>Its selector.</summary>
    public EquipmentSelectorData Selector { get; set; } = new();

    /// <summary>Samus's wireframe for each set of what she wears, by its name.</summary>
    public Dictionary<string, PlacedPictureData> Wireframes { get; set; } = [];

    /// <summary>How it shows her reserves.</summary>
    public ReserveData Reserve { get; set; } = new();

    /// <summary>
    /// The share of the places items lie in the world whose items she has found, as a percentage of three figures and a
    /// tenth, <c>045.0%</c> (#4806); not shown on the cartridge's page.
    /// </summary>
    public PauseFiguresData ItemsFound { get; set; } = new();

    /// <summary>
    /// The time she has played, as hours, minutes and seconds of two figures each, <c>01:02:03</c> (#4806); not shown on
    /// the cartridge's page.
    /// </summary>
    public PauseFiguresData PlayTime { get; set; } = new();
}
