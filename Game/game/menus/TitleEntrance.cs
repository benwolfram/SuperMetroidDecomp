namespace Game.Menus;

/// <summary>
/// The title's lit entrance, which plays after a press cuts its opening short where the lighting is on and play is not
/// held to the cartridge's: not the cartridge's, whose title fades straight in. From black the larva fades up by its own
/// glow and cries, alone; its glow reaches the glass; the capsule's lamps stutter on and their light runs along the
/// column; the two green screens stutter on and then flicker; fog lies on the floor; the larva feeds every couple of seconds, swelling while the lights sag; the room's own
/// light rises a little, staying dark; then the logo opens from the middle, burning bright and throwing warm light on
/// the lab as it cools, REBIRTH strikes in under it with a flash of its own, and PRESS START, the copyright, the corner's
/// buttons and UPDATE come in. It then rests as it ended, its lights breathing on (<see cref="TitleEntranceLight"/>).
/// <para>
/// It goes by updates, sixty to a second, never by the clock: what shows on an update is <see cref="At"/> it, from the
/// update's count alone. The flicker of the screens is not here: it is the title's own screen lights'
/// (<see cref="TitleScreenLight"/>), which the screens' light here is multiplied by.
/// </para>
/// </summary>
public static class TitleEntrance
{
    /// <summary>How many updates there are to a second of it.</summary>
    public const int UpdatesPerSecond = 60;

    /// <summary>How long it lasts, in updates: nine and a half seconds. From then it rests as it ended.</summary>
    public const int Updates = 570;

    /// <summary>When REBIRTH strikes in, in seconds: well after the logo has opened, burned and cooled.</summary>
    public const double RebirthAt = 7.4;

    /// <summary>
    /// When REBIRTH strikes in under the entrance's theme (<see cref="ThemeMusic"/>): on the theme's second bar, as the
    /// logo comes in on its first. The theme is cut so that its first bar falls with the logo.
    /// </summary>
    public const double RebirthOnTheBeat = 7.63;

    /// <summary>
    /// How long the logo takes to open under the theme, in seconds: one beat of it, from its first bar's hit to the
    /// beat after, where without the theme it opens slowly through a second.
    /// </summary>
    public const double LogoOpensOnTheBeat = 0.51;

    /// <summary>
    /// How long the logo burns under the theme before it has cooled, in seconds: as long as the first bar's chord
    /// rings, so it cools as the theme falls quiet for REBIRTH's bar.
    /// </summary>
    public const double LogoCoolsOnTheBeat = 1.8;

    /// <summary>
    /// The entrance's theme: the cartridge's music for the title's opening, its quiet first part under the opening's
    /// scenes and its first bar's hit as the logo opens, then round its loop at rest. Played from its first note under
    /// the opening, and from <see cref="ThemeEntranceCut"/> where the entrance begins without it. A player's own
    /// recording of it, beside it in the music folder, plays in its place, on the same beat.
    /// </summary>
    public const string ThemeMusic = Game.Data.Music.TitleOpening;

    /// <summary>
    /// The update of the opening the theme starts on (<see cref="ThemeMusic"/>), its first: the opening's scenes
    /// last as long as it takes for the entrance to begin on the theme's 19.59th second (<see cref="TitleCloseUps"/>).
    /// </summary>
    public const int OpeningThemeStart = 1;

    /// <summary>
    /// The folder of the title's own sounds in the assets, the project's and not the cartridge's: kept with the extractor,
    /// which writes them into the assets as it does the project's other own sounds (#5129), and read as any sound of the
    /// assets is (#5168).
    /// </summary>
    public const string Sounds = "sounds/title/";

    /// <summary>The screens' buzz as they flicker on, heard under the theme, which has none of the entrance's own sounds.</summary>
    public const string BuzzPath = Sounds + "title_entrance_buzz.ogg";

    /// <summary>The left monitor's own buzz as it stutters on after the right in the opening's monitors' scene: a little lower and duller than <see cref="BuzzPath"/>, in three bursts.</summary>
    public const string LeftBuzzPath = Sounds + "title_entrance_buzz_left.ogg";

    /// <summary>The right monitor of the opening's monitors' scene glitching out and dying as the scene ends: pops as it cuts out, a stab of its buzz as it catches, then its buzz sagging away.</summary>
    public const string RightDiesPath = Sounds + "title_monitor_dies_right.ogg";

