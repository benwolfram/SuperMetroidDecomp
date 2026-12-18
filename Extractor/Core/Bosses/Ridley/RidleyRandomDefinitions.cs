namespace SuperMetroid.Core.Bosses.Ridley;

/// <summary>The random choices of Ridley in Ceres and Norfair: its attacks, timers, fireball jitter and tail.</summary>
internal static partial class RidleyRandomDefinitions
{
    /// <summary>The draw choosing which of his health band's four pogo launches Norfair Ridley takes, one of four in turn.</summary>
    internal static readonly RandomSampleField PogoChoice = RandomSampleField.OneOf(4);
}
