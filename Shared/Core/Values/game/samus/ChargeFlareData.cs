namespace Rebirth.Values;

/// <summary>The values of Samus's charge flare.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ChargeFlareData
{
    /// <summary>The charge it shows from.</summary>
    public int ShowsFrom { get; set; }

    /// <summary>The charge it sparks from.</summary>
    public int SparksFrom { get; set; }

    /// <summary>How many updates each step of the hyper beam's count back is held.</summary>
    public int HyperPictureUpdates { get; set; }

    /// <summary>How many updates the first step of the hyper beam's count back is held.</summary>
    public int HyperFirstPictureUpdates { get; set; }

    /// <summary>Where its pictures lie, by the beams.</summary>
    public Dictionary<string, FlarePicturesData> Pictures { get; set; } = [];

    /// <summary>The timeline of its glow; it loops, and the grapple's glow takes it up where it loops to.</summary>
    public TimelineData Main { get; set; } = new();

    /// <summary>The timeline of its slow sparks, facing right.</summary>
    public TimelineData SlowRight { get; set; } = new();

    /// <summary>The timeline of its fast sparks, facing right.</summary>
    public TimelineData FastRight { get; set; } = new();

    /// <summary>Where it is shown, by stance, facing and aim.</summary>
    public Dictionary<string, Dictionary<string, Dictionary<string, Point>>>? Places { get; set; }

    /// <summary>Where it is shown while she grapples, by stance, facing and aim.</summary>
    public Dictionary<string, Dictionary<string, Dictionary<string, Point>>>? GrapplePlaces { get; set; }

    /// <summary>Where it is shown while she turns, by the way held.</summary>
    public Dictionary<string, Point> TurningPlaces { get; set; } = [];
}
