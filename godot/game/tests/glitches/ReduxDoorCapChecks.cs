using System.Text.Json;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Engine.World.Objects;
using Game.Data;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The Super Metroid Redux mod's Door Speed on the door caps (#4806): Redux's InstructionLists.asm, over the
/// cartridge's door instruction lists at $84:BE59 to $84:C531, has every cap open three times as fast or more, and
/// stand cleared eight updates before it closes behind her, most then closing twice as fast; nothing of it but the
/// caps' data.
/// </summary>
public sealed class ReduxDoorCapChecks
{
    private const string LandingSite = "res://game/rooms/crateria/landing_site.tscn";

    private const string Climb = "res://game/rooms/crateria/climb.tscn";

    private const string Parlor = "res://game/rooms/crateria/parlor.tscn";

    private const string BrinstarPreMap = "res://game/rooms/brinstar/brinstar_pre_map.tscn";

    private static readonly ProjectMod Off = new("redux");

    private static readonly ProjectMod On = new("redux", "door_speed");

    private static readonly string[] Colours = ["blue", "eye", "grey", "yellow", "green", "red"];

    private static readonly string[] Sides = ["left", "right", "up", "down"];

    /// <summary>
    /// Each cap's looks, as the mods laid give them, are Redux's with Door Speed on and the cartridge's without, for
    /// every colour each way it faces: what changes is how many updates each step shows, and the sound a red cap facing
    /// left or right closes behind her with; every picture and every other cue is the cartridge's. One-Shot Doors laid
    /// with it keeps its red caps' one hit, and Door Speed keeps its pace: neither drops the other's values.
    /// </summary>
    [Check]
    public void EveryCapLooksAtReduxsPaceWithDoorSpeedAndTheCartridgesWithout()
    {
        Dictionary<string, JsonElement> off = CapsWith(Off), on = CapsWith(On);
        Dictionary<string, JsonElement> both = CapsWith(new ProjectMod("redux", "door_speed", "one_shot_doors"));
        Dictionary<string, JsonElement> oneShot = CapsWith(new ProjectMod("redux", "one_shot_doors"));
        int caps = 0;
        foreach ((string file, JsonElement cartridge) in off)
        {
            string[] named = System.IO.Path.GetFileNameWithoutExtension(file).Split('_');
            (string colour, string side) = (named[2], named[3]);
            JsonElement redux = on[file];
            caps++;
            Expect.Equal(Paces(colour, side, door: false), PaceOf(cartridge), $"{file}'s pace without Door Speed");
            Expect.Equal(Paces(colour, side, door: true), PaceOf(redux), $"{file}'s pace with Door Speed");
            // Only the red cap's own closing behind her sounds as the hatch: the blue look it comes back as keeps the
            // door's.
            string hatch = colour == "red" && side is "left" or "right"
                ? "sound:room_gunship_pad_closing" : "close_sound";
            string own = $"red_{side}_half_open.png[";
            Expect.Equal(LooksOf(cartridge).Replace(own + "close_sound", own + hatch, StringComparison.Ordinal),
                LooksOf(redux), $"{file}'s pictures and cues with Door Speed");
            Expect.Equal(PaceOf(redux), PaceOf(both[file]), $"{file}'s pace with One-Shot Doors too");
            Expect.Equal(PaceOf(cartridge), PaceOf(oneShot[file]), $"{file}'s pace with One-Shot Doors alone");
            int health = colour == "red" ? 5 : 1;
            Expect.Equal(health, HitsOf(cartridge), $"{file}'s hits to open without either");
            Expect.Equal(health, HitsOf(redux), $"{file}'s hits to open with Door Speed alone");
            Expect.Equal(1, HitsOf(both[file]), $"{file}'s hits to open with both");
        }

        Expect.Equal(22, caps, "the caps looked at");
    }