    /// <summary>The left monitor dying as the monitors' scene ends, its own as its buzz is: lower and duller than <see cref="RightDiesPath"/>.</summary>
    public const string LeftDiesPath = Sounds + "title_monitor_dies_left.ogg";

    /// <summary>The update of the entrance the screens' buzz starts on.</summary>
    public const int BuzzUpdate = 4 * UpdatesPerSecond;

    /// <summary>The capsule's lamps' relays clunking and the rise of their power as they stutter on, under the theme.</summary>
    public const string LampsPath = Sounds + "title_entrance_lamps.ogg";

    /// <summary>The capsule venting as it depressurizes, a burst of steam with a long tail, its cold beginning to pour (<see cref="TitleFog"/>): in the opening's first scene alone.</summary>
    public const string VentPath = Sounds + "title_entrance_vent.ogg";

    /// <summary>The tank's fluid barely stirring under the opening's first scene, a few bubbles over a faint surge, from its first update to its cut.</summary>
    public const string StirPath = Sounds + "title_entrance_stir.ogg";

    /// <summary>
    /// A cold breath swelling into the logo and a low bell as it opens (<see cref="LogoSoundUpdate"/>), under the
    /// theme's first bar's hit.
    /// </summary>
    public const string LogoPath = Sounds + "title_entrance_logo.ogg";

    /// <summary>The update of the entrance the logo's sound starts on: its breath swells for 0.6 seconds, its bell rings on the theme's first bar's hit.</summary>
    public const int LogoSoundUpdate = (int)((ThemeFirstBar - ThemeEntranceCut - 0.6) * UpdatesPerSecond);

    /// <summary>How much louder than its file the theme plays: the cartridge's mix sits low, and its loudest stays under full with this.</summary>
    public const float ThemeGain = 1.4f;

    /// <summary>The larva's heartbeat, heard as it heaves hard at rest (<see cref="RestEventAt"/>).</summary>
    public const string HeavePath = Sounds + "title_entrance_heave.ogg";

    /// <summary>The larva's cry as it comes up in the tank by its own glow: the game's own, the baby's cry on Ceres.</summary>
    public const string CrySound = "room_ceres_baby_metroid_cry";

    /// <summary>How much louder than the game plays it the larva's cry is heard, to be heard over the theme; its loudest stays well under full.</summary>
    public const float CryGain = 10f;

    /// <summary>The update of the entrance the larva cries on: 0.45 seconds after the boom it shows on (<see cref="RevealHitUpdate"/>), clear of it.</summary>
    public const int CryUpdate = RevealHitUpdate + 27;

    /// <summary>
    /// The larva showing, heard: a low, uneasy pair of tones a half step apart swelling in as the theme dips
    /// (<see cref="ThemeGainAt"/>), and air with a low tone rising over 0.9 seconds into a boom as it shows.
    /// </summary>
    public const string RevealDarkPath = Sounds + "title_entrance_reveal_dark.ogg", RevealSwellPath = Sounds + "title_entrance_reveal_swell.ogg";

    /// <summary>
    /// The update of the entrance the larva showing booms on: on the theme's beat a bar and a half before its first bar's
    /// hit, 2.53 seconds in, as its glow first shows. An update is heard a sixtieth of a second after the one before
    /// the first, so one more, and a half to round.
    /// </summary>
    public const int RevealHitUpdate = (int)((ThemeFirstBar - ThemeEntranceCut - 1.5 * ThemeBar) * UpdatesPerSecond + 1.5);

    /// <summary>The updates the larva's showing's swell and its dark tones start on: 0.9 and 1.1 seconds before its boom.</summary>
    public const int RevealSwellUpdate = RevealHitUpdate - 54, RevealDarkUpdate = RevealHitUpdate - 66;

    /// <summary>
    /// How much louder than its file the theme plays on update <paramref name="update"/> of the entrance: its gain
    /// (<see cref="ThemeGain"/>), but dipped to half from the larva's showing's swell, over 0.3 seconds, until 1.6
    /// seconds past its boom, after its cry, then back over 0.4.
    /// </summary>
    public static float ThemeGainAt(int update)
    {
        const int down = 18, up = 24, back = RevealHitUpdate + 96;
        float dip = update < RevealSwellUpdate ? 0
            : update < RevealSwellUpdate + down ? (update - RevealSwellUpdate) / (float)down
            : update < back ? 1
            : update < back + up ? 1 - (update - back) / (float)up
            : 0;
        return ThemeGain * (1 - 0.5f * dip);
    }

