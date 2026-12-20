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
    private const int Watched = 900;

    /// <summary>
    /// With 3D EFFECTS on, the vents' puffs do not all blow alike, nor does one vent blow its puffs alike; and a puff
    /// gushes harder midway only on an update the room is shown knocked aside, and some do.
    /// </summary>
    [Check]
    public void TheShaftsSteamBlowsUnevenlyAndGushesAtBlasts()
    {
        (List<float>[] strengths, int gushes, bool gushedUnknocked) = Watch(effects3D: true);
        float[] all = [.. strengths.SelectMany(each => each)];
        Expect.True(all.Distinct().Count() >= 3, $"its puffs blow at several strengths, not {string.Join(", ", all.Distinct())}");
        Expect.True(strengths.Any(vent => vent.Zip(vent.Skip(1)).Any(pair => pair.First != pair.Second)),
            "a vent blows one puff harder than the next");
        Expect.True(gushes > 0, "a blast makes a puff gush");
        Expect.False(gushedUnknocked, "a puff gushes only as the room is knocked");
    }

    /// <summary>With 3D EFFECTS off the vents' own pictures show: no puffs of steam, none gushing.</summary>
    [Check]
    public void WithThreeDEffectsOffTheVentsShowTheirOwnPictures()
    {
        (List<float>[] strengths, int gushes, _) = Watch(effects3D: false);
        Expect.Equal(0, strengths.Sum(vent => vent.Count), "puffs blown");
        Expect.Equal(0, gushes, "gushes");
    }

    /// <summary>
    /// Watches the shaft's vents for <see cref="Watched"/> updates, the way to the elevator blown open: how hard each of
    /// each vent's puffs blew (by how hard it is slowed), how many puffs gushed midway, and whether one did as the room
    /// was shown still.
    /// </summary>
    private static (List<float>[] Strengths, int Gushes, bool GushedUnknocked) Watch(bool effects3D)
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
        for (int update = 0; update < Watched; update++)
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

                if (jet.Emitting && !blowing[vent])
                    strengths[vent].Add(jet.DampingMin);
                blowing[vent] = jet.Emitting;
            }
        }

        return (strengths, gushes, gushedUnknocked);
    }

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
