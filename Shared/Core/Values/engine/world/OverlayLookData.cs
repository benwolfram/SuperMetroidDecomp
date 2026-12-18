namespace Rebirth.Values;

/// <summary>How a layer over a room looks: its pictures, how it drifts, and how it is blended.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class OverlayLookData
{
    /// <summary>Its pictures, in turn.</summary>
    public TimelineData Timeline { get; set; } = new();

    /// <summary>How far it drifts each update.</summary>
    public FinePoint Drift { get; set; } = new();

    /// <summary>How far it follows the room for each pixel the view moves.</summary>
    public Pixels FollowsRoom { get; set; }

    /// <summary>How it is blended.</summary>
    public OverlayBlend Blend { get; set; }

    /// <summary>Whether it lies behind the room.</summary>
    public bool Behind { get; set; }

    /// <summary>The winds that may blow it across, one drawn by chance; their number a power of two.</summary>
    public List<Pixels>? Winds { get; set; }

    /// <summary>The bit of the last number drawn the wind is read from.</summary>
    public int? WindsFrom { get; set; }
}