    /// <summary>The update of the entrance the lamps' sound starts on: as they first light, 3.2 seconds in.</summary>
    public const int LampsUpdate = 192;

    /// <summary>
    /// How far either side of the column the wall's blue strips are lit once they are all on, in pixels: past the edges
    /// of the widest display the title is shown on, so that the room reads lit out to its sides, not only within a
    /// display 320 wide.
    /// </summary>
    public const float NeonReachWhole = 440;

    /// <summary>How the title shows its lab, begun as <paramref name="beginning"/> says, with the lighting on or not and play held to the cartridge's or not.</summary>
    public static TitleLighting LightingOf(TitleMode.Beginning beginning, bool lightingOn, bool heldToCartridge) =>
        !lightingOn || heldToCartridge ? TitleLighting.Unlit
        : beginning == TitleMode.Beginning.AtRest ? TitleLighting.LitAtOnce
        : TitleLighting.ByEntrance;

    /// <summary>
    /// How long the capsule's cold has been pouring as the entrance begins, in seconds (<see cref="TitleFog"/>): it lies
    /// there already, settled, and is seen as the lights come up, not poured in.
    /// </summary>
    public const double FogLyingFor = 20;

    /// <summary>How much the capsule's cold moves in the entrance, once it lies: little, so the logo holds the eye.</summary>
    public const float EntranceFogStir = 0.3f;

    /// <summary>How thick the cold lies under the logo, as a share of the opening's.</summary>
    public const float EntranceFogThick = 0.45f;

    /// <summary>How far round the capsule its light catches the cold under the logo, in pixels.</summary>
    public const float EntranceFogNear = 45f;

    /// <summary>When the larva starts to come up in its tank, in seconds into the entrance: the tank stands empty till then.</summary>
    public const double LarvaRises = 2.2;

    /// <summary>
    /// How strongly the tank is picked out while it stands alone in the dark, the same in the entrance and in each of the
    /// opening's scenes (<see cref="TitleCloseUps"/>), so it is lit alike in all of them.
    /// </summary>
    public const double TankAlone = 1.4;

    /// <summary>
    /// What shows on <paramref name="update"/>, counted from the first of it, timed to its theme's beat if
    /// <paramref name="onTheme"/>; past its end, its last look with its lights still moving.
    /// </summary>
    public static TitleEntranceLook At(int update, bool onTheme = false, double? music = null, bool still = false)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(update);
        double rebirthAt = onTheme ? RebirthOnTheBeat : RebirthAt;
        double t = (double)update / UpdatesPerSecond;
        // Under the theme, given how far into it the music is, the larva breathes on its half bars and swells on its
        // bars; without it, on its own time.
        double? bars = music is { } m ? BarsAt(m) : null;
        double breath = bars is { } b ? 0.82 + 0.18 * Math.Cos(b * 2 * Math.Tau) : 0.82 + 0.18 * Math.Cos(t * Math.Tau / 0.667);
        bool lampOn = Lit(t, (3.2, 3.25), (3.33, 3.36), (3.45, double.MaxValue));
        bool screen0 = Lit(t, (4.0, 4.05), (4.12, 4.16), (4.3, 4.38), (4.48, double.MaxValue));
        bool screen1 = Lit(t, (4.2, 4.24), (4.36, 4.4), (4.52, double.MaxValue));
        double logoIn = Part(t, 5.6, 0.25);
        double rebirthIn = Part(t, rebirthAt, 0.12);

