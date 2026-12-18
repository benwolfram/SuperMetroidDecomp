namespace Rebirth.Values;

/// <summary>What the data file of a morph ball eye gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MorphBallEyeValues : RoomObjectValues
{
    /// <summary>How many updates each level of its glow lasts.</summary>
    public int GlowUpdates { get; set; } = 16;

    /// <summary>How many updates it takes to open or close.</summary>
    public int TransitionUpdates { get; set; } = 32;

    /// <summary>The sound of it opening and its beam coming on, by name.</summary>
    public string ActivationSound { get; set; } = "";

    /// <summary>The sound that takes the place of its beam's when the beam goes off.</summary>
    public string BeamStopSound { get; set; } = "";
    /// <summary>Its mounts, by the side.</summary>
    public Dictionary<string, MorphBallEyeMountData> Mounts { get; set; } = [];

    /// <summary>The pictures it looks with, by aim; at least one.</summary>
    public List<string> Aims { get; set; } = [];

    /// <summary>The levels of its glow; at least one.</summary>
    public List<ColourChangeData> Glow { get; set; } = [];
}
