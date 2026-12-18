namespace Rebirth.Values;

/// <summary>What the data file of a beetom gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class BeetomValues : EnemyValues, IFollowsSpeedCurve
{
    /// <summary>How near across Samus must be, in pixels, for it to lunge at her.</summary>
    public int LungeDistance { get; set; } = 96;

    /// <summary>How many times Samus must change what she holds down to shake it off.</summary>
    public int ShakeOffCount { get; set; } = 64;

    /// <summary>How many updates it idles for.</summary>
    public int IdleUpdates { get; set; } = 33;

    /// <summary>How many updates one spell of crawling lasts.</summary>
    public int CrawlUpdates { get; set; } = 65;

    /// <summary>How far ahead of itself it feels for floor while crawling, in pixels.</summary>
    public int LedgeReach { get; set; } = 8;

    /// <summary>How far it travels across each update of crawling, as a number of pixels.</summary>
    public double CrawlSpeed { get; set; } = 0.25;

    /// <summary>How far it travels across each update of a hop.</summary>
    public double HopSpeed { get; set; } = 0.25;

    /// <summary>How far it travels across each update of a lunge.</summary>
    public double LungeSpeed { get; set; } = 3;

    /// <summary>How high a short hop carries it, in pixels.</summary>
    public int ShortHopHeight { get; set; } = 48;

    /// <summary>How high a long hop carries it, in pixels.</summary>
    public int LongHopHeight { get; set; } = 64;

    /// <summary>How high a lunge carries it, in pixels.</summary>
    public int LungeHeight { get; set; } = 48;

    /// <summary>How many marks of the curve a short hop moves along each update, rising and falling.</summary>
    public int ShortHopMarks { get; set; } = 4;

    /// <summary>How many marks of the curve a long hop moves along each update, rising and falling.</summary>
    public int LongHopMarks { get; set; } = 5;

    /// <summary>How many marks of the curve its lunge is aimed with.</summary>
    public int LungeAimMarks { get; set; } = 3;

    /// <summary>How many marks of the curve a lunge moves along each update while rising.</summary>
    public int LungeRisingMarks { get; set; } = 5;

    /// <summary>How many marks of the curve a lunge moves along each update while falling.</summary>
    public int LungeFallingMarks { get; set; } = 3;

    /// <summary>How many marks of the curve it moves along each update once shaken off.</summary>
    public int FlungMarks { get; set; } = 1;

    /// <summary>The mark of the curve its falls speed up to and stay at.</summary>
    public int FastestMark { get; set; } = 64;

    /// <summary>How far above Samus's middle it rides while it clings, in pixels.</summary>
    public int ClingAbove { get; set; } = 4;

    /// <summary>How far across it is thrown the moment it is shaken off, in pixels.</summary>
    public int ThrownDistance { get; set; } = 16;

    /// <summary>How far across it travels each update after being shaken off, as a number of pixels.</summary>
    public double FlungSpeed { get; set; } = 2;

    /// <summary>How far it falls each update when something has stopped a leap, as a number of pixels.</summary>
    public double DropSpeed { get; set; } = 3;

    /// <summary>How many updates pass between the bites that take Samus's energy.</summary>
    public int BiteEvery { get; set; } = 64;

    /// <summary>How many updates pass between the sounds of it feeding.</summary>
    public int FeedingSoundEvery { get; set; } = 8;

    /// <summary>The least energy Samus must have for its feeding to be heard.</summary>
    public int FeedingSoundLeastEnergy { get; set; } = 30;

    /// <summary>The sound of it feeding, by name.</summary>
    public string FeedingSound { get; set; } = "";

    /// <summary>The data file of the speed curve its leaps follow.</summary>
    [Rebirth.Json.JsonName("speed_curve")]
    public string SpeedCurveFile { get; set; } = "";
}
