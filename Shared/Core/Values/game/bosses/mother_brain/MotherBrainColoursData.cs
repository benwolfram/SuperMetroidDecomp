namespace Rebirth.Values;

/// <summary>Mother Brain's colours as her fight changes them.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MotherBrainColoursData
{
    /// <summary>Her colours in her second phase.</summary>
    public ColourChangeData PhaseTwo { get; set; } = new();

    /// <summary>The steps of her going grey in her seeming death.</summary>
    public List<ColourChangeData> FakeDeathToGrey { get; set; } = [];

    /// <summary>The steps of her coming back from grey after her seeming death.</summary>
    public List<ColourChangeData> FakeDeathFromGrey { get; set; } = [];

    /// <summary>The steps of her rainbow.</summary>
    public List<ColourChangeData> Rainbow { get; set; } = [];

    /// <summary>The step of her rainbow left after her beam runs out.</summary>
    public int DrainedRainbow { get; set; }

    /// <summary>Her colours restored.</summary>
    public ColourChangeData Restored { get; set; } = new();

    /// <summary>The steps of her going grey.</summary>
    public List<ColourChangeData> ToGrey { get; set; } = [];

    /// <summary>The steps of her coming back from grey.</summary>
    public List<ColourChangeData> FromGrey { get; set; } = [];

    /// <summary>Her colours of how hurt she is, the last holding all health down to none.</summary>
    public List<MotherBrainHealthColoursData> Health { get; set; } = [];

    /// <summary>The steps of her death.</summary>
    public List<ColourChangeData> Death { get; set; } = [];

    /// <summary>The steps of her corpse.</summary>
    public List<ColourChangeData> Corpse { get; set; } = [];
}