    /// <summary>
    /// Each cap shot open in play, from the update it starts to open until it lets her through: with Door Speed each
    /// of its ajar, half-open and nearly open pictures shows for one update, where the cartridge's shows each for six,
    /// or for four on a grey cap and a yellow one facing left (<c>$84:BEB0</c>, <c>$84:C04E</c>; <c>$84:C0B1</c> and
    /// the like). A blue cap is shot with the beam, a red one with missiles, five without One-Shot Doors and one with
    /// it, a green one with a Super Missile, a yellow one by a Power Bomb's blast, and a grey one, held shut by
    /// nothing, with the beam.
    /// </summary>
    [Check]
    public void ShotCapsOpenAtReduxsPace()
    {
        (string Cap, string Weapon, int Cartridge)[] caps =
        [
            ("blue", "beam", 6), ("red", "missiles", 6), ("green", "super_missiles", 6), ("yellow", "power_bomb", 4),
            ("grey", "beam", 4),
        ];
        foreach ((string cap, string weapon, int cartridge) in caps)
        {
            foreach (Facing facing in (Facing[])[Facing.Right, Facing.Left])
            {
                string side = facing == Facing.Right ? "left" : "right";
                int stock = cap == "yellow" && side == "right" ? 6 : cartridge;
                int hits = cap == "red" ? 5 : 1;
                Expect.Equal(OpeningOf(cap, side, hits, stock), Opening(cap, facing, weapon, Off),
                    $"{cap} {side} without Door Speed");
                Expect.Equal(OpeningOf(cap, side, hits, 1), Opening(cap, facing, weapon, On),
                    $"{cap} {side} with Door Speed");
            }
        }

        var both = new ProjectMod("redux", "door_speed", "one_shot_doors");
        Expect.Equal(OpeningOf("red", "left", 1, 1), Opening("red", Facing.Right, "missiles", both),
            "red with One-Shot Doors and Door Speed");
        Expect.Equal(OpeningOf("red", "left", 1, 6),
            Opening("red", Facing.Right, "missiles", new ProjectMod("redux", "one_shot_doors")),
            "red with One-Shot Doors alone");
    }

    /// <summary>
    /// Caps dealt to the Landing Site's doors to the Crateria Tube and the Parlor, the Climb's to the Parlor and the
    /// Parlor's to the Climb close behind her as she comes in by them, at Redux's pace with Door Speed: shut on the
    /// update after their cleared doorway, eight updates long ($84:BE59 and the like; $84:C49E for a blue cap) where
    /// the cartridge's is two, whole the next picture on, and heard there. A grey, green or yellow cap then shows each
    /// picture for one update in place of two, and the yellow one facing right stands cleared for one update
    /// ($84:C060), so it shuts sooner than the cartridge's. A blue cap, a red one, and a red one opened before, which
    /// comes back blue, close at the cartridge's pace after their eight; a red cap facing up keeps the cartridge's
    /// closing whole; and the red cap facing left or right closes to the gunship hatch's sound ($15 at $84:C30B and
    /// $84:C36D), where its blue look keeps the door's.
    /// </summary>
    [Check]
    public void CapsCloseBehindHerAtReduxsPace()
    {
        (string Exit, string Side, string Colour, string Remembered)[] cases =
        [
            ("ToCrateriaTube", "left", "blue", ""), ("ToCrateriaTube", "left", "grey", ""),
            ("ToCrateriaTube", "left", "green", ""), ("ToCrateriaTube", "left", "yellow", ""),
            ("ToCrateriaTube", "left", "red", ""), ("ToCrateriaTube", "left", "red", "opened"),
            ("ToParlor", "right", "yellow", ""), ("ToParlor", "right", "red", ""), ("ToParlor", "right", "green", ""),
        ];
        foreach (bool door in new[] { false, true })
        {
            ProjectMod mod = door ? On : Off;
            string with = door ? "with" : "without";
            using (var play = new GlitchPlay(LandingSite, PixelPosition.FromWhole(1152, 1160), Facing.Right, null,
                [mod], false))
            {
                foreach ((string exit, string side, string colour, string remembered) in cases)
                {
                    string before = remembered.Length > 0 ? ", opened before," : "";
                    Expect.Equal(ClosingOf(colour, side, remembered.Length > 0, door),
                        ClosingBehind(play, new ExitRef(LandingSite, exit), $"objects/door_cap_{colour}_{side}.json",
                            remembered, side == "left" ? Facing.Left : Facing.Right),
                        $"a {colour} cap facing {side}{before} {with} Door Speed");
                }
            }

            using var climb = new GlitchPlay(Climb, PixelPosition.FromWhole(352, 200), Facing.Right, null, [mod],
                false);
            foreach (string colour in new[] { "red", "grey", "blue" })
            {
                Expect.Equal(ClosingOf(colour, "down", opened: false, door),
                    ClosingBehind(climb, new ExitRef(Climb, "ToParlor"), $"objects/door_cap_{colour}_down.json", "",
                        Facing.Right),
                    $"a {colour} cap facing down {with} Door Speed");
            }

            // The Parlor's door to the Climb is in its floor: she comes in from below, and its cap faces up. Redux
            // leaves the red one's closing as the cartridge's ($84:C3C5), shut under her before she falls back.
            using var parlor = new GlitchPlay(Parlor, PixelPosition.FromWhole(352, 1100), Facing.Right, null, [mod],
                false);
            Expect.Equal(ClosingOf("red", "up", opened: false, door),
                ClosingBehind(parlor, new ExitRef(Parlor, "ToClimb"), "objects/door_cap_red_up.json", "", Facing.Right),
                $"a red cap facing up {with} Door Speed");
        }
    }

