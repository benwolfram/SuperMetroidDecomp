namespace Rebirth.Values;

/// <summary>One of Samus's glows: the colourings it shows in turn.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SamusGlowData
{
    /// <summary>Its steps, in order.</summary>
    public List<SamusGlowStepData> Steps { get; set; } = [];

    /// <summary>The step it goes back to after its last; it ends there when not given.</summary>
    public int? LoopsFrom { get; set; }

    /// <summary>
    /// The colourings a place past its last step reads, in order from the first such place: what the cartridge finds
    /// past the end of the glow's table, where another glow it shares its place with has left that place. None for a
    /// glow that shares its place with nothing that goes further.
    /// </summary>
    public List<SamusGlowStepData> PastEnd { get; set; } = [];
}
