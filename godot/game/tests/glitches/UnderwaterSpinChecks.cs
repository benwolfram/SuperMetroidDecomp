using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;

namespace Game.Tests.Glitches;

/// <summary>Checks of what a spin wholly under a liquid asks to be heard.</summary>
public sealed class UnderwaterSpinChecks
{
    /// <summary>
    /// A spin jump wholly under water without the gravity suit asks for the underwater spin's sound on the updates the
    /// cartridge asks for it, as the spin's frames 0 and 8 end (#3780). The updates are the original CPU's: a room of
    /// water from row 8, Samus standing at 64,235 facing right, right held from update 5 and the jump from update 8,
    /// with nothing equipped and with the space jump and screw attack, which a spin under water does not take up. Both
    /// ask on updates 15, 59 and 103.
    /// </summary>
    [Check]
    public void ASpinUnderWaterAsksForItsSoundWhenTheCartridgesDoes()
    {
        int[] cartridge = [15, 59, 103];
        foreach (bool equipped in new[] { false, true })
        {
            var rows = new string[32];
            for (int row = 0; row < 32; row++)
            {
                rows[row] = string.Concat(Enumerable.Range(0, 16).Select(column =>
                    row is 0 or 16 || (row < 16 && column is 0 or 15) ? '#' : '.'));
            }

            var room = new GlitchRoom("underwater_spin", rows) { Liquid = ("liquids/water.json", 8) };
            using var play = new GlitchPlay(room, PixelPosition.FromWhole(64, 235), Facing.Right);
            if (equipped)
            {
                play.Samus.Inventory.Grant(Equipment.SpaceJump);
                play.Samus.Inventory.Grant(Equipment.ScrewAttack);
            }

            play.Session.Sounds.TakeAccepted();
            var heard = new List<int>();
            for (int update = 0; update < 110; update++)
            {
                var held = new List<GameAction>();
                if (update >= 5)
                    held.Add(GameAction.Right);
                if (update >= 8)
                    held.Add(GameAction.Jump);
                play.Step([.. held]);
                if (play.Session.Sounds.TakeAccepted().Any(sound => sound.Sound == Sounds.UnderwaterSpinJump))
                    heard.Add(update);
            }

            Expect.Equal(string.Join(",", cartridge), string.Join(",", heard), $"equipped {equipped}: the updates the underwater spin's sound is asked on");
        }
    }

    /// <summary>
    /// A wall jump under water without the gravity suit holds each of its pictures 3 updates longer, as every picture of
    /// hers there: its launch's two of 5 and then the spin's of 3 and 2; and let go of, the spin it goes into goes on so
    /// from its own second picture (#5060; $91:B491, $90:82DC, $91:F634). Out of water none is held longer.
    /// </summary>
    [Check]
    public void AWallJumpUnderWaterHoldsItsPicturesLonger()
    {
        foreach (bool water in new[] { true, false })
        {
            var rows = new string[64];
            for (int row = 0; row < rows.Length; row++)
                rows[row] = string.Concat(Enumerable.Range(0, 16).Select(column => row is 0 or 63 || column is 0 or 15 ? '#' : '.'));
            var room = new GlitchRoom(water ? "wall_jump_water" : "wall_jump_air", rows) { Liquid = water ? ("liquids/water.json", 8) : null };
            using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 900), Facing.Right);
            play.Samus.ChangeState(new Engine.Actors.WallJumpingState());
            play.HoldAlready(GameAction.Jump);
            int more = water ? 3 : 0;
            string[] launching = Shown(play, 2 * (5 + more) + 2 * (5 + 2 * more) + 1, GameAction.Jump);
            Expect.Equal($"{5 + more},{5 + more},{3 + more},{2 + more},{3 + more},{2 + more}", string.Join(",", Lengths(launching).Take(6)), $"water {water}: the wall jump's");
            string[] spinning = Shown(play, 4 * (3 + more));
            Expect.Equal($"{3 + more},{2 + more},{3 + more}", string.Join(",", Lengths(spinning).Take(3)), $"water {water}: the spin's it goes into");
        }
    }

    /// <summary>
    /// A spin under water that turns while it is braced against a wall goes on from the first picture of its turn, each
    /// held the longer (#5060): its count, which the braced picture had stopped, was not taken up again.
    /// </summary>
    [Check]
    public void ASpinTurnedWhileBracedUnderWaterHoldsItsPicturesLonger()
    {
        var rows = new string[64];
        for (int row = 0; row < rows.Length; row++)
            rows[row] = string.Concat(Enumerable.Range(0, 16).Select(column => row is 0 or 63 || column is 0 or 15 ? '#' : '.'));
        using var play = new GlitchPlay(new GlitchRoom("braced_water", rows) { Liquid = ("liquids/water.json", 8) }, PixelPosition.FromWhole(22, 900), Facing.Left);
        var spin = new SpinJumpingState(SpinJumpingState.Start.FromGround);
        play.Samus.ChangeState(spin);
        play.Steps(2);
        for (int update = 0; update < 60 && !spin.Look.EndsWith("_wall_ready", StringComparison.Ordinal); update++)
            play.Step(GameAction.Right);
        Expect.True(spin.Look.EndsWith("_wall_ready", StringComparison.Ordinal), $"she is braced against the wall, not at {play.Samus.Position} in {play.Samus.State.GetType().Name} looking {spin.Look}");
        play.Steps(1);
        string[] turned = Shown(play, 14, play.Samus.Facing == Facing.Left ? GameAction.Right : GameAction.Left);
        Expect.Equal("6,5", string.Join(",", Lengths(turned).Take(2)));
    }

    /// <summary>The picture Samus shows after each of so many updates with <paramref name="held"/> held.</summary>
    private static string[] Shown(GlitchPlay play, int updates, params GameAction[] held)
    {
        var shown = new string[updates];
        for (int update = 0; update < updates; update++)
        {
            play.Step(held);
            shown[update] = play.Samus.GetChildren().OfType<SamusVisual>().Single().GetNode<Engine.Actors.Components.ActorVisual>("Picture").Picture;
        }

        return shown;
    }

    /// <summary>How many updates each picture is shown in turn.</summary>
    private static List<int> Lengths(string[] shown)
    {
        var lengths = new List<int>();
        for (int at = 0; at < shown.Length; at++)
        {
            if (at > 0 && shown[at] == shown[at - 1])
                lengths[^1]++;
            else
                lengths.Add(1);
        }

        return lengths;
    }
}