        // The larva feeds: every couple of seconds it swells, and the lights sag while it does.
        double heave = Fade(t, 4.6, 1.0) * Math.Pow(Math.Max(0, bars is { } on ? Math.Cos(on * Math.Tau) : Math.Sin(t * Math.Tau / 2.3)), 10);
        // At rest, now and then a screen glitches or the larva heaves hard (RestEventAt).
        RestEvent? happening = RestEventAt(t);
        double strain = happening is { Kind: RestEventKind.Heave, Start: double from } ? Math.Pow(Math.Sin(Math.PI * Part(t, from, HeaveLasting)), 2) : 0;
        heave = Math.Max(heave, strain);
        double sag = 1 - 0.55 * heave - 0.25 * strain;
        bool Glitched(RestEventKind kind) => !still && happening is { Kind: var k, Start: double at } && k == kind
            && Lit(t - at, (0, 0.08), (0.15, 0.3), (0.36, 0.42), (0.6, 0.64));
        // Under the theme the logo bursts open on its first bar's hit and settles by the next beat; without it, eases
        // open through a second.
        double open = onTheme ? Fade(t, 5.6, LogoOpensOnTheBeat) : Smooth(Part(t, 5.6, 1.0));
        return new TitleEntranceLook(
            Time: (float)t,
            // A little of the room shows about the tank from the first, so the lab is never quite black.
            Ambient: (float)Math.Max(0.3 * Fade(t, 5.0, 2.2), 0.05 * Fade(t, 0, 0.6)),
            // The tank comes out of the dark first, a dark shape in its glass, and stands empty a while before the
            // larva comes up in it by its own glow.
            Larva: (float)Fade(t, LarvaRises, 1.2),
            Glow: (float)(2.4 * Fade(t, LarvaRises + 0.2, 1.4) * breath * (1 + 0.7 * heave + 0.8 * strain)),
            GlowReach: (float)(40 + 60 * Fade(t, 2.6, 1.2)),
            Lamp: (float)(1.6 * (lampOn ? 1 : 0) * sag),
            LampReach: (float)(24 + 110 * Smooth(Part(t, 3.2, 1.6))),
            Screen0: (float)((screen0 && !Glitched(RestEventKind.LeftScreen) ? 1 : 0) * sag),
            Screen1: (float)((screen1 && !Glitched(RestEventKind.RightScreen) ? 1 : 0) * sag),
            Fog: (float)Smooth(Part(t, 1.6, 6.5)),
            // The wall's strips fade in all at once, quickly, well before the logo opens.
            Neon: (float)(0.55 * Fade(t, 5.0, 0.35)),
            NeonReach: NeonReachWhole,
            LogoLight: (float)(logoIn * (3.2 - 2.2 * (onTheme ? Fade(t, 5.6, LogoCoolsOnTheBeat) : Fade(t, 5.9, 1.8))) + 0.9 * rebirthIn * (1 - Fade(t, rebirthAt + 0.1, 1.0))),
            LogoShown: (float)Part(t, 5.6, 0.1),
            LogoBright: (float)(1 + 1.4 * (1 - (onTheme ? Fade(t, 5.6, LogoCoolsOnTheBeat) : Fade(t, 6.0, 1.2)))),
            LogoOpen: (float)open,
            RebirthShown: (float)rebirthIn,
            RebirthBright: (float)(1 + 1.6 * (1 - Fade(t, rebirthAt + 0.1, 0.9))),
            Prompt: (float)Fade(t, rebirthAt + 0.9, 0.5),
            PromptDown: (float)(6 * (1 - Fade(t, rebirthAt + 0.9, 0.7))),
            Copyright: (float)Fade(t, rebirthAt + 1.15, 0.6),
            Corners: (float)Fade(t, rebirthAt + 1.25, 0.6),
            Update: (float)Fade(t, rebirthAt + 1.3, 0.6),
            // The tank's own cold light stays until the lamps and the larva's glow have taken over, so nothing dims
            // as the larva comes up.
            Tank: (float)(TankAlone * Fade(t, 0, 0.6) * (1 - Smooth(Part(t, 3.4, 3.0)))),
            Shape: (float)Fade(t, 0, 0.6),
            // The capsule's inside stays as dark as in the opening's scenes until the larva's glow lights it.
            JarDark: (float)(1 - Fade(t, LarvaRises, 1.2)),
            // The capsule's cold lies there already, pouring on, seen as the lights come up.
            FogSince: (float)(t + FogLyingFor),
            // Under the logo it lies still, barely stirring, so nothing pulls the eye from it: thin, and dark but
            // where a light falls on it, the capsule's close about its foot, the larva's and the lamps'.
            FogStir: EntranceFogStir,
            FogThick: EntranceFogThick,
            FogNear: EntranceFogNear);
    }

    /// <summary>
    /// REBIRTH stamped onto the logo, <paramref name="t"/> seconds into the entrance, timed to the theme's beat if
    /// <paramref name="onTheme"/>: how much bigger than itself it stands, dropping to its own size through the tenth of a
    /// second it takes to show; and how far, in whole pixels, it and the logo are knocked as it lands, shaking out over a
    /// quarter of a second.
    /// </summary>
    public static (float Scale, Godot.Vector2I Knock) RebirthStrikeAt(double t, bool onTheme, bool still = false)
    {
        // With motion reduced, REBIRTH only fades in, at its own size, and nothing is knocked.
        if (still)
            return (1, default);
        double since = t - (onTheme ? RebirthOnTheBeat : RebirthAt);
        double drop = Math.Clamp(since / StrikeDrop, 0, 1);
        float scale = (float)(1 + StrikeGrowth * (1 - drop * drop));
        int shaking = (int)Math.Floor((since - StrikeDrop) * UpdatesPerSecond / 2);
        return (scale, shaking >= 0 && shaking < StrikeShake.Length ? StrikeShake[shaking] : default);
    }

    /// <summary>How long REBIRTH takes to drop onto the logo, in seconds, and how much bigger than itself it starts.</summary>
    private const double StrikeDrop = 0.12, StrikeGrowth = 0.2;

    /// <summary>How far REBIRTH and the logo are knocked as it lands, two updates each: down, then shaking out.</summary>
    private static readonly Godot.Vector2I[] StrikeShake = [new(0, 1), new(0, 1), new(1, 0), new(0, -1), new(-1, 0)];

    /// <summary>Where the entrance's own cut of the theme begins in it, in seconds (<see cref="ThemeMusic"/>): 5.59 seconds before its first bar's hit, as the logo opens.</summary>
    public const double ThemeEntranceCut = 19.59;

    /// <summary>
    /// The theme's loop, in seconds of it: it plays to its end and goes on from its first bar's hit, the frame its
    /// file's loop starts on, 1208569 at 48000 a second.
    /// </summary>
    public const double ThemeLoopBegin = 25.178521, ThemeLoopEnd = 57.905625;

    /// <summary>The theme's first bar's hit, in seconds of it, and how long a bar of it lasts.</summary>
    public const double ThemeFirstBar = 25.18, ThemeBar = 2.04;

    /// <summary>The theme <paramref name="seconds"/> in, an update later, gone round its loop where it ends.</summary>
    public static double ThemeAfterUpdate(double seconds) => ThemeAfter(seconds, 1.0 / UpdatesPerSecond);

    /// <summary>How far into the theme its music is <paramref name="by"/> seconds after <paramref name="seconds"/> into it, its loop gone round as often as it has.</summary>
    public static double ThemeAfter(double seconds, double by)
    {
        double next = seconds + by;
        if (next < ThemeLoopEnd)
            return next;
        double loop = ThemeLoopEnd - ThemeLoopBegin;
        return ThemeLoopBegin + (next - ThemeLoopBegin) % loop;
    }

    /// <summary>How many bars of the theme have passed since its first bar's hit, <paramref name="seconds"/> into it: whole on each bar's first beat.</summary>
    public static double BarsAt(double seconds) => (seconds - ThemeFirstBar) / ThemeBar;

    /// <summary>When the title has rested, in seconds from its entrance's start, before anything happens of itself.</summary>
    public const double RestEventsFrom = Updates / (double)UpdatesPerSecond;

    /// <summary>How long the larva heaves, in seconds.</summary>
    public const double HeaveLasting = 1.6;

    /// <summary>How long any happening lasts at most, in seconds.</summary>
    private const double EventLasting = HeaveLasting;

    /// <summary>
    /// What happens of itself at rest <paramref name="t"/> seconds from the entrance's start, if anything is: once
    /// between 5 and 11 seconds into the rest, before the demos take over at 15, then every 20 to 40 seconds a screen
    /// glitches, or the larva heaves hard and the lights sag. The same every time.
    /// </summary>
    public static RestEvent? RestEventAt(double t)
    {
        double start = RestEventsFrom + FirstEventAfter + FirstEventWithin * Noise(0, 1);
        for (int k = 0; start <= t; k++)
        {
            if (t < start + EventLasting)
                return new RestEvent(KindOf(k), start);
            start += Gap(k + 1);
        }

        return null;
    }

    /// <summary>What starts of itself at rest on <paramref name="update"/> of the entrance, if anything does.</summary>
    public static RestEventKind? RestEventStartingOn(int update) =>
        RestEventAt((double)update / UpdatesPerSecond) is { } happening && (int)Math.Ceiling(happening.Start * UpdatesPerSecond) == update ? happening.Kind : null;

    private static double Gap(int k) => 20 + 20 * Noise(k, 1);

    /// <summary>How soon into the rest the first happening may come, in seconds, and within how long after that.</summary>
    public const double FirstEventAfter = 5, FirstEventWithin = 6;

    private static RestEventKind KindOf(int k) => Noise(k, 2) < 0.5 ? RestEventKind.Heave : Noise(k, 3) < 0.5 ? RestEventKind.LeftScreen : RestEventKind.RightScreen;

    private static double Noise(int k, int salt)
    {
        uint h = (uint)(k * 73856093) ^ (uint)(salt * 19349663);
        h ^= h >> 13;
        h *= 0x5bd1e995;
        h ^= h >> 15;
        return h / (double)uint.MaxValue;
    }

    /// <summary>How long the lab takes to power down as the title is left, in updates, and the update the screen starts to fade on.</summary>
    public const int PowerDownUpdates = 96, PowerDownFadeFrom = 66;

    /// <summary>The update of the power-down PRESS START and the corner go out on, with the screens' last stutter.</summary>
    public const int PowerDownPromptOut = 20;

    /// <summary>
    /// The lab <paramref name="look"/> powering down <paramref name="update"/> updates after the title is left: the
    /// screens die at once with a last stutter, the lamps stutter off, the strips and fog fade, the larva last.
    /// </summary>
    public static TitleEntranceLook PoweredDown(TitleEntranceLook look, int update)
    {
        double t = (double)update / UpdatesPerSecond;
        float screens = Lit(t, (0, 0.08), (0.16, 0.22), (0.3, 0.33)) ? 1 : 0;
        float lamps = Lit(t, (0, 0.4), (0.48, 0.55)) ? 1 : 0;
        float air = (float)(1 - Fade(t, 0.45, 0.5));
        float larva = (float)(1 - Fade(t, 0.8, 0.6));
        return look with
        {
            Screen0 = look.Screen0 * screens, Screen1 = look.Screen1 * screens, Lamp = look.Lamp * lamps,
            Neon = look.Neon * air, Fog = look.Fog * air, Ambient = look.Ambient * air,
            Glow = look.Glow * larva, Larva = look.Larva * Math.Max(larva, 0.35f),
        };
    }

    /// <summary>How far through <paramref name="lasting"/> seconds from <paramref name="from"/> it is at <paramref name="t"/>, from none to all.</summary>
    internal static double Part(double t, double from, double lasting) => Math.Clamp((t - from) / lasting, 0, 1);

    /// <summary>A part that comes in fast and slows to its end.</summary>
    internal static double Fade(double t, double from, double lasting) => 1 - Math.Pow(1 - Part(t, from, lasting), 3);

    /// <summary>A part eased in and out: slow at both ends.</summary>
    internal static double Smooth(double part) => part < 0.5 ? 4 * part * part * part : 1 - Math.Pow(-2 * part + 2, 3) / 2;

    /// <summary>Whether <paramref name="t"/> falls in any of the spans in which a light stuttering on is lit.</summary>
    internal static bool Lit(double t, params (double From, double Until)[] spans) => spans.Any(span => t >= span.From && t < span.Until);
}

