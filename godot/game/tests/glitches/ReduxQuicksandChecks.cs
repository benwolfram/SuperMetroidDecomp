using Engine.Actors;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;

namespace Game.Tests.Glitches;

/// <summary>
/// Super Metroid Redux's quicksand as an option of the project's mod <c>redux</c>, QUICKSAND: the quicksand surface
/// pulls her down by nothing as she rises or falls in it, a 256th of a pixel with the Gravity Suit, and lets her rise
/// at up to six pixels an update, and a fast sand fall pulls her down by nothing; nothing of it but the two blocks'
/// data.
/// </summary>
public sealed class ReduxQuicksandChecks
{
    private const string EastSandHall = "res://game/rooms/maridia/east_sand_hall.tscn";

    /// <summary>The project's mod of Super Metroid Redux, with its quicksand on and its other options off.</summary>
    private static readonly ProjectMod Quicksand = new("redux", "quicksand");

    /// <summary>The project's mod of Super Metroid Redux, with its quicksand off.</summary>
    private static readonly ProjectMod Without = new("redux", "one_shot_doors");

    /// <summary>The project's mod of Super Metroid Redux, with its physics on and its quicksand off.</summary>
    private static readonly ProjectMod PhysicsAlone = new("redux", "physics");

    /// <summary>
    /// In East Sand Hall, standing in the quicksand surface with the Gravity Suit, she sinks as on the cartridge, and a
    /// jump held then leaves the sand at its own speed with Quicksand on: her first move up is the jump's 4.875 pixels
    /// less the surface's pull of a 256th of a pixel ($84:B48D), and she rises well clear of it. Without it the surface
    /// holds her rise to 3.5 pixels an update ($84:B495) and pulls her 2 down ($84:B48D), so she moves up by 1.5 and
    /// sinks back. Without the suit she leaves it with the option, and sinks deeper without it ($84:B48B, $84:B493).
    /// </summary>
    [Check]
    public void QuicksandLetsHerJumpOutOfTheSurface()
    {
        Jump redux = JumpOut(Quicksand, suit: true);
        Jump stock = JumpOut(Without, suit: true);
        Expect.Equal(stock.Standing, redux.Standing, "with the suit, she stands in the sand where she does without it");
        Expect.Equal(Pixels.FromParts(0, 3 * Pixels.FractionsPerPixel / 16), redux.Sinking,
            "with the suit, standing she sinks as on the cartridge");
        Expect.Equal(-Pixels.FromNumber(4.875) + Pixels.FromParts(0, Pixels.FractionsPerPixel / 256), redux.FirstRise,
            "with the suit, the jump's first move up with the option");
        Expect.Equal(-Pixels.FromNumber(1.5), stock.FirstRise, "with the suit, the jump's first move up without it");
        Expect.True(redux.Highest < redux.Standing - Pixels.FromWhole(64),
            $"with the suit, she rose {redux.Standing - redux.Highest} above the sand with the option");
        Expect.True(stock.Highest > stock.Standing - Pixels.FromWhole(16),
            $"with the suit, she rose {stock.Standing - stock.Highest} above the sand without the option");

        Jump plainRedux = JumpOut(Quicksand, suit: false);
        Jump plainStock = JumpOut(Without, suit: false);
        Expect.True(plainRedux.Highest < plainRedux.Standing - Pixels.FromWhole(16),
            $"without the suit, she rose {plainRedux.Standing - plainRedux.Highest} above the sand with the option");
        Expect.True(plainStock.Lowest > plainStock.Standing + Pixels.FromWhole(16),
            $"without the suit, she sank {plainStock.Lowest - plainStock.Standing} deeper without the option");
    }

    /// <summary>
    /// Falling in one of East Sand Hall's fast sand falls, each update moves her by her own speed alone with Quicksand
    /// on, as Redux's setup ($84:B4B6) gives her no extra move down; without it, and with Redux's physics alone, by
    /// her speed and the cartridge's 1.75 pixels more.
    /// </summary>
    [Check]
    public void QuicksandLetsAFastSandFallPullHerNoMore()
    {
        foreach (bool suit in new[] { false, true })
        {
            ExpectSandFallPull(Quicksand, suit, Pixels.Zero, "with the option");
            ExpectSandFallPull(Without, suit, Pixels.FromNumber(1.75), "without the option");
            ExpectSandFallPull(PhysicsAlone, suit, Pixels.FromNumber(1.75), "with Redux's physics alone");
        }
    }

    /// <summary>
    /// Begins play in East Sand Hall with <paramref name="mod"/> laid and its enemies gone, Samus at
    /// <paramref name="at"/>, with the Gravity Suit or not.
    /// </summary>
    private static GlitchPlay Play(ProjectMod mod, PixelPosition at, bool suit)
    {
        var play = new GlitchPlay(EastSandHall, at, Facing.Right, projectMods: [mod], tasSync: false);
        foreach (Enemy enemy in play.Room.Enemies.ToList())
            play.Room.Remove(enemy);
        if (suit)
            play.Samus.Inventory.Grant(Equipment.GravitySuit);
        return play;
    }

    /// <summary>
    /// Drops her into the quicksand surface between two of East Sand Hall's sand falls, lets her stand in it, and holds
    /// jump: where she stood, how far she sank on the update before the jump, her first move up, and the highest and
    /// lowest she came in the 30 updates of the jump.
    /// </summary>
    private static Jump JumpOut(ProjectMod mod, bool suit)
    {
        using GlitchPlay play = Play(mod, PixelPosition.FromWhole(344, 150), suit);
        play.Steps(69);
        Pixels before = play.Samus.Position.Y;
        play.Step();
        Pixels standing = play.Samus.Position.Y, sinking = standing - before;
        Expect.Equal(Pixels.Zero, play.Samus.Velocity.Y, "she stands in the sand before she jumps");

        Pixels? firstRise = null;
        Pixels highest = standing, lowest = standing, last = standing;
        for (int update = 0; update < 30; update++)
        {
            play.Step(GameAction.Jump);
            Pixels now = play.Samus.Position.Y;
            if (firstRise is null && now < last)
                firstRise = now - last;
            highest = now < highest ? now : highest;
            lowest = now > lowest ? now : lowest;
            last = now;
        }

        return new Jump(standing, sinking, firstRise ?? Pixels.Zero, highest, lowest);
    }

    /// <summary>
    /// Drops her from rest in one of East Sand Hall's fast sand falls and expects each of 24 updates, after the first,
    /// to move her down by her speed before it and <paramref name="pull"/>.
    /// </summary>
    private static void ExpectSandFallPull(ProjectMod mod, bool suit, Pixels pull, string what)
    {
        using GlitchPlay play = Play(mod, PixelPosition.FromWhole(152, 60), suit);
        play.Step();
        for (int update = 1; update < 24; update++)
        {
            Pixels at = play.Samus.Position.Y, speed = play.Samus.Velocity.Y;
            play.Step();
            Expect.Equal(speed + pull, play.Samus.Position.Y - at,
                $"{what}, {(suit ? "with" : "without")} the suit: her move on update {update} at {at}, speed {speed}");
        }
    }

    /// <summary>A jump out of the quicksand surface, as <see cref="JumpOut"/> measures it.</summary>
    private sealed record Jump(Pixels Standing, Pixels Sinking, Pixels FirstRise, Pixels Highest, Pixels Lowest);
}
