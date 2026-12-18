namespace Rebirth.Values;

/// <summary>How a map scrolls through the opening it shows through.</summary>
[Rebirth.Json.JsonSerializable]
public partial class ScrollingMapData
{
    /// <summary>The size of a cell of the map, in pixels.</summary>
    public int Cell { get; set; }

    /// <summary>The width of the screen.</summary>
    public int ScreenWidth { get; set; }

    /// <summary>The height of the screen.</summary>
    public int ScreenHeight { get; set; }

    /// <summary>The opening it shows through.</summary>
    public OpeningData Opening { get; set; } = new();

    /// <summary>The height it is centred on.</summary>
    public int CentreLine { get; set; }

    /// <summary>How far left what shows of it may lie before it can no longer move left.</summary>
    public int LeftEdge { get; set; }

    /// <summary>How far right what shows of it may lie before it can no longer move right.</summary>
    public int RightEdge { get; set; }

    /// <summary>How far up what shows of it may lie before it can no longer move up.</summary>
    public int TopEdge { get; set; }

    /// <summary>How far down what shows of it may lie before it can no longer move down.</summary>
    public int BottomEdge { get; set; }

    /// <summary>The column it is centred on.</summary>
    public int CentreColumn { get; set; }

    /// <summary>How far above its centre the middle of its rows lies.</summary>
    public int RowMiddleAboveCentre { get; set; }

    /// <summary>The leftmost place where Samus is may show at.</summary>
    public int HereLeftmost { get; set; }

    /// <summary>The rightmost place where Samus is may show at.</summary>
    public int HereRightmost { get; set; }

    /// <summary>The highest place where Samus is may show at.</summary>
    public int HereTop { get; set; }

    /// <summary>The lowest its top may lie.</summary>
    public int LowestMapTop { get; set; }

    /// <summary>The bounds of a map with nothing to show, in cells.</summary>
    public EdgesData Unrevealed { get; set; } = new();

    /// <summary>Its top speed of scrolling.</summary>
    public int ScrollTopSpeed { get; set; }

    /// <summary>How many updates pass between changes of its speed.</summary>
    public int ScrollSpeedEvery { get; set; }
}
