using Engine.Configuration;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Core;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Cinematics;
using Game.Data;
using Game.Enemies;
using Game.Settings;

namespace Game.Tests.Glitches;

/// <summary>
/// Ridley's low health aboard Ceres (#5052): it kills him, and the game then ends in its credits; under TAS SYNC he makes
/// off with the capsule, as on the cartridge.
/// </summary>
public sealed class CeresRidleyDeathChecks
{
    /// <summary>The most updates given to what is waited for: his fight and death, and then the ending whole.</summary>
    private const int MostOfFight = 6000, MostOfEnding = 20000;

    /// <summary>Where the capsule's middle lies on the floor of his room.</summary>
    private const int CapsuleOnFloor = 192;

    [Check]
    public void KilledAboardCeresHeDropsTheCapsuleAndTheStationsEndLeadsToTheCredits()
    {
        using GlitchPlay play = Begin(tasSync: false);
        Ridley ridley = DriveToLowHealth(play);
        StepUntil(play, MostOfFight, () => play.Session.Progress.Has(StoryEvents.CeresSelfDestructStarted));

        Expect.True(play.Session.Progress.Has(StoryEvents.CeresRidleyKilled));
        Expect.True(play.Session.Progress.Has(Bosses.Defeated(Bosses.CeresRidley)));
        Expect.True(play.Session.Service<Escape>().Remaining > 0);

        // Of him only the capsule is left, on the floor.
        Expect.Equal("Baby", string.Join(" ", ridley.GetChildren().OfType<ActorVisual>().Where(visual => visual.Visible).Select(visual => visual.Name.ToString())));
        Expect.Equal(CapsuleOnFloor, ridley.Position.Y.Whole + (int)ridley.GetNode<ActorVisual>("Baby").Position.Y);

        // She leaves as the elevator has her leave.
        play.Session.Service<Escape>().Depart("rooms/crateria/landing_site.room", "AtZebesArrival");
        StepUntil(play, MostOfEnding, () => play.Session.Mode is CeresDestruction);
        Expect.True(play.Session.Saves.Read(play.Session.Slot).Facts.Contains(StoryEvents.CeresRidleyKilled));
        GameMode destruction = play.Session.Mode;
        StepUntil(play, MostOfEnding, () => play.Session.Mode != destruction);
        Expect.True(play.Session.Mode is Ending { StartsAtCredits: true });
        StepUntil(play, MostOfEnding, () => play.Session.Mode is not Ending { IsAtRest: false });
        Expect.True(play.Session.Mode is Ending { IsAtRest: true });
    }

    [Check]
    public void UnderTasSyncHeMakesOffWithTheCapsule()
    {
        using GlitchPlay play = Begin(tasSync: true);
        DriveToLowHealth(play);
        StepUntil(play, MostOfFight, () => play.Session.Progress.Has(StoryEvents.CeresSelfDestructStarted));
        Expect.False(play.Session.Progress.Has(StoryEvents.CeresRidleyKilled));
        Expect.Equal(0, play.Room.Enemies.OfType<Ridley>().Count());
    }

    /// <summary>The hits he takes (#5394): the cartridge's under TAS SYNC, with Redux or without; else three times as many, and Redux's three times those.</summary>
    [Check]
    public void HeTakesThreeTimesTheHitsWherePlayIsNotHeldToTheCartridges()
    {
        Expect.Equal(100, Hits(tasSync: true));
        Expect.Equal(300, Hits(tasSync: false));
        Expect.Equal(100, Hits(tasSync: true, new ProjectMod("redux")));
        Expect.Equal(900, Hits(tasSync: false, new ProjectMod("redux")));

        static int Hits(bool tasSync, params ProjectMod[] mods)
        {
            using GlitchPlay play = Begin(tasSync, mods);
            return play.Room.Enemies.OfType<Ridley>().Single().HitsToEndFight;
        }
    }

    private static GlitchPlay Begin(bool tasSync, params ProjectMod[] mods)
    {
        var play = new GlitchPlay("rooms/ceres/ceres_ridley.room", PixelPosition.FromWhole(60, 171), Facing.Right, projectMods: mods, tasSync: tasSync);
        play.Session.Configuration.Update<PlaySettings>(group => group with { TasSync = tasSync });
        return play;
    }

    /// <summary>Plays to his fight and gives him the hits that bring him low.</summary>
    private static Ridley DriveToLowHealth(GlitchPlay play)
    {
        Ridley ridley = play.Room.Enemies.OfType<Ridley>().Single();
        Collider body = ridley.GetNode<Collider>("Part1");
        var shot = new Hit(20, HitSide.Player, new HitKind(HitKinds.Beam));
        StepUntil(play, MostOfFight, () => ridley.IsHitBy(HitSide.Player));
        for (int hit = 0; hit < ridley.HitsToEndFight; hit++)
            ridley.TakeHit(shot, body);
        return ridley;
    }

    /// <summary>Plays on, Samus kept whole, until <paramref name="reached"/> holds, which it must within <paramref name="most"/> updates.</summary>
    private static void StepUntil(GlitchPlay play, int most, Func<bool> reached)
    {
        for (int update = 0; update < most; update++)
        {
            if (reached())
                return;
            play.Samus.Inventory.Fill(Inventory.Energy);
            play.Step();
        }

        throw new CheckFailedException($"What was waited for did not come within {most} updates.");
    }
}
