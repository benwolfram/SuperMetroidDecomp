using Engine.Actors;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.Ui;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The Super Metroid Redux mod's Equipment Page (#4806): the page shows the share of the world's items she has found,
/// in a box headed ITEMS above the supply box, as Redux's Equipment Percentage Display writes it into the page's tilemap
/// ($82:FA6A, from $82:8F6B): three figures, a stop and a tenth, then a percent sign, from the fifth cell of the page's
/// eighth row ($7E:39C8); and the time played, in a box headed TIME above the suit box, as Redux's Equipment Screen
/// Timer writes it ($82:FB32, from $82:8F68), with the right side of the page a row lower; nothing of it but the pause
/// screen's data.
/// </summary>
public sealed class ReduxEquipmentPageChecks
{
    /// <summary>
    /// With 45 of the world's 100 places' items found, the option on shows <c>045.0%</c> from the page's cell (4, 7),
    /// shown a pixel higher as the page is, in its box from cell (2, 6); off, the page shows neither. The figures are
    /// those of the places found over the places there are, Redux's count of items picked up over its 100.
    /// </summary>
    [Check]
    public void TheEquipmentPageShowsTheShareOfItemsFoundWithTheOptionOn()
    {
        using (GlitchPlay on = Paused([new ProjectMod("redux", "equipment_page")], found: 45))
        {
            Expect.Equal(100, on.Session.Layout.Items.Count, "the places items lie");
            PixelText figures = Figures(on, "ItemsFound") ?? throw new CheckFailedException("The page shows no share of the items found.");
            Expect.Equal("045.0%", figures.Text, "the share of the items found");
            Expect.Equal(new Vector2(4 * 8, 7 * 8 - 1), figures.Position, "where the figures are written");
            Expect.True(Shows(on, "pause/pause_equipment_items_box.png", new Vector2(2 * 8, 6 * 8 - 1)), "the items' box is shown above the supply box");
        }

        using GlitchPlay off = Paused([new ProjectMod("redux")], found: 45);
        Expect.True(Figures(off, "ItemsFound") is null, "without the option the page shows no share of the items found");
        Expect.False(Shows(off, "pause/pause_equipment_items_box.png", new Vector2(2 * 8, 6 * 8 - 1)), "without the option no items' box is shown");
    }

    /// <summary>
    /// After an hour, two minutes and three seconds played, the option on shows <c>01:02:03</c> from the page's cell
    /// (22, 7), as Redux's Equipment Screen Timer writes the game time's hours, minutes and seconds ($09E0, $09DE,
    /// $09DC) from $7E:39EC, in its box from cell (20, 6) above the suit box; and the right side of the page, the Varia
    /// Suit's control and the selector on it with it, a row lower, as Redux's tilemap and cursor places have them
    /// ($B6:E9A8 on, $82:C076, $82:C1B2). Off, the page shows no time and the right side lies where the cartridge's does.
    /// </summary>
    [Check]
    public void TheEquipmentPageShowsTheTimePlayedWithTheOptionOn()
    {
        const long played = ((1 * 60 + 2) * 60 + 3) * 60;
        using (GlitchPlay on = Paused([new ProjectMod("redux", "equipment_page")], found: 0, played, [Game.Data.Equipment.VariaSuit]))
        {
            PixelText time = Figures(on, "PlayTime") ?? throw new CheckFailedException("The page shows no time played.");
            Expect.Equal("01:02:03", time.Text, "the time played");
            Expect.Equal(new Vector2(22 * 8, 7 * 8 - 1), time.Position, "where the time is written");
            Expect.True(Shows(on, "pause/pause_equipment_time_box.png", new Vector2(20 * 8, 6 * 8 - 1)), "the time's box is shown above the suit box");
            Expect.True(ShowsAt(on, new Vector2(168, 79)) && !ShowsAt(on, new Vector2(168, 71)), "the Varia Suit's control lies a row lower");
            Expect.Equal(Selector(on) + new Vector2(0, -8), SelectorWithout(), "the selector on the Varia Suit lies a row lower");
        }

        using GlitchPlay off = Paused([new ProjectMod("redux")], found: 0, played, [Game.Data.Equipment.VariaSuit]);
        Expect.True(Figures(off, "PlayTime") is null, "without the option the page shows no time played");
        Expect.True(ShowsAt(off, new Vector2(168, 71)) && !ShowsAt(off, new Vector2(168, 79)), "without the option the Varia Suit's control lies where the cartridge's does");
    }

    /// <summary>
    /// With the Charge Beam and the Screw Attack alone had, both on, the selector rests on the Charge Beam: right, then
    /// confirm (each name below is what is still on). With the option on right's search down the suits goes on past
    /// the Spring Ball she has not got to the Screw Attack, as Redux's does ($82:B4C4 CPX #$000C), and confirm
    /// switches it off; off, the cartridge's search gives up before it (CPX #$000A), the selector stays on the Charge
    /// Beam, with no boots to go to, and confirm switches that off.
    /// </summary>
    [Check]
    public void ASearchDownTheSuitsFindsTheScrewAttackPastASpringBallSheHasNot()
    {
        Expect.Equal("charge_beam off", Switched(new ProjectMod("redux", "equipment_page")), "with the option on");
        Expect.Equal("off screw_attack", Switched(new ProjectMod("redux")), "with the option off");

        static string Switched(ProjectMod mod)
        {
            string[] had = [Game.Data.Equipment.ChargeBeam, Game.Data.Equipment.ScrewAttack];
            using GlitchPlay play = Paused([mod], found: 0, had: had);
            play.Step(GameAction.MenuRight);
            play.Step(GameAction.Jump, GameAction.Confirm);
            play.Steps(10);
            return string.Join(" ", had.Select(name => play.Samus.Inventory.IsOn(name) ? name : "off"));
        }
    }

