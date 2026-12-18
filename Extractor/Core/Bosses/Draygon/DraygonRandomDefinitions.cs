namespace SuperMetroid.Core.Bosses.Draygon;

/// <summary>The random choices of Draygon's fight and death: its attack, its goop, its turrets and its dying smoke.</summary>
internal static partial class DraygonRandomDefinitions
{
    /// <summary>The part of the sample that chooses the cannon a turret cadence fires from (<see cref="DraygonCannonData.FiringCannon"/>).</summary>
    internal static readonly RandomSampleField TurretChoice = RandomSampleField.OneOf(4);

    /// <summary>A dying Draygon's sprite scatter across 128 pixels centred on its body's X.</summary>
    internal static readonly RandomSampleField DyingScatterX = RandomSampleField.OneOf(128);

    /// <summary>
    /// A dying Draygon's sprite scatter down 128 pixels centred on its body's Y.
    /// </summary>
    internal static readonly RandomSampleField DyingScatterY = RandomSampleField.SecondOf(128);
}