    /// <summary>
    /// The grey cap of Brinstar's room before its map, held shut until the room's enemies are killed: shutting as she
    /// comes in by the far door, it stands cleared for eight updates and shows each picture after for one with Door
    /// Speed, where the cartridge's stands cleared for two and shows each for two; with the enemies killed a shot opens
    /// it in three updates, where the cartridge's takes twelve.
    /// </summary>
    [Check]
    public void AGreyCapSealsAndOpensOnceUnsealedAtReduxsPace()
    {
        foreach (bool door in new[] { false, true })
        {
            string with = door ? "with" : "without";
            using var play = new GlitchPlay(BrinstarPreMap, PixelPosition.FromWhole(640, 155), Facing.Right, null,
                [door ? On : Off], false);
            play.RestartThrough("ToGreenBrinstarMap", Facing.Right);
            Barrier cap = GreyCap(play);
            Expect.True(cap.IsSealed, "the grey cap is held shut as she comes in");
            var shown = new List<string> { PictureOf(cap) };
            for (int update = 0; update < 12; update++)
            {
                play.Step();
                shown.Add(PictureOf(cap));
            }

            // The room's own update shows it cleared too, before the first counted.
            Expect.Equal(door
                    ? "clear_left x9, grey_left_nearly_open x1, grey_left_half_open x1, grey_left_ajar x1, "
                        + "grey_left_closed x1"
                    : "clear_left x3, grey_left_nearly_open x2, grey_left_half_open x2, grey_left_ajar x2, "
                        + "grey_left_closed x4",
                Runs(shown), $"the grey cap shutting {with} Door Speed");

            play.Restart(PixelPosition.FromWhole(640, 155), Facing.Right);
            cap = GreyCap(play);
            foreach (Enemy enemy in play.Room.GetChildren().OfType<Enemy>().ToList())
                enemy.Die();
            for (int update = 0; update < 30 && cap.IsSealed; update++)
                play.Step();
            Expect.False(cap.IsSealed, "with its enemies killed the grey cap is no longer held shut");
            Expect.Equal(door ? "grey_left_ajar x1, grey_left_half_open x1, grey_left_nearly_open x1"
                : "grey_left_ajar x4, grey_left_half_open x4, grey_left_nearly_open x4",
                ShotOpen(play, cap, () => play.Step(GameAction.Attack), 40), $"the grey cap opening {with} Door Speed");
        }
    }

