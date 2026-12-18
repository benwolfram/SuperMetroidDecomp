namespace Rebirth.Values;

/// <summary>One piece of Ridley's breakup.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class RidleyPieceData
{
    /// <summary>Its effect.</summary>
    public string Effect { get; set; } = "";

    /// <summary>How far across it lies from his place; none when not given.</summary>
    public int? X { get; set; }

    /// <summary>How far down it lies from his place; none when not given.</summary>
    public int? Y { get; set; }

    /// <summary>The link of his tail it lies at; none when not given.</summary>
    public int? Tail { get; set; }

    /// <summary>How many updates pass before it shows.</summary>
    public int Updates { get; set; }
}