/// <summary>How the title shows its lab (<see cref="TitleEntrance.LightingOf"/>).</summary>
public enum TitleLighting
{
    /// <summary>As the cartridge's title does, the screens' own light and the haze over it where they are on: the lighting off, or play held to the cartridge's.</summary>
    Unlit,

    /// <summary>Lit by the entrance a press that cuts the opening short brings in, resting lit as it ends: the title come in from its opening.</summary>
    ByEntrance,

    /// <summary>Lit as the entrance ends, from the first, without its sounds: the title come back to straight at its rest, from the settings or a demo.</summary>
    LitAtOnce,
}

/// <summary>
/// What the title's lit entrance shows on an update (<see cref="TitleEntrance.At"/>): the strength and reach of each of
/// the lab's lights, the fog's, the logo's and REBIRTH's as they come in, and how far in each part of the rest is.
/// </summary>
/// <param name="Time">The seconds since it began, by which the fog drifts and the dust turns.</param>
/// <param name="Ambient">The room's own light, dark at its brightest.</param>
/// <param name="Larva">How much of the larva shows, from none to all.</param>
/// <param name="Glow">The larva's glow, breathing and swelling as it feeds.</param>
/// <param name="GlowReach">How far its glow reaches, in pixels.</param>
/// <param name="Lamp">The capsule's lamps.</param>
/// <param name="LampReach">How far their light runs along the column, in pixels.</param>
/// <param name="Screen0">The left screen, before its flicker.</param>
/// <param name="Screen1">The right screen, before its flicker.</param>
/// <param name="Fog">How much haze fills the room.</param>
/// <param name="Neon">The wall's blue strips.</param>
/// <param name="NeonReach">How far either side of the column they are lit, in pixels.</param>
/// <param name="LogoLight">The warm light the logo, and REBIRTH as it strikes, throw on the lab.</param>
/// <param name="LogoShown">How much of the logo shows.</param>
/// <param name="LogoBright">How bright it burns, one at its own colours.</param>
/// <param name="LogoOpen">How far it has opened from the middle, from none to all.</param>
/// <param name="RebirthShown">How much of REBIRTH shows.</param>
/// <param name="RebirthBright">How bright it burns, one at its own colours.</param>
/// <param name="Prompt">How much of PRESS START shows.</param>
/// <param name="PromptDown">How far below its place PRESS START stands, in pixels, rising into it.</param>
/// <param name="Copyright">How much of the copyright shows.</param>
/// <param name="Corners">How much of the corner's buttons show.</param>
/// <param name="Update">How much of UPDATE shows.</param>
/// <param name="Tank">How much the tank is picked out in the dark, lit faintly cold and outlined.</param>
/// <param name="Shape">How much the larva shows as a dark shape alone, unlit, before it is shown itself.</param>
/// <param name="FogLight">A faint cold light the air catches, its fog seen by it in the dark.</param>
/// <param name="FogSince">Seconds since the capsule vented and began to pour its cold (<see cref="TitleFog"/>): below none, nothing yet.</param>
/// <param name="FogStops">Seconds after the vent the capsule stops pouring.</param>
/// <param name="FogThick">How thick the capsule's cold lies, as a share of its own thickness.</param>
/// <param name="FogLift">How far the capsule's cold lifts off the floor as it warms, as a share of its whole lift: at 0 it keeps to the floor.</param>
/// <param name="JarDark">How far the capsule's inside is held to one faint light, whatever else lights the scene, as much of it as the dark shape is shown (Shape): 1 through the opening's scenes, so it reads alike in each, and in the entrance until the larva comes up and its glow lights it; 0, not held.</param>
/// <param name="FogNear">How far round the capsule its own cold light catches the fog, in pixels; 0, the whole room.</param>
/// <param name="FogStir">How much its cold moves once it lies: churning and rising, at 1, as in the opening's scenes; less, stiller.</param>
public readonly record struct TitleEntranceLook(
    float Time, float Ambient, float Larva, float Glow, float GlowReach, float Lamp, float LampReach, float Screen0,
    float Screen1, float Fog, float Neon, float NeonReach, float LogoLight, float LogoShown, float LogoBright,
    float LogoOpen, float RebirthShown, float RebirthBright, float Prompt, float PromptDown, float Copyright, float Corners,
    float Update, float Tank = 0, float Shape = 0, float FogLight = 0, float FogSince = -1, float FogStops = float.PositiveInfinity, float FogStir = 1, float FogThick = 1, float FogNear = 0, float FogLift = 1, float JarDark = 0);

/// <summary>What happens of itself at rest (<see cref="TitleEntrance.RestEventAt"/>).</summary>
public enum RestEventKind
{
    /// <summary>The larva heaves hard, and the lights sag.</summary>
    Heave,

    /// <summary>The left screen glitches.</summary>
    LeftScreen,

    /// <summary>The right screen glitches.</summary>
    RightScreen,
}

/// <summary>A happening at rest, of a <paramref name="Kind"/>, starting <paramref name="Start"/> seconds from the entrance's start.</summary>
public readonly record struct RestEvent(RestEventKind Kind, double Start);