    /// <summary>The grey cap of Brinstar's room before its map, by the door to the Green Brinstar Main Shaft.</summary>
    private static Barrier GreyCap(GlitchPlay play) =>
        play.Room.GetChildren().OfType<Barrier>().Single(each => each.ClosesBehindEntry == "ToGreenBrinstarMainShaft");

    /// <summary>
    /// How Redux's door instruction lists, or the cartridge's, pace each of a cap's looks: the updates of each of its
    /// steps, by the look's name, as <see cref="PaceOf"/> writes them.
    /// </summary>
    private static string Paces(string colour, string side, bool door)
    {
        var looks = new SortedDictionary<string, string>(StringComparer.Ordinal);
        // A blue cap's looks, and a coloured or grey cap's once opened and back as blue ("plain_"): it opens by
        // $84:C489, six updates a picture where Redux has one ($84:C48C), and closes by $84:C49E, cleared two updates
        // where Redux has eight, each picture after for two.
        string blue = colour is "blue" or "eye" ? "" : "plain_";
        looks[blue + "closed"] = "1";
        looks[blue + "open"] = "1";
        looks[blue + "opening"] = door ? "1,1,1" : "6,6,6";
        looks[blue + "closing"] = looks[blue + "closing_behind"] = door ? "8,2,2,2" : "2,2,2,2";
        if (colour == "eye")
            looks["sealed"] = "1";
        if (colour is "blue" or "eye")
            return string.Join("; ", looks.Select(look => $"{look.Key} {look.Value}"));

        looks["open"] = "1";
        int opening = colour == "grey" || (colour, side) == ("yellow", "left") ? 4 : 6;
        looks["opening"] = door ? "1,1,1" : $"{opening},{opening},{opening}";
        string closing = (colour, side) switch
        {
            ("red", "up") => "2,2,2,2,1",
            ("red", _) => door ? "8,2,2,2,1" : "2,2,2,2,1",
            ("yellow", "right") => door ? "1,1,1,1,1" : "2,2,2,2,1",
            _ => door ? "8,1,1,1,1" : "2,2,2,2,1",
        };
        looks["closing"] = looks["closing_behind"] = closing;
        if (colour == "grey")
        {
            // The grey cap: flashing while it is not held shut, locked while it is, and held open over Bomb Torizo.
            looks["sealing"] = closing;
            looks["sealed"] = "1";
            looks["closed"] = "3,4";
            if (side == "right")
                (looks["held_open"], looks["let_go"]) = ("2", "40,2,2,2,1");
        }
        else
        {
            looks["closed"] = "1";
            looks["hurt"] = "3,4,3,4,3,4";
        }

        return string.Join("; ", looks.Select(look => $"{look.Key} {look.Value}"));
    }

    /// <summary>The updates of each step of each of a cap's looks, by the look's name in order.</summary>
    private static string PaceOf(JsonElement cap) =>
        EachLook(cap, step => step.GetProperty("updates").GetRawText());

    /// <summary>The pictures and cues of each step of each of a cap's looks, by the look's name in order.</summary>
    private static string LooksOf(JsonElement cap) => EachLook(cap, step => step.GetProperty("picture").GetString()
        + (step.TryGetProperty("cues", out JsonElement cues)
            ? "[" + string.Join(" ", cues.EnumerateArray().Select(cue => cue.GetString())) + "]"
            : ""));

    /// <summary>
    /// What <paramref name="told"/> tells of each step of each of a cap's looks, by the look's name in order.
    /// </summary>
    private static string EachLook(JsonElement cap, Func<JsonElement, string> told) => string.Join("; ",
        cap.GetProperty("timelines").EnumerateObject()
            .OrderBy(look => look.Name, StringComparer.Ordinal)
            .Select(look =>
                $"{look.Name} {string.Join(",", look.Value.GetProperty("steps").EnumerateArray().Select(told))}"));

