namespace Rebirth.Values;

/// <summary>What the data file of a mother brain ring gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MotherBrainRingValues
{
    /// <summary>How many updates it sits at her mouth.</summary>
    public int MouthUpdates { get; set; } = 9;

    /// <summary>How far down the room the fighting floor's top is; a ring above it bursts.</summary>
    public int Top { get; set; } = 32;

    /// <summary>How far down the room the fighting floor is; a ring at or below it bursts.</summary>
    public int Floor { get; set; } = 216;

    /// <summary>How far across the view a ring may go before it bursts.</summary>
    public int ViewRight { get; set; } = 248;
}
