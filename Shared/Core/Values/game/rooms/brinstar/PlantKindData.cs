namespace Rebirth.Values;

/// <summary>A kind of plant that eats Samus: the block it is, its reach, and its chewing.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PlantKindData
{
    /// <summary>The data file of the block it is.</summary>
    public string Block { get; set; } = "";

    /// <summary>How many tiles to its left it reaches.</summary>
    public int ReachLeft { get; set; }

    /// <summary>How far from where she was seized she is held, down.</summary>
    public int HeldOffset { get; set; }

    /// <summary>The steps of a chew.</summary>
    public List<PlantChewData> Chew { get; set; } = [];

    /// <summary>How many times it chews.</summary>
    public int Chews { get; set; }

    /// <summary>The patch it shows as it lets her go.</summary>
    public string Released { get; set; } = "";
}