    /// <summary>The hits a cap's data says open it.</summary>
    private static int HitsOf(JsonElement cap) => cap.GetProperty("health").GetInt32();

    /// <summary>
    /// Every door cap's data file, by its path, as <paramref name="mod"/> laid gives it: one play at a time, as the
    /// mods a play installs are the game's while it lasts. TAS SYNC is off, which would hold play to the game's own.
    /// </summary>
    private static Dictionary<string, JsonElement> CapsWith(ProjectMod mod)
    {
        using var play = new GlitchPlay(LandingSite, PixelPosition.FromWhole(1152, 1160), Facing.Right, null, [mod],
            false);
        var caps = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        foreach (string colour in Colours)
        {
            foreach (string side in Sides.Where(side => colour != "eye" || side is "left" or "right"))
            {
                string file = $"objects/door_cap_{colour}_{side}.json", text = "";
                play.Session.Content.ReadData(file, read => text = read);
                caps[file] = JsonDocument.Parse(text).RootElement.Clone();
            }
        }

        return caps;
    }

    /// <summary>
    /// What <see cref="Opening"/> finds of a cap opened by <paramref name="hits"/>, each picture shown for
    /// <paramref name="each"/> updates.
    /// </summary>
    private static string OpeningOf(string colour, string side, int hits, int each)
    {
        string own = colour == "blue" ? side : $"{colour}_{side}";
        return $"{hits} hits: {own}_ajar x{each}, {own}_half_open x{each}, {own}_nearly_open x{each}";
    }

    /// <summary>
    /// A <paramref name="colour"/> cap shot by Samus facing <paramref name="facing"/>, with <paramref name="weapon"/>,
    /// with <paramref name="mod"/> laid: how many hits it took, and what it showed on each update from the one it
    /// began to open on until it let her through.
    /// </summary>
    private static string Opening(string colour, Facing facing, string weapon, ProjectMod mod)
    {
        bool right = facing == Facing.Right;
        GlitchRoom room = GlitchRoom.Open("redux_door_caps", 32, 16, (_, row) => row >= 12) with
        {
            Furnishing = () =>
            {
                var cap = ResourceLoader.Load<PackedScene>("res://game/objects/door_cap/door_cap.tscn")
                    .Instantiate<Barrier>();
                cap.Name = "Cap";
                cap.Set("DataFile", $"objects/door_cap_{colour}_{(right ? "left" : "right")}.json");
                cap.Position = PixelPosition.FromWhole(240, 128);
                return [cap];
            },
        };
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(right ? 100 : 380, 171), facing,
            projectMods: [mod], tasSync: false);
        Samus samus = play.Samus;
        foreach (string amount in new[] { Amounts.Missiles, Amounts.SuperMissiles, Amounts.PowerBombs })
        {
            samus.Inventory.SetCapacity(amount, 10);
            samus.Inventory.Fill(amount);
        }

        if (weapon is "missiles" or "super_missiles")
        {
            for (int press = 0; press < 5 && samus.Selected != weapon; press++)
            {
                play.Step(Actions.ItemSelect);
                play.Step();
            }

            Expect.Equal(weapon, samus.Selected, "the weapon is selected");
        }

        var door = play.Room.GetNode<Barrier>("Cap");
        Action fire = weapon == "power_bomb"
            ? () => Captures.LayPowerBomb(samus, PixelPosition.FromWhole(right ? 200 : 280, 184))
            : () => play.Step(GameAction.Attack);
        int hits = 0;
        string shown = "";
        for (int shot = 1; shot <= 6 && shown.Length == 0; shot++)
        {
            hits = shot;
            shown = ShotOpen(play, door, fire, weapon == "power_bomb" ? 300 : 40, wholly: false);
        }

