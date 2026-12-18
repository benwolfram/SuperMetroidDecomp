namespace Rebirth.Values;

/// <summary>What the data file of a kraid lint gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class KraidLintValues : EnemyValues
{
    /// <summary>How far it pushes out of the belly before it gathers, in pixels.</summary>
    public int EmergePixels { get; set; } = 32;

    /// <summary>How many updates it gathers for.</summary>
    public int ChargeUpdates { get; set; } = 30;

    /// <summary>How fast it flies, as a number of pixels an update.</summary>
    public double FireSpeed { get; set; } = 3.5;

    /// <summary>Left of here, in the room's pixels, it can no longer hurt.</summary>
    public int HarmlessX { get; set; } = 56;

    /// <summary>Left of here it is gone, to be loaded again.</summary>
    public int ReturnX { get; set; } = 32;

    /// <summary>How many updates pass before a fired one comes out again.</summary>
    public int ReloadUpdates { get; set; } = 300;

    /// <summary>The sound of its firing, by name.</summary>
    public string FireSound { get; set; } = "";

    /// <summary>How far its point lies from its place, in pixels; left, when less than nothing.</summary>
    public int PointX { get; set; } = -26;}
