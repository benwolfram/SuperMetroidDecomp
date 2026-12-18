namespace SuperMetroid.Core.Bosses.MotherBrain;

/// <summary>A Rinka's life (#2171): how long it waits before it flies at Samus, how fast it flies and the health it returns with.</summary>
internal static partial class RinkaLifeDefinitions
{
    /// <summary>The updates a newly fired Rinka waits before it aims at Samus, the last being the update it aims on.</summary>
    internal const int AimDelayUpdates = 27;

    /// <summary>How far past each of the screen's edges a Rinka flies before it leaves its flight rectangle.</summary>
    internal const int FlightMargin = 16;

    /// <summary>The speed a Rinka flies at along its aim: a pixel and an eighth an update.</summary>
    internal static readonly SignedEightEight Speed = SignedEightEight.FromPixelFraction(9, 8);
}
