using Godot;
using System.Linq;

namespace Game.Menus;

/// <summary>
/// The lit opening's scenes between its cards, a tease of the entrance to come: dark, each a close look at one part of
/// the lab, out of the dark and back into it, lit by one light alone. First the empty-seeming capsule, a dark shape in its
/// glass that can't be made out until one faint green pulse in it; then the two monitors stuttering awake with a buzz and
/// dying; then the dead lying in the fog, in silence. The larva itself is kept for the entrance
/// (<see cref="TitleEntrance"/>), which lights the whole lab from the dark. Under the theme
/// (<see cref="TitleEntrance.ThemeMusic"/>), begun with the first card, the last scene lasts as long as it takes
/// for the entrance to begin where the theme's own cut of it does, whatever the cards' words. Presentation alone.
/// </summary>
public static class TitleCloseUps
{
    /// <summary>How many scenes there are.</summary>
    public const int Count = 3;

    /// <summary>
    /// How long each scene but the last lasts, in updates: the capsule's longest, for its fog to pour and slowly fill the
    /// room as the monitors' scene finds it.
    /// </summary>
    private static readonly int[] Lastings = [310, 190];

    /// <summary>The fewest updates the last scene is given, however long the cards are.</summary>
    public const int ShortestLast = 120;

    /// <summary>
    /// The update of the opening, from its first, the entrance begins on under the theme: 19.59 seconds into it, where
    /// the entrance's own cut of it begins (<see cref="TitleEntrance.ThemeEntranceCut"/>).
    /// </summary>
    public const int EntranceOnTheTheme = 1175;

    /// <summary>
    /// The update of the monitors' scene, the second, its buzz (<see cref="TitleEntrance.BuzzPath"/>) starts on: as the
    /// right one first stutters on.
    /// </summary>
    public const int MonitorsBuzzUpdate = 24;

    /// <summary>The update of the monitors' scene the left monitor first stutters on, and its own buzz (<see cref="TitleEntrance.LeftBuzzPath"/>) with it.</summary>
    public const int LeftMonitorBuzzUpdate = 72;

    /// <summary>The update of the monitors' scene the left monitor first glitches out as the scene ends, its dying (<see cref="TitleEntrance.LeftDiesPath"/>) heard from it.</summary>
    public const int LeftMonitorDiesUpdate = 132;

    /// <summary>The update of the monitors' scene the right monitor first glitches out as the scene ends (<see cref="TitleEntrance.RightDiesPath"/>).</summary>
    public const int RightMonitorDiesUpdate = 138;

    /// <summary>The capsule the first scene looks at, in the floor's own points.</summary>
    private static readonly Vector2 Capsule = new(122, 144);

    /// <summary>How far the first scene's look sinks as it draws closer, in the floor's own points, to bring the capsule's base and what pours from it in.</summary>
    private const float CapsuleBaseDrop = 6;

    /// <summary>The point of the floor between the two monitors, a little below them, in the floor's own points.</summary>
    private static readonly Vector2 Monitors = new(128, 150);

    /// <summary>The faint cold light the fog is seen by in the second and third scenes, as the capsule's own light shows it in the first.</summary>
    private const double FogSeen = 1.0;

    /// <summary>
    /// When the capsule vents in the first scene, in seconds into it, once it is seen (<see cref="TitleFog"/>): its
    /// cold pours on, unseen through the cards, as the opening goes on.
    /// </summary>
    public const double VentsAt = 1.3;

    /// <summary>
    /// When the capsule stops pouring, in seconds after the vent, as the monitors die: by the dead's scene what it
    /// poured drains off their ledge, showing them, and lies on below.
    /// </summary>
    public const double PourStops = 7;

    /// <summary>
    /// How far the capsule's cold has lifted off the floor in the monitors' scene and as the dead's begins, a share of
    /// its whole lift: still low, as the first scene left it and as the entrance finds it, lifting only as the dead are shown.
    /// </summary>
    private const double FloorLift = 0.2;

    /// <summary>How far the capsule's cold has lifted by the end of the dead's scene, a share of its whole lift (<see cref="FloorLift"/>).</summary>
    private const double DeadLift = 0.6;

    /// <summary>The dead lying before the capsule, in the floor's own points.</summary>
    private static readonly Vector2 Dead = new(208, 190);

