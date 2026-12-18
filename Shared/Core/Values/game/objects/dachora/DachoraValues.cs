namespace Rebirth.Values;

/// <summary>What the data file of a dachora gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DachoraValues : RoomObjectValues
{
    /// <summary>How many updates each echo it leaves as it shoots up lasts.</summary>
    public int EchoUpdates { get; set; } = 8;

    /// <summary>How many updates apart it leaves its echoes as it shoots up.</summary>
    public int EchoSpacing { get; set; } = 2;

    /// <summary>The sound of it noticing Samus, by name.</summary>
    public string ActivationSound { get; set; } = "";

    /// <summary>The sound of it running at full speed.</summary>
    public string SpeedSound { get; set; } = "";

    /// <summary>The sound that takes the place of that one when it stops.</summary>
    public string SpeedStopSound { get; set; } = "";

    /// <summary>The sound of it gathering itself.</summary>
    public string ChargeSound { get; set; } = "";

    /// <summary>The sound of it shooting up.</summary>
    public string LaunchSound { get; set; } = "";

    /// <summary>The sound of it striking the ceiling.</summary>
    public string CeilingSound { get; set; } = "";
    /// <summary>The frames of its glows.</summary>
    public DachoraGlowData GlowColours { get; set; } = new();
}
