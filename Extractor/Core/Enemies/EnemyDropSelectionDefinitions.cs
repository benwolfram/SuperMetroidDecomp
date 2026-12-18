namespace SuperMetroid.Core.Enemies;

/// <summary>The order in which the drop roll weighs an enemy's drop chances, and the random roll compared with them.</summary>
internal static partial class EnemyDropSelectionDefinitions
{
    /// <summary>The whole weight budget the drop chances share, before the enabled major drops take their part.</summary>
    internal const int FullWeightBudget = 255;

    /// <summary>The combined energy and reserve below which drops favour energy.</summary>
    internal const int CriticalEnergy = 30;

    /// <summary>The combined energy and reserve from which drops stop favouring energy.</summary>
    internal const int RecoveredEnergy = 50;
}
