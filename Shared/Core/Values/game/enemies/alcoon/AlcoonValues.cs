namespace Rebirth.Values;

/// <summary>What the data file of an alcoon gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class AlcoonValues : EnemyValues
{
    /// <summary>How near Samus's height must be to where it lands, in pixels, for it to come out.</summary>
    public int EmergeDownDistance { get; set; } = 32;

    /// <summary>How near across Samus must be, in pixels, for it to come out.</summary>
    public int EmergeAcrossDistance { get; set; } = 80;

    /// <summary>How far across from its hiding place it paces, in pixels, before it hides again.</summary>
    public int HideDistance { get; set; } = 112;

    /// <summary>The upward speed its leap out starts with, as a number of pixels.</summary>
    public double EmergeJumpSpeed { get; set; } = 12;

    /// <summary>The upward speed its hop back into hiding starts with.</summary>
    public double HideJumpSpeed { get; set; } = 4;

    /// <summary>The downward speed it gains each update in the air.</summary>
    public double Gravity { get; set; } = 0.5;

    /// <summary>How far one stride carries it, in pixels.</summary>
    public int Stride { get; set; } = 2;

    /// <summary>Where a fireball leaves from when it faces right, across and down from its middle, in pixels.</summary>
    public int MuzzleAcross { get; set; } = 16;

    /// <summary>How far above its middle a fireball leaves from, in pixels.</summary>
    public int MuzzleUp { get; set; } = 12;

    /// <summary>The sound of it leaping out, by name.</summary>
    public string EmergeSound { get; set; } = "";

    /// <summary>
    /// The sound of each fireball it breathes, by name: heard though the room has no place for the fireball.
    /// </summary>
    public string FireSound { get; set; } = "";
}