    /// <summary>The time is written in two figures each of hours, minutes and seconds, the hours held at 99.</summary>
    [Check]
    public void TheTimePlayedIsWrittenInHoursMinutesAndSeconds()
    {
        Expect.Equal("00:00:00", PauseScreen.PlayTimeFigures(0));
        Expect.Equal("00:00:59", PauseScreen.PlayTimeFigures(60 * 60 - 1));
        Expect.Equal("01:02:03", PauseScreen.PlayTimeFigures(((1 * 60 + 2) * 60 + 3) * 60));
        Expect.Equal("99:59:59", PauseScreen.PlayTimeFigures(1000L * 60 * 60 * 60));
    }

    /// <summary>The share is written with its hundreds though there are none, and its tenths as the places found give them.</summary>
    [Check]
    public void TheShareOfItemsFoundIsWrittenInThreeFiguresAndATenth()
    {
        Expect.Equal("000.0%", PauseScreen.ItemsFoundFigures(0, 100));
        Expect.Equal("007.0%", PauseScreen.ItemsFoundFigures(7, 100));
        Expect.Equal("100.0%", PauseScreen.ItemsFoundFigures(100, 100));
        Expect.Equal("033.3%", PauseScreen.ItemsFoundFigures(1, 3));
    }

    /// <summary>
    /// Pauses in a room of floor alone with <paramref name="mods"/> laid and TAS SYNC off, the option being one that
    /// may change play, with the items of the first <paramref name="found"/> places found and <paramref name="playUpdates"/>
    /// updates played, and turns to the equipment page; <paramref name="setup"/> gives her what else the check needs
    /// before she pauses.
    /// </summary>
    internal static GlitchPlay Paused(
        ProjectMod[] mods, int found, long playUpdates = 0, string[]? had = null, Action<Samus>? setup = null)
    {
        GlitchRoom room = GlitchRoom.Open("redux_equipment_page", 16, 16, (_, row) => row == 12);
        var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right, projectMods: mods, tasSync: false);
        foreach (string place in play.Session.Layout.Items.Keys.Order(StringComparer.Ordinal).Take(found))
            play.Session.Progress.Record(place);
        play.Session.Progress.RestorePlayUpdates(playUpdates);
        foreach (string equipment in had ?? [])
            play.Samus.Inventory.Grant(equipment);
        setup?.Invoke(play.Samus);
        play.Step(GameAction.Pause);
        // Up angled turns to the equipment page, which takes its presses once it has slid in.
        for (int update = 0, inUse = 0; inUse < 200; update++)
        {
            if (update == 2000)
                throw new CheckFailedException($"The pause screen did not come into use: {play.Session.Mode?.GetType().Name}, {(play.Session.Mode as PauseScreen)?.Doing}.");
            bool used = play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse };
            inUse += used ? 1 : 0;
            play.Step(used && inUse <= 40 ? [Game.Data.Actions.AngleUp] : []);
        }

        return play;
    }

    /// <summary>Where the selector lies on the Varia Suit, alone had, with the option off.</summary>
    private static Vector2 SelectorWithout()
    {
        using GlitchPlay off = Paused([new ProjectMod("redux")], found: 0, had: [Game.Data.Equipment.VariaSuit]);
        return Selector(off);
    }

    /// <summary>Where the equipment page's selector is drawn.</summary>
    private static Vector2 Selector(GlitchPlay play) =>
        (((PauseScreen)play.Session.Mode).FindChild("Selector", recursive: true, owned: false) as Sprite2D
            ?? throw new CheckFailedException("The equipment page shows no selector.")).Position;

    /// <summary>Whether the equipment page shows a whole picture, not a piece of one, with its corner at <paramref name="at"/>.</summary>
    private static bool ShowsAt(GlitchPlay play, Vector2 at) =>
        ((PauseScreen)play.Session.Mode).FindChild("Equipment", recursive: true, owned: false)!
            .FindChildren("*", nameof(Sprite2D), recursive: true, owned: false).OfType<Sprite2D>()
            .Any(sprite => sprite.Position == at && !sprite.RegionEnabled && sprite.Name != "Selector");

    /// <summary>The figures named <paramref name="name"/> the equipment page writes; null where it writes none.</summary>
    internal static PixelText? Figures(GlitchPlay play, string name) =>
        ((PauseScreen)play.Session.Mode).FindChild(name, recursive: true, owned: false) as PixelText;

    /// <summary>Whether the equipment page shows the picture <paramref name="picture"/> with its corner at <paramref name="at"/>.</summary>
    internal static bool Shows(GlitchPlay play, string picture, Vector2 at)
    {
        Node equipment = ((PauseScreen)play.Session.Mode).FindChild("Equipment", recursive: true, owned: false)
            ?? throw new CheckFailedException("The pause screen shows no equipment page.");
        Texture2D shown = play.Session.Content.LoadTexture(picture);
        return equipment.FindChildren("*", nameof(Sprite2D), recursive: true, owned: false).OfType<Sprite2D>()
            .Any(sprite => sprite.Position == at && ReferenceEquals(sprite.Texture, shown));
    }
}
