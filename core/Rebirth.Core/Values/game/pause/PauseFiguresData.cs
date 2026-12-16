namespace Rebirth.Values;

/// <summary>
/// Figures the equipment page may write of the game so far, which no stock page shows (#4806): their place, the lettering
/// they are written in, and the box they are written in, as the extractor draws one from the page's own boxes.
/// </summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PauseFiguresData : PlaceData
{
    /// <summary>Whether the page shows them: not on the cartridge's page, so a mod switches them on.</summary>
    public bool Shown { get; set; }

    /// <summary>The lettering they are written in, a font's data file.</summary>
    public string Lettering { get; set; } = "";

    /// <summary>The box they are written in, with its heading.</summary>
    public PlacedPictureData Frame { get; set; } = new();

    /// <summary>The parts of the page moved down to make room for them while they are shown; none for most.</summary>
    public List<LoweredPartData> Lowers { get; set; } = [];
}
