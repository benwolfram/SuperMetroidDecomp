namespace SuperMetroid.Core.Bosses.Ridley;

/// <summary>
/// How Lower Norfair Ridley flies and fights (#2171, #2232): his pogo bounces, how he lifts a grabbed Samus, how hard
/// each of his flights seeks its target, how long each attack and his death last and how fast his swoop flies.
/// </summary>
internal static partial class NorfairRidleyMotionDefinitions
{
    /// <summary>
    /// The health below which his attacks take no account of where Samus stands or whether he can grab her: below it,
    /// half his choices pogo and half swoop.
    /// </summary>
    internal const int WoundedAttackHealth = 14400;
}
