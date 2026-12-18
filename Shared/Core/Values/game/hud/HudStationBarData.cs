namespace Rebirth.Values;

/// <summary>The sizes, places and timing of the bar of a station's work on the visor, in pixels and updates.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class HudStationBarData
{
    /// <summary>Its half width.</summary>
    public int Half { get; set; }

    /// <summary>How many cells its bar has.</summary>
    public int Cells { get; set; }

    /// <summary>How wide a cell is; the cells lie a pixel apart.</summary>
    public int CellWidth { get; set; }

    /// <summary>How tall a cell is.</summary>
    public int CellHeight { get; set; }

    /// <summary>How far down its percentage lies.</summary>
    public int FiguresY { get; set; }

    /// <summary>How far down its bar lies.</summary>
    public int BarY { get; set; }

    /// <summary>How far down its foot lies, the bottom of what it covers.</summary>
    public int Foot { get; set; }

    /// <summary>Updates it takes to power on, its cells appearing from the last of them.</summary>
    public int PowerOn { get; set; }

    /// <summary>Updates its bar flashes as the work is done.</summary>
    public int Flash { get; set; }

    /// <summary>Updates it holds after the flash, saying the work is done.</summary>
    public int Hold { get; set; }

    /// <summary>Updates it takes to power off.</summary>
    public int Off { get; set; }
}
