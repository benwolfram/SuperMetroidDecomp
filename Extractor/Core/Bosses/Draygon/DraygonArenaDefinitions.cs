namespace SuperMetroid.Core.Bosses.Draygon;

/// <summary>
/// Where Draygon's fight plays and how far its reaches extend (#2216): his swim line and his passes' edges, his mouth,
/// claws and eye, the goop's reach and the slowdown it stacks on Samus, the grapple shock, and his death's drift,
/// drops and smoke.
/// </summary>
internal static partial class DraygonArenaDefinitions
{
    /// <summary>The height of Draygon's swim line: where his goop pass sways about, his swoop starts and his intro's Evirs enter.</summary>
    internal const int SwimLineY = 384;

    /// <summary>How far right of the left-side reset place the right-side one lies.</summary>
    internal const int RightSideResetDistance = 672;

    /// <summary>How near Samus Draygon's goop pass comes, horizontally, before he turns to whip his tail.</summary>
    internal const int GoopTailRange = 208;

    /// <summary>The goops one goop pass fires.</summary>
    internal const int GoopsPerPass = 16;

    /// <summary>The updates a blob of goop stays stuck to Samus before it falls off.</summary>
    internal const int GoopAttachedLifetime = 256;

    /// <summary>The updates of Draygon's intro, while its Evirs dance before he enters.</summary>
    internal const int IntroUpdates = 256;

    /// <summary>The square, in pixels, the Draygon room's projectiles stay inside before they are deleted.</summary>
    internal const int ArenaSize = 512;

    /// <summary>The health a grapple shock takes from Draygon; a shock with no more health than this left kills him.</summary>
    internal const int GrappleShockDamage = 256;

    /// <summary>How near Samus a flying goop must come, on each axis, to stick to her.</summary>
    internal static readonly Extent16<RoomPixels> GoopTouchReach = new(16, 20);

    /// <summary>The X-speed divisor no stuck goop raises Samus's to: at most five goops slow her.</summary>
    internal const int GoopSlowdownLimit = 6;

    /// <summary>How far apart, vertically, the goops stuck to Samus stack.</summary>
    internal const int GoopStackSpacing = 4;

    /// <summary>Where the goops stuck to Samus stack from, above her position.</summary>
    internal const int GoopStackTop = -12;

    /// <summary>How far, on each axis, the dying Draygon's scattered effects land from his body each way.</summary>
    internal const int DyingScatterReach = 64;

    /// <summary>The drops Draygon's death scatters over the lower half of the arena.</summary>
    internal const int DeathDropCount = 16;

    /// <summary>The corner of the band the death's drops scatter over.</summary>
    internal static readonly Position16<RoomPixels> DeathDropOrigin = new(128, 352);
}
