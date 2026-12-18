namespace SuperMetroid.Core.Frontend.GameOver;

/// <summary>The game-over menu's fade, music, sound and Baby timing.</summary>
public static partial class GameOverMenuDefinitions
{
    /// <summary>The statue-hall song, requested once the initial music queue drains.</summary>
    public const MusicTrack MenuSong = MusicTrack.StatueHall;

    /// <summary>Menu updates the current Baby frame is held for once either answer is accepted, holding it through the fade-out.</summary>
    public const int AcceptedAnswerHoldDuration = 180;

    /// <summary>The cry queued after the first cry group's first frame.</summary>
    public static readonly SoundEffectId HighCry = RoomSound.BabyMetroidHighCry;

    /// <summary>The cry queued after the second cry group's first frame.</summary>
    public static readonly SoundEffectId HitchedCry = RoomSound.BabyMetroidHitchedCry;

    /// <summary>The cry queued after the third cry group's first frame.</summary>
    public static readonly SoundEffectId LowCry = RoomSound.BabyMetroidLowCry;
}
