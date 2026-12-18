namespace Rebirth.Values;

/// <summary>One kind of hop a Puyo makes.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PuyoHopData
{
    /// <summary>How high it hops.</summary>
    public int Height { get; set; }

    /// <summary>How far across it hops.</summary>
    public int Across { get; set; }

    /// <summary>The step of the speed curve it searches by.</summary>
    public int SearchStep { get; set; }

    /// <summary>The step of the speed curve it hops by.</summary>
    public int CurveStep { get; set; }

    /// <summary>How fast it drops.</summary>
    public Pixels DropSpeed { get; set; }
}
