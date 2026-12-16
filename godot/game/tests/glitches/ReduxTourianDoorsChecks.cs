using Engine.Actors;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World.Objects;
using Game.Data;

namespace Game.Tests.Glitches;

/// <summary>
/// Super Metroid Redux's Fixed Tourian Unlocked Doors (#4806) as an option of the project's mod <c>redux</c>, TOURIAN
/// DOORS: the doors back from the baby Metroid's room, Big Boy's and Dust Torizo's right doors, are grey doors held
/// shut until the baby Metroid has drained Samus and lets her go, and open for good once shot. Redux records Tourian's
/// Torizo bit then ($A9:F29A, $80:81A6) and its rooms' grey doors ($8F:C823, $8F:C836) wait on that bit and keep their
/// door bits. Nothing of it but the option's data: a rule of the moment the baby
/// Metroid lets her go, and the caps of the two rooms.
/// </summary>
public sealed class ReduxTourianDoorsChecks
{
    private const string BigBoy = "rooms/tourian/big_boy.room";

    private const string DustTorizo = "rooms/tourian/dust_torizo.room";

    /// <summary>The fact the option has the baby Metroid record as it lets her go.</summary>
    private const string LetGo = "baby_metroid_let_samus_go";

    /// <summary>The most updates any one step of a check may take before it is taken to have failed.</summary>
    private const int Most = 3000;

    /// <summary>
    /// Brought into Big Boy's room through its right door, she finds that door shut behind her as a grey door held
    /// shut, and it stays so while the baby Metroid drains her; as her energy falls below 2 and it lets her go, the
    /// option's fact is recorded and the door is held no longer. Without the option the door is the scene's blue one,
    /// never held, and nothing is recorded.
    /// </summary>
    [Check]
    public void BigBoysDoorIsHeldShutUntilTheBabyMetroidLetsHerGo()
    {
        Drain off = Drained([new ProjectMod("redux")]);
        Expect.Equal("objects/door_cap_blue_left.json", off.Cap, "the door's cap without the option");
        Expect.False(off.SealedOnEntry, "without the option the door is not held shut as she comes in");
        Expect.False(off.SealedWhileDrained, "without the option the door is not held shut while she is drained");
        Expect.False(off.Recorded, "without the option nothing is recorded as the baby Metroid lets her go");

        Drain on = Drained([new ProjectMod("redux", "tourian_doors")]);
        Expect.Equal("objects/door_cap_grey_left.json", on.Cap, "the door's cap with the option");
        Expect.True(on.SealedOnEntry, "with the option the door is held shut behind her as she comes in");
        Expect.True(on.SealedWhileDrained, "with the option the door is held shut while she is drained");
        Expect.True(on.Recorded, "the option's fact is recorded as the baby Metroid lets her go");
        Expect.Equal(1, on.EnergyAtRecord, "her energy as it lets her go");
        Expect.False(on.SealedAfter, "once it has let her go the door is held shut no longer");
    }

    /// <summary>
    /// Brought into Dust Torizo's room through its right door, she shoots it: with the option it is held shut and the
    /// shots do nothing until the baby Metroid's fact is recorded, after which they open it and it is remembered, so
    /// that it comes back plain, held shut no longer. Without the option a shot opens it at once and nothing is
    /// remembered.
    /// </summary>
    [Check]
    public void DustTorizosDoorOpensOnlyOnceTheBabyMetroidHasLetHerGo()
    {
        using (var off = new GlitchPlay(DustTorizo, PixelPosition.FromWhole(440, 136), Facing.Left,
                   projectMods: [new ProjectMod("redux")], tasSync: false))
        {
            Expect.True(ShotOpen(off), "without the option a shot opens the door");
            Expect.False(off.Session.Progress.Has("dust_torizo_grey_door_facing_left"),
                "without the option the door's opening is not remembered");
        }

        using var on = new GlitchPlay(DustTorizo, PixelPosition.FromWhole(440, 136), Facing.Left,
            projectMods: [new ProjectMod("redux", "tourian_doors")], tasSync: false);
        Expect.False(ShotOpen(on), "with the option her shots leave the door shut until the baby Metroid lets her go");
        Expect.True(Cap(on).IsSealed, "with the option the door is held shut");

        on.Session.Progress.Record(LetGo);
        Expect.True(ShotOpen(on), "once the baby Metroid has let her go a shot opens the door");
        Expect.True(on.Session.Progress.Has("dust_torizo_grey_door_facing_left"), "the door's opening is remembered");

        on.RestartThrough("ToBlueHopper", Facing.Left);
        on.Steps(40);
        Expect.False(Cap(on).IsSealed, "coming back once it is remembered, the door is held shut no longer");
        Expect.True(ShotOpen(on), "coming back once it is remembered, a shot opens the door");
    }

    /// <summary>The cap at the right door of the room <paramref name="play"/> is in.</summary>
    private static Barrier Cap(GlitchPlay play) => play.Room.GetNode<Barrier>("BlueCap");

    /// <summary>
    /// Brings her into the room through its right door, turns her to the door and shoots it for a while; gives whether
    /// it opened.
    /// </summary>
    private static bool ShotOpen(GlitchPlay play)
    {
        play.RestartThrough("ToBlueHopper", Facing.Left);
        play.Steps(40);
        play.Step(GameAction.Right);
        for (int update = 0; update < 120 && !Cap(play).IsOpen; update++)
            play.Step(update % 16 < 8 ? [GameAction.Attack, Actions.AngleUp] : [Actions.AngleUp]);
        return Cap(play).IsOpen;
    }

    /// <summary>
    /// Brings her into Big Boy's room through its right door, walks her left into the baby Metroid's arena and stands
    /// her there until it has drained her and let her go, with <paramref name="mods"/> laid.
    /// </summary>
    private static Drain Drained(IReadOnlyList<ProjectMod> mods)
    {
        using var play = new GlitchPlay(BigBoy, PixelPosition.FromWhole(960, 136), Facing.Left, projectMods: mods,
            tasSync: false);
        play.RestartThrough("ToDustTorizo", Facing.Left);
        play.Steps(30);
        Barrier cap = Cap(play);
        (string file, bool sealedOnEntry) = (cap.DataFile, cap.IsSealed);

        // She jumps the steps up to the arena as she goes.
        for (int update = 0; update < Most && play.Samus.Position.X.Whole > 600; update++)
            play.Step(update % 40 < 20 ? [GameAction.Left, GameAction.Jump] : [GameAction.Left]);

        // She stands until it has drained her below 2 and let her fall.
        Progress progress = play.Session.Progress;
        bool sealedThroughout = true;
        int energyAtRecord = -1;
        for (int update = 0; update < Most && energyAtRecord < 0; update++)
        {
            sealedThroughout &= cap.IsSealed;
            play.Step();
            if (play.Samus.State is DrainedState)
                energyAtRecord = play.Samus.Inventory.Amount(Inventory.Energy);
        }

        if (energyAtRecord < 0)
            throw new CheckFailedException($"The baby Metroid did not let her go within {Most} updates.");
        play.Steps(10);
        return new Drain(file, sealedOnEntry, sealedThroughout, progress.Has(LetGo), energyAtRecord, cap.IsSealed);
    }

    /// <summary>
    /// What happened at Big Boy's right door as the baby Metroid drained her, as <see cref="Drained"/> finds.
    /// </summary>
    private sealed record Drain(string Cap, bool SealedOnEntry, bool SealedWhileDrained, bool Recorded,
        int EnergyAtRecord, bool SealedAfter);
}