    /// <summary>How long scene <paramref name="scene"/> lasts, in updates, the cards lasting <paramref name="cards"/> together.</summary>
    public static int LastingOf(int scene, int cards)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(scene);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(scene, Count);
        return scene < Count - 1 ? Lastings[scene] : Math.Max(ShortestLast, EntranceOnTheTheme - cards - Lastings.Sum());
    }

    /// <summary>
    /// What scene <paramref name="scene"/> shows on <paramref name="update"/> of the <paramref name="lasting"/> it
    /// lasts, <paramref name="opened"/> updates since the first scene began (the cards between going on): how much of
    /// the floor there is to a pixel of the screen, the point of the floor at the middle of the standard screen, and the
    /// lab's look.
    /// </summary>
    public static TitleCloseUp At(int scene, int update, int lasting, int opened)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(update);
        ArgumentOutOfRangeException.ThrowIfLessThan(lasting, 1);
        double t = (double)update / TitleEntrance.UpdatesPerSecond, whole = (double)lasting / TitleEntrance.UpdatesPerSecond;
        double through = Math.Clamp((double)update / lasting, 0, 1);
        // Out of the dark, and back into it by the scene's end.
        double shown = TitleEntrance.Fade(t, 0, 0.6) * (1 - TitleEntrance.Fade(t, whole - 0.7, 0.6));
        double breath = 0.82 + 0.18 * Math.Cos(t * Math.Tau / 0.667);
        // The capsule's cold goes on pouring and spreading whatever is shown, the cards between scenes too.
        double since = (double)opened / TitleEntrance.UpdatesPerSecond - VentsAt;
        TitleEntranceLook dark = default(TitleEntranceLook) with
        {
            Time = (float)t, GlowReach = 40, LampReach = 24, NeonReach = 20, RebirthBright = 1, LogoBright = 1,
            FogSince = (float)since, FogStops = (float)PourStops, FogStir = 1, FogThick = 1, FogLift = (float)FloorLift, Fog = 0.5f, JarDark = 1, Tank = (float)(TitleEntrance.TankAlone * shown),
            // The tank's own cold catches the fog only about its foot, as under the logo; the scenes' own light shows the rest.
            FogNear = TitleEntrance.EntranceFogNear,
        };
        switch (scene)
        {
            case 0:
            {
                // The capsule alone, its glass and rim picked out of the dark, drawn slowly closer and down to its base: a
                // dark shape in it that can't be made out; then it vents with a hiss, and its cold begins to pour from under
                // the base; one faint green pulse in the glass near the end, the first sign of life.
                double stirs = Math.Pow(Math.Sin(Math.PI * TitleEntrance.Part(t, whole - 1.6, 0.9)), 2);
                float closer = (float)TitleEntrance.Smooth(through);
                return new(0.72 - 0.05 * closer, Capsule + new Vector2(0, CapsuleBaseDrop * closer),
                    dark with
                    {
                        Ambient = (float)(0.12 * shown), Shape = (float)shown,
                        FogLight = (float)(0.6 * FogSeen * shown), Glow = (float)(1.1 * stirs * shown), GlowReach = 40,
                    });
            }

            case 1:
            {
                // The two monitors, seen together across the desks: the right one stutters awake in the dark, its green
                // cast over its desk, and the left one answers it; both glitch, and die: someone was watching something here.
                double fades = 1 - TitleEntrance.Fade(t, whole - 0.8, 0.6);
                double right = (TitleEntrance.Lit(t, (0.4, 0.45), (0.55, 0.58), (0.72, 2.3), (2.36, 2.4), (2.5, double.MaxValue)) ? 1 : 0) * fades;
                double left = (TitleEntrance.Lit(t, (1.2, 1.24), (1.34, 1.38), (1.5, 2.2), (2.3, 2.34), (2.46, double.MaxValue)) ? 1 : 0) * fades;
                return new(0.6, Monitors + new Vector2(7 - 14 * (float)through, 4),
                    dark with { Screen0 = (float)left, Screen1 = (float)right, Ambient = (float)(0.2 * shown), Shape = (float)shown,
                        FogLight = (float)(0.6 * FogSeen * shown), FogThick = 1.25f });
            }

            case 2:
            {
                // The dead, close to and still, in silence, in a faint cold light, under the cold the capsule poured, low on
                // the floor as the monitors' scene left it: it lifts as it warms and drifts apart around them, showing
                // them, to lie on either side.
                double clears = TitleEntrance.Smooth(TitleEntrance.Part(t, 1.0, whole - 1.6));
                return new(0.42, Dead + new Vector2(0, 3),
                    dark with
                    {
                        Ambient = (float)((0.38 + 0.14 * clears) * shown), Shape = (float)shown, FogLight = (float)(FogSeen * shown),
                        // It lifts slowly, through the whole scene, and only partway: most of it stays low.
                        FogLift = (float)(FloorLift + (DeadLift - FloorLift) * TitleEntrance.Part(t, 0.4, whole - 0.4)),
                    });
            }

            default:
                throw new ArgumentOutOfRangeException(nameof(scene), scene, $"The opening has {Count} scenes.");
        }
    }
}

/// <summary>A moment of one of the lit opening's scenes (<see cref="TitleCloseUps"/>).</summary>
/// <param name="PerPixel">How much of the floor there is to a pixel of the screen.</param>
/// <param name="Middle">The point of the floor at the middle of the standard screen, in the floor's own points.</param>
/// <param name="Look">How the lab is lit.</param>
public readonly record struct TitleCloseUp(double PerPixel, Vector2 Middle, TitleEntranceLook Look);