        if (shown.Length == 0)
            throw new CheckFailedException($"Six shots did not open the {colour} cap.");
        return $"{hits} hits: {shown}";
    }

    /// <summary>
    /// Fires once with <paramref name="fire"/> at <paramref name="cap"/> and waits up to <paramref name="wait"/>
    /// updates for it to begin opening: then what it showed on each update from that one until it let her through,
    /// blocking at its end until then and nowhere after; empty if it did not open, which fails where
    /// <paramref name="wholly"/> asks for it to.
    /// </summary>
    private static string ShotOpen(GlitchPlay play, Barrier cap, Action fire, int wait, bool wholly = true)
    {
        fire();
        for (int update = 0; update < wait && !cap.IsOpen; update++)
            play.Step();
        if (!cap.IsOpen)
            return wholly ? throw new CheckFailedException("The shot did not open the cap.") : "";
        var shown = new List<string>();
        for (int update = 0; !cap.HasOpened; update++)
        {
            if (update > 60)
                throw new CheckFailedException("The cap did not let her through in 60 updates of opening.");
            shown.Add(PictureOf(cap));
            Expect.True(Blocks(cap, End(cap)), "the cap blocks while it opens");
            play.Step();
        }

        Expect.False(Blocks(cap, End(cap)) || Blocks(cap, Middle(cap)), "the cap lets her through once opened");
        return Runs(shown);
    }

    /// <summary>
    /// What <see cref="ClosingBehind"/> finds of a <paramref name="colour"/> cap facing <paramref name="side"/>, opened
    /// before or not, with Door Speed or without.
    /// </summary>
    private static string ClosingOf(string colour, string side, bool opened, bool door)
    {
        string own = opened || colour == "blue" ? side : $"{colour}_{side}";
        bool plain = opened || colour == "blue";
        int cleared = (colour, side) switch
        {
            _ when !door || (colour, side) == ("red", "up") => 2,
            ("yellow", "right") when !plain => 1,
            _ => 8,
        };
        int each = door && !plain && colour != "red" ? 1 : 2;
        string closed = plain ? $"{side}_closed" : $"{own}_closed";
        // The step after cleared shuts it, the next is the whole cap, sounding; then ajar, and closed for good.
        // A yellow cap facing right stands whole as soon as it shuts: its data, the cartridge's, has no cue for its
        // ends. The room's own update shows it cleared too, before the first counted.
        int shut = cleared + 1, whole = (colour, side) == ("yellow", "right") && !plain ? shut : shut + each;
        string sound = !plain && colour == "red" && door && side is "left" or "right"
            ? "room_gunship_pad_closing" : "room_door_closed";
        string pictures = $"clear_{side} x{cleared + 1}, {own}_nearly_open x{each}, {own}_half_open x{each}, "
            + $"{own}_ajar x{each}, {closed} x1";
        bool ends = side is "left" or "right";
        // Shut on the update after the room's own, the yellow cap facing right asks for its sound while the room still
        // fades in, when the cartridge turns sounds away: it closes unheard.
        string heard = shut + each > 3 ? $"{sound} on {shut + each}" : "";
        return $"{pictures}; shut on {shut}{(ends ? $", whole on {whole}" : "")}; {heard}";
    }

    /// <summary>
    /// The cap of the kind <paramref name="file"/> gives, dealt to <paramref name="exit"/> and remembered as
    /// <paramref name="remembered"/> and recorded open where that names a fact, closing behind Samus as she comes in
    /// by it facing <paramref name="facing"/>: what it shows from the room's setting up until it first stands closed,
    /// counted by the run; the update it is shut on, and, for one standing as a column, the one its middle blocks
    /// again on; and the door sounds heard in 24 updates, each with the update it was heard on.
    /// </summary>
    private static string ClosingBehind(GlitchPlay play, ExitRef exit, string file, string remembered, Facing facing)
    {
        WorldIndex index = play.Session.WorldIndex;
        string fact = remembered.Length > 0 ? $"door opened: {remembered}" : "";
        play.Session.UseLayout(index.Laid(index.Authored.Leads, index.Authored.Items, index.Authored.Places,
            new Dictionary<string, Vector2I>(), null,
            new Dictionary<ExitRef, ExitHead> { [exit] = new(file, fact, "") }));
        if (fact.Length > 0)
            play.Session.Progress.Record(fact);
        play.Session.Sounds.TakeAccepted();
        play.RestartThrough(exit.Exit, facing);
        Barrier cap = play.Room.GetChildren().OfType<Barrier>().Single(each => each.ClosesBehindEntry == exit.Exit);
        Expect.Equal(file, cap.DataFile, "the cap dealt");
        bool column = IsColumn(cap);
        var shown = new List<string>();
        var heard = new List<string>();
        int shut = 0, whole = 0;
        for (int update = 1; update <= 24; update++)
        {
            shown.Add(PictureOf(cap));
            play.Step();
            if (shut == 0 && !cap.IsOpen && Blocks(cap, End(cap)))
                shut = update;
            if (whole == 0 && Blocks(cap, Middle(cap)))
                whole = update;
            heard.AddRange(play.Session.Sounds.TakeAccepted().Select(sound => sound.Sound)
                .Where(sound => sound.StartsWith("room_door", StringComparison.Ordinal)
                    || sound.StartsWith("room_gunship", StringComparison.Ordinal))
                .Select(sound => $"{sound} on {update}"));
        }

        if (fact.Length > 0)
            play.Session.Progress.Forget(fact);
        // Shown up to the first update it stands closed: a grey cap then flashes, as the cartridge's does.
        int closed = shown.FindIndex(picture => picture.EndsWith("_closed", StringComparison.Ordinal));
        string blocks = column ? $", whole on {whole}" : "";
        return $"{Runs(shown[..(closed + 1)])}; shut on {shut}{blocks}; {string.Join(", ", heard)}";
    }

    /// <summary>Whether <paramref name="cap"/> stands as a column, facing left or right, not as a row.</summary>
    private static bool IsColumn(Barrier cap) =>
        cap.DataFile.Contains("_left", StringComparison.Ordinal)
        || cap.DataFile.Contains("_right", StringComparison.Ordinal);

    /// <summary>
    /// A square in the middle of <paramref name="cap"/>, which its nearly open look lets through and its whole look
    /// blocks.
    /// </summary>
    private static PixelRect Middle(Barrier cap) => IsColumn(cap)
        ? new PixelRect(cap.Position.X.Whole + 4, cap.Position.Y.Whole + 28, 8, 8)
        : new PixelRect(cap.Position.X.Whole + 28, cap.Position.Y.Whole + 4, 8, 8);

    /// <summary>A square at the first end of <paramref name="cap"/>, which every look but cleared blocks.</summary>
    private static PixelRect End(Barrier cap) => new(cap.Position.X.Whole + 4, cap.Position.Y.Whole + 4, 8, 8);

    /// <summary>
    /// Whether <paramref name="cap"/>'s solid part blocks just now and lies over any of <paramref name="area"/>.
    /// </summary>
    private static bool Blocks(Barrier cap, PixelRect area) =>
        EntityNode.ColliderOf(cap, ColliderRole.Solid) is { Enabled: true } solid && solid.RoomRect.Overlaps(area);

    /// <summary>The name of the picture <paramref name="cap"/> shows.</summary>
    private static string PictureOf(Barrier cap) =>
        System.IO.Path.GetFileNameWithoutExtension(EntityNode.ChildrenOf<ActorVisual>(cap).First().Picture);

    /// <summary>The pictures shown on each update, counted by the run: "clear_left x8, left_ajar x2".</summary>
    private static string Runs(IReadOnlyList<string> shown)
    {
        var runs = new List<(string Picture, int Updates)>();
        foreach (string picture in shown)
        {
            if (runs.Count > 0 && runs[^1].Picture == picture)
                runs[^1] = (picture, runs[^1].Updates + 1);
            else
                runs.Add((picture, 1));
        }

        return string.Join(", ", runs.Select(run => $"{run.Picture} x{run.Updates}"));
    }
}
