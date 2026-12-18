namespace Rebirth.Values;

/// <summary>The light of Samus's suit as she takes one up.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SuitLightData
{
    /// <summary>How many updates pass before it.</summary>
    public int Wait { get; set; }

    /// <summary>Its lines.</summary>
    public int Lines { get; set; }

    /// <summary>Its lines appearing.</summary>
    public int AppearingLines { get; set; }

    /// <summary>How narrow it is.</summary>
    public int Narrow { get; set; }

    /// <summary>Where it is even until.</summary>
    public int EvenUntil { get; set; }

    /// <summary>Where its curve starts, left and right.</summary>
    public SidesData CurveFrom { get; set; } = new();

    /// <summary>The width of its curve.</summary>
    public int CurveWidth { get; set; }

    /// <summary>Where its thinning starts, left and right.</summary>
    public SidesData ThinningFrom { get; set; } = new();

    /// <summary>The step of its thinning.</summary>
    public int ThinningStep { get; set; }

    /// <summary>Where it is thinned.</summary>
    public int ThinnedAt { get; set; }

    /// <summary>The speed it starts at.</summary>
    public int Speed { get; set; }

    /// <summary>The speed it gains.</summary>
    public int SpeedGain { get; set; }

    /// <summary>The speed it loses.</summary>
    public int SpeedLoss { get; set; }

    /// <summary>The least of its speed.</summary>
    public int LeastSpeed { get; set; }

    /// <summary>Its whitening.</summary>
    public int Whitening { get; set; }

    /// <summary>Its settling.</summary>
    public int Settling { get; set; }

    /// <summary>The level of it full.</summary>
    public int FullLevel { get; set; }

    /// <summary>The levels of red, green and blue of white.</summary>
    public List<int> White { get; set; } = [];

    /// <summary>The levels of each suit's light, by the suit.</summary>
    public Dictionary<string, SuitLevelsData> Suits { get; set; } = [];
}
