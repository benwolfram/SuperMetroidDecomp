namespace SuperMetroid.Core.Enemies.Animals;

/// <summary>How long a Dachora's warning and charge last, and how its speed-boost echoes trail it (#2279).</summary>
internal static partial class DachoraTimingDefinitions
{
    /// <summary>The updates a shinesparking Dachora waits between placing echoes on its trail.</summary>
    internal const int EchoPlacementInterval = 1;

    /// <summary>The updates each placed echo stays visible.</summary>
    internal const int EchoLifetime = 8;
}
