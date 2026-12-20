using Engine.Configuration;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;
using Game.Effects;
using Game.Settings;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The Ceres escape shaft's steam as drawn in depth (<see cref="SteamJet"/>): its puffs blow unevenly, and a blast that
/// knocks the room while a vent is blowing makes that puff gush, and fires no puff of its own. Its timing, which play reads, is the vents'.
/// </summary>
public sealed class CeresSteamChecks
{
    /// <summary>How long the shaft is watched: from before it first turns to well into its swing.</summary>
    private const int Updates = 900;

    /// <summary>
    /// With 3D EFFECTS on, the vents' puffs do not all blow alike, nor does one vent blow its puffs alike; and a puff
    /// gushes harder midway only on an update the room is shown knocked aside, and some do.
    /// </summary>
    [Check]
    public void TheShaftsSteamBlowsUnevenlyAndGushesAtBlasts()
    {
        (List<float>[] strengths, int gushes, bool gushedUnknocked, _, _, _) = Watch(effects3D: true);
        float[] all = [.. strengths.SelectMany(each => each)];
        Expect.True(all.Distinct().Count() >= 3, $"its puffs blow at several strengths, not {string.Join(", ", all.Distinct())}");
        Expect.True(strengths.Any(vent => vent.Zip(vent.Skip(1)).Any(pair => pair.First != pair.Second)),
            "a vent blows one puff harder than the next");
        Expect.True(gushes > 0, "a blast makes a puff gush");
        Expect.False(gushedUnknocked, "a puff gushes only as the room is knocked");
    }

    /// <summary>
    /// With 3D EFFECTS on, as the room swings its steam leaves along its turned pipe yet rises to the screen's top, and
    /// a lurch leaves the steam in the air behind a few pixels, caught up with before long.
    /// </summary>
    [Check]
    public void TheShaftsSteamRisesUprightAndTrailsLurches()
    {
        Watched watched = Watch(effects3D: true);
        Expect.True(watched.MostTurned > 0.05, $"the steam leaves along its pipe as the room swings, turned at most {watched.MostTurned}");
        Expect.True(watched.MostAskew < 0.01, $"its steam rises to the screen's top, {watched.MostAskew} off it at most");
        Expect.True(watched.MostLeftBehind >= 1, $"a lurch leaves the steam behind, at most {watched.MostLeftBehind} pixels");
        Expect.True(watched.MostLeftBehind < 12, $"it is caught up with, not lost: {watched.MostLeftBehind} pixels behind at most");
    }

    /// <summary>With 3D EFFECTS off the vents' own pictures show: no puffs of steam, none gushing.</summary>
    [Check]
    public void WithThreeDEffectsOffTheVentsShowTheirOwnPictures()
    {
        (List<float>[] strengths, int gushes, _, _, _, _) = Watch(effects3D: false);
        Expect.Equal(0, strengths.Sum(vent => vent.Count), "puffs blown");
        Expect.Equal(0, gushes, "gushes");
    }

    /// <summary>
    /// Watches the shaft's vents for <see cref="Updates"/> updates, the way to the elevator blown open: how hard each of
    /// each vent's puffs blew (by how hard it is slowed), how many puffs gushed midway, and whether one did as the room
    /// was shown still.
    /// </summary>
    private static Watched Watch(bool effects3D)
    {
        using var play = new GlitchPlay("rooms/ceres/ceres_elevator.room", PixelPosition.FromWhole(128, 660), Facing.Right, tasSync: false);
        play.Session.Configuration.Update<DisplaySettings>(display => display with { Lights = true, Effects3D = effects3D, ReducedMotion = false });
        play.Session.Progress.Record(Bosses.Defeated(Bosses.CeresRidley));
        play.Session.Progress.Record(StoryEvents.CeresSelfDestructStarted);
        play.Session.Progress.Record(StoryEvents.CeresElevatorDoorDestroyed);
        play.Restart(PixelPosition.FromWhole(128, 660), Facing.Right);
        SteamJet[] vents = [.. Below<SteamJet>(play.Room)];
        Expect.True(vents.Length > 5, $"the shaft has its vents, not {vents.Length}");
        var strengths = vents.Select(_ => new List<float>()).ToArray();
        var blowing = new bool[vents.Length];
        int gushes = 0;
        bool gushedUnknocked = false;
        double mostTurned = 0, mostAskew = 0;
        float mostLeftBehind = 0;
        for (int update = 0; update < Updates; update++)
        {
            play.Step();
            bool knocked = play.Room.ShownTurn is { Moved: var moved } && moved != Vector2I.Zero;
            for (int vent = 0; vent < vents.Length; vent++)
            {
                var jet = vents[vent].GetNode<CpuParticles2D>("Jet");
                float slowing = jet.DampingMin;
                vents[vent]._Process(1 / 60.0);
                if (jet.Emitting && blowing[vent] && jet.DampingMin != slowing)
                {
                    gushes++;
                    gushedUnknocked |= !knocked;
                }

                mostTurned = Math.Max(mostTurned, Math.Abs(jet.Rotation));
                mostAskew = Math.Max(mostAskew, Math.Abs(jet.Gravity.Rotated(jet.Rotation).Angle() + Math.PI / 2));
                mostLeftBehind = Math.Max(mostLeftBehind, jet.Position.Length());
                if (jet.Emitting && !blowing[vent])
                    strengths[vent].Add(jet.DampingMin);
                blowing[vent] = jet.Emitting;
            }
        }

        return new Watched(strengths, gushes, gushedUnknocked, mostTurned, mostAskew, mostLeftBehind);
    }

    /// <summary>
    /// What was seen of the vents: how hard each vent's puffs blew, how many puffs gushed and whether one did as the
    /// room was shown still, how far a jet was most turned, how far, in radians, its steam most rose off the screen's
    /// top, and how far, in pixels, its steam was most left behind.
    /// </summary>
    private sealed record Watched(List<float>[] Strengths, int Gushes, bool GushedUnknocked, double MostTurned, double MostAskew, float MostLeftBehind);

    /// <summary>Every node of type <typeparamref name="T"/> under <paramref name="node"/>.</summary>
    private static IEnumerable<T> Below<T>(Node node) where T : Node
    {
        foreach (Node child in node.GetChildren())
        {
            if (child is T found)
                yield return found;
            foreach (T deeper in Below<T>(child))
                yield return deeper;
        }
    }
}
