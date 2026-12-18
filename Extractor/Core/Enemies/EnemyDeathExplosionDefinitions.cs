using SuperMetroid.Core.Enemies.Deaths;

namespace SuperMetroid.Core.Enemies;

/// <summary>The typed death animations shared by generic and family-specific enemy deaths.</summary>
internal static partial class EnemyDeathExplosionDefinitions
{
    /// <summary>
    /// The wide spread a Fake Kraid death explosion's sprites land in, up to 32 pixels from it each way: 0-63 pixels right
    /// of and below the 32 they are centred back by, each way a choice of the random number.
    /// </summary>
    internal static readonly EnemyDeathSpriteSpread WideSpriteSpread = new(HorizontalScatter: RandomSampleField.OneOf(64), VerticalScatter: RandomSampleField.SecondOf(64), Radius: 32);

    /// <summary>
    /// The narrow spread a big death explosion's sprites land in, up to 16 pixels from it each way: 0-31 pixels right of
    /// and below the 16 they are centred back by, each way a choice of the random number.
    /// </summary>
    internal static readonly EnemyDeathSpriteSpread NarrowSpriteSpread = new(HorizontalScatter: RandomSampleField.OneOf(32), VerticalScatter: RandomSampleField.SecondOf(32), Radius: 16);
}
