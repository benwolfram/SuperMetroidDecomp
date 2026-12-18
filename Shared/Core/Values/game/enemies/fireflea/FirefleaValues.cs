namespace Rebirth.Values;

/// <summary>What the data file of a fireflea gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class FirefleaValues : EnemyValues
{
    /// <summary>The effect of the second death the cartridge gives one a blow of Samus's own body has killed.</summary>
    public string SecondDeathEffect { get; set; } = "";
}
