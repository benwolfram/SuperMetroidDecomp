namespace Rebirth.Values;

/// <summary>Where her energy in the readout's figures lies at the top left of the HUD, in pixels.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ReadoutEnergyData
{
    /// <summary>How far from the HUD's left edge her tanks and figures begin.</summary>
    public int Left { get; set; }

    /// <summary>How far down her first row of tanks lies.</summary>
    public int TanksY { get; set; }

    /// <summary>How far down the row of tanks over the first lies.</summary>
    public int MoreTanksY { get; set; }

    /// <summary>How many tanks a row holds.</summary>
    public int TanksInARow { get; set; }

    /// <summary>How far down her figures lie.</summary>
    public int FiguresY { get; set; }

    /// <summary>How far from the HUD's left edge her reserves' first square lies.</summary>
    public int ReservesX { get; set; }

    /// <summary>How far down her reserves lie.</summary>
    public int ReservesY { get; set; }

    /// <summary>How large a tank's or a reserve's square is.</summary>
    public int Square { get; set; }

    /// <summary>How far each next square lies from the one before.</summary>
    public int Pitch { get; set; }
}
