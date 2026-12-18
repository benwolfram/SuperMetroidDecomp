using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Menus;
using Game.Tests.Glitches;
using Rebirth.Scripting;

namespace Game.Tests;

/// <summary>
/// The project's example mod (<c>Mods/example</c>) played as it is published, each thing a mod can do with it: things that
/// are data alone (#4975, #4977), rooms (#4976), answers to decisions and moments (#4978) and code of every kind (#4979).
/// </summary>
public sealed partial class ExampleModChecks
{
    /// <summary>A room, an enemy and an item of a mod's that are data alone are in the world: the doors lead there and back, the enemy is the one it is made from but for what it says, and the item grants what its equipment says.</summary>
    [Check]
    public void ARoomAnEnemyAndAnItemAreDataAlone()
    {
        using var play = new ModPlaying(static () => GameLoad.OfNewGameIn("rooms/crateria/landing_site.room", "AtGunship", [], static _ => { }), "new_things");
        GameSession session = play.Session;
        Expect.Equal(new ExitRef("rooms/crateria/example_hall.room", "ToLandingSiteFromHall"), session.WorldIndex.Exit(new ExitRef("rooms/crateria/landing_site.room", "ToCrateriaTube")).LeadsTo);
        Expect.Equal(new ExitRef("rooms/crateria/crateria_tube.room", "ToLandingSite"), session.WorldIndex.Exit(new ExitRef("rooms/crateria/example_hall.room", "ToCrateriaTubeFromHall")).LeadsTo);
        play.Until(static session => session.RoomInPlay is not null);
        Room hall = play.Enter("rooms/crateria/example_hall.room", "ToLandingSiteFromHall");
        Enemy enemy = hall.Enemies.Single();
        Expect.Equal("enemies/example_multiviola.json 200", $"{enemy.DataFile} {enemy.Health.Current}");
        Expect.False(session.Player.Inventory.Can(Data.Abilities.HighJump));
        session.Player.Position = PixelPosition.FromWhole(200, 140);
        play.Until(static session => session.Player.Inventory.Can(Data.Abilities.HighJump));
        Expect.True(session.Player.Inventory.Can(Data.Abilities.ScrewAttack));
        play.Until(static session => session.Mode is MessageBoxMode);
        Expect.True(session.Progress.Has("example_hall_boots"), "its place remembers it was taken");
    }

    /// <summary>
    /// A game a way to play begins at a place the save map marks remembers being saved there, as one saved there in play does;
    /// and one begun in a room of a mod's own, saved nowhere else, is taken up from there, not as the game saved by itself as
    /// Ceres was left.
    /// </summary>
    [Check]
    public void AGameBegunByAWayToPlayIsTakenUpWhereItBegan()
    {
        using (var gunship = new ModPlaying(static () => GameLoad.OfNewGameIn("rooms/crateria/landing_site.room", "AtGunship", [], static _ => { }), "code"))
        {
            gunship.Until(static session => session.RoomInPlay is not null);
            Expect.True(gunship.Session.Saves.Read(gunship.Session.Slot).Facts.Contains(SaveData.SavedAtFact("AtGunship")), "it remembers being saved in the gunship");
        }

        using var arena = new ModPlaying(static () => GameLoad.OfNewGameIn("rooms/crateria/example_arena.room", "InExampleArena", [], static _ => { }), "code");
        arena.Until(static session => session.RoomInPlay is not null);
        SaveData saved = arena.Session.Saves.Read(arena.Session.Slot);
        Expect.Equal("rooms/crateria/example_arena.room InExampleArena", $"{saved.Room} {saved.EntryPoint}");
        Expect.False(GameLoad.SavedLeavingCeres(arena.Session), "it is no game saved as Ceres was left");
        saved.EntryPoint = Data.Gunship.LandingEntryPoint;
        arena.Session.Saves.Write(arena.Session.Slot, saved);
        Expect.True(GameLoad.SavedLeavingCeres(arena.Session), "one saved where she lands from Ceres is");
    }

    /// <summary>Data answers a decision outright and under a condition, and a rule of data follows an enemy's death, with no code.</summary>
    [Check]
    public void DecisionsAndWhatFollowsAMomentAreDataAlone()
    {
        using var play = new ModPlaying(static () => GameLoad.OfNewGameIn("rooms/crateria/landing_site.room", "AtGunship", [], static _ => { }), "rules");
        play.Until(static session => session.RoomInPlay is not null);
        Room room = play.Session.RoomInPlay!;
        Player player = play.Session.Player;
        Expect.True(player.Decides(Data.Decisions.QuickMorph));
        Expect.False(player.Decides(PlayerDecisions.LandingHoldsStill));
        player.Inventory.Grant(Data.Equipment.GravitySuit);
        Expect.True(player.Decides(PlayerDecisions.LandingHoldsStill));
        Enemy enemy = room.Content.MakeEnemy("enemies/orange_zoomer.json");
        enemy.Position = player.Position;
        room.Spawn(enemy);
        enemy.Die();
        Expect.True(play.Session.Progress.Has("example_killed_a_zoomer"));
    }

    /// <summary>
    /// The way to play that is code begins its game with what it was chosen; the boss, its flames, the thing in the room,
    /// the state it puts Samus in, the sequence its end starts, the moment and the decision are all code, and each does as
    /// its code says.
    /// </summary>
    [Check]
    public void AWayToPlayABossAndAllItsRoomAreCode()
    {
        using var play = new ModPlaying(static () => new ScriptedMode("modes/example_practice.json", []), "code");
        GameSession session = play.Session;
        Expect.True(session.Mode is ScriptedMode, $"{session.Mode.GetType().Name} is in control");
        play.Press(GameAction.MenuRight);
        play.Press(GameAction.Confirm);
        play.Until(static session => session.Mode is PlayingMode);
        Room arena = session.RoomInPlay!;
        Expect.Equal("rooms/crateria/example_arena.room 15 morph", $"{arena.Scene} {session.Player.Inventory.Amount(Data.Amounts.Missiles)} {(session.Player.Inventory.Can(Data.Abilities.Morph) ? "morph" : "")}");
        Expect.True(session.Saves.Has(session.Slot), "the game is saved as it begins");

        // The enemy on foot has a check of its own.
        arena.Enemies.Single(enemy => enemy.Name == "ExampleHopper").Die();
        play.Run(1);
        var boss = (ScriptedEnemy)arena.Enemies.Single();
        PixelPosition stood = boss.Position;
        Expect.False(session.Player.Decides(PlayerDecisions.FallKeepsSpeedOffFloor), "the code answers no while the boss lives");
        play.Until(_ => arena.Projectiles.OfType<ScriptedShot>().Any());
        Expect.True(boss.Position != stood, "it flies as its code says");
        ScriptedShot flame = arena.Projectiles.OfType<ScriptedShot>().First();
        Pixels down = flame.Velocity.Y;
        play.Run(4);
        Expect.True(flame.HasEnded || flame.Velocity.Y - down == Pixels.FromNumber(0.25), $"its flames fall faster each update: {down} and then {flame.Velocity.Y}");

        // The lift's touch puts her in the state that is code, which ends of itself.
        RoomObject lift = arena.Objects.OfType<ScriptedObject>().Single();
        session.Player.BeInvincibleFor(1000);
        session.Player.Position = lift.Position;
        play.Until(static session => session.Player.State is ScriptedState);
        PixelPosition from = session.Player.Position;
        play.Until(static session => session.Player.State is not ScriptedState);
        Expect.True(session.Player.Position.Y < from.Y, "it lifted her");

        boss.Die();
        Expect.True(session.Progress.Has("example_boss_defeated"), "the moment's code recorded its end");
        Expect.True(session.Player.Decides(PlayerDecisions.FallKeepsSpeedOffFloor), "the code answers yes once it is gone");
        RoomSequence ending = arena.GetChildren().OfType<ScriptedSequence>().Single();
        Expect.True(ending.IsRunning && arena.ShakeStrength > 0, "its end started the sequence, which shakes the room");
        play.Until(_ => !ending.IsRunning);
        Expect.Equal(60, ending.Elapsed - 1);
    }

    /// <summary>
    /// An enemy on foot that is code: its touch hurts only as it leaps, and heals it; it takes the shape of its leap and
    /// its own again as it lands on ground; and the ball it spits, which its code moves, bounces and flickers (#5071).
    /// </summary>
    [Check]
    public void AnEnemyOnFootStrikesOnlyAsItLeapsAndItsBallBounces()
    {
        using var play = new ModPlaying(static () => GameLoad.OfNewGameIn("rooms/crateria/example_arena.room", "InExampleArena", [], static _ => { }), "code");
        play.Until(static session => session.RoomInPlay is not null);
        GameSession session = play.Session;
        Room arena = session.RoomInPlay!;
        arena.Enemies.Single(enemy => enemy.Name == "ExampleBoss").Die();
        play.Run(1);
        var hopper = (ScriptedEnemy)arena.Enemies.Single(enemy => enemy.Name == "ExampleHopper");
        Engine.Collision.Collider body = hopper.GetChildren().OfType<Engine.Collision.Collider>().Single(part => part.Name == "Body");
        Player player = session.Player;
        int Energy() => player.Inventory.Amount(Data.Amounts.Energy);

        // At rest on the ground it touches her and does nothing.
        play.Until(_ => hopper.Playing == "idle" && hopper.Updates > 20);
        int energy = Energy();
        player.Position = hopper.Position;
        play.Run(10);
        Expect.Equal($"{energy} 16", $"{Energy()} {body.Size.X}");

        // Out of the ball's way and safe from it, so that nothing but the room meets it.
        player.Position = PixelPosition.FromWhole(40, 100);
        player.BeInvincibleFor(1000);
        ScriptedShot? ball = null;
        play.Until(_ => (ball = arena.Projectiles.OfType<ScriptedShot>().FirstOrDefault()) is not null);
        play.Until(_ => ball!.Velocity.Y > Pixels.Zero);
        play.Until(_ => ball!.HasEnded || ball.Velocity.Y.IsNegative);
        Expect.False(ball!.HasEnded, "it bounces");
        play.Until(_ => ball.HasEnded || !ball.Visible);
        Expect.False(ball.HasEnded, "it flickers before it is gone");

        hopper.Health.Take(30);
        int left = hopper.Health.Current;
        play.Until(_ => hopper.Playing == "bouncing");
        Expect.Equal(12, body.Size.X);
        player.BeInvincibleFor(0);
        player.Position = hopper.Position;
        play.Until(_ => Energy() < energy);
        Expect.Equal($"{energy - 8} {left + 20}", $"{Energy()} {hopper.Health.Current}");
        play.Until(_ => hopper.Playing == "idle");
        Expect.Equal(16, body.Size.X);
    }

    /// <summary>
    /// None of the cartridge's limits hold a mod's enemy (#5072): struck, it is thrown from where the blow came from, blinks,
    /// and launches more than the room has places for, taking none of them; and its own sounds are heard together, each on
    /// a channel of its own, and fall silent as the game is paused.
    /// </summary>
    [Check]
    public void AnEnemyThatIsCodeIsHeldByNoneOfTheCartridgesLimits()
    {
        using var play = new ModPlaying(static () => GameLoad.OfNewGameIn("rooms/crateria/example_arena.room", "InExampleArena", [], static _ => { }), "code");
        play.Until(static session => session.RoomInPlay is not null);
        GameSession session = play.Session;
        Room arena = session.RoomInPlay!;
        arena.Enemies.Single(enemy => enemy.Name == "ExampleBoss").Die();
        var hopper = (ScriptedEnemy)arena.Enemies.Single(enemy => enemy.Name == "ExampleHopper");
        Engine.Collision.Collider body = hopper.GetChildren().OfType<Engine.Collision.Collider>().Single(part => part.Name == "Body");
        play.Until(_ => hopper.Updates > 20 && arena.PlaceHolders.Count == 0);
        session.Player.BeInvincibleFor(1000);
        session.Player.Position = PixelPosition.FromWhole(40, 100);

        foreach (int side in new[] { -1, 1 })
        {
            Pixels stood = hopper.Position.X;
            session.Sounds.TakeAccepted();
            hopper.TakeHit(new Hit(1, HitSide.Player, HitKind.Contact) { At = hopper.Position + PixelOffset.FromWhole(side * 8, 0) }, body);
            Expect.Equal("20 0", $"{arena.Projectiles.OfType<ScriptedShot>().Count(shot => shot.Age == 0)} {arena.PlaceHolders.Count}");
            Expect.Equal("example_spit example_spit", string.Join(" ", session.Sounds.TakeAccepted().Select(sound => $"{sound.Sound} {sound.Channel}")));
            bool hid = false;
            for (int update = 0; update < 10; update++)
            {
                play.Run(1);
                hid |= !hopper.Visible;
            }

            Expect.True(hid, "it blinks");
            Expect.Equal(-side, Math.Sign((hopper.Position.X - stood).ToNumber()));
            play.Run(80);
            Expect.True(hopper.Visible, "it is seen once it has blinked");
        }

        play.Until(_ => session.Sounds.TakeAccepted().Any(sound => sound.Channel == "example_hop"));
        session.Sounds.StopAll();
        Expect.Equal("example_hop example_spit", string.Join(" ", session.Sounds.TakeSilenced().Order(StringComparer.Ordinal)));
        Expect.Equal(0, session.Sounds.TakeSilenced().Count);
    }

    /// <summary>
    /// The mod the overview of making mods makes step by step (<c>docs/making-mods.md</c>, and in Spanish) is, made of the files
    /// as the document gives them, the enemy it says (#5074): it walks at Samus, hops, and hurts her only as it hops.
    /// </summary>
    [Check]
    public void TheModTheOverviewMakesIsWhatItSays()
    {
        foreach (string document in new[] { "making-mods.md", "making-mods.es.md" })
        {
            string text = File.ReadAllText(Path.Combine(Godot.ProjectSettings.GlobalizePath("res://"), "..", "docs", document)).Replace("\r\n", "\n", StringComparison.Ordinal);
            (string Path, string Text)[] files = [.. System.Text.RegularExpressions.Regex.Matches(text, "```(?:json|lua)\n(?://|--) ([\\w/.]+)\n(.*?)```", System.Text.RegularExpressions.RegexOptions.Singleline)
                .Select(file => (file.Groups[1].Value, file.Groups[2].Value))];
            Expect.Equal("mod.json enemies/hopper.json rooms/crateria/landing_site.room code/hopper.luau", string.Join(" ", files.Select(file => file.Path)));
            using var play = new ModPlaying(static () => GameLoad.OfNewGameIn("rooms/crateria/landing_site.room", "AtGunship", [], static _ => { }), mods => mods.Install(folder =>
            {
                foreach ((string path, string held) in files)
                    File.WriteAllText(InstalledMods.PlaceIn(folder, path), held);
            }));
            play.Until(static session => session.RoomInPlay is not null);
            Room room = play.Session.RoomInPlay!;
            Player player = play.Session.Player;
            var hopper = (ScriptedEnemy)room.Enemies.Single(enemy => enemy.Name == "Hopper");
            int energy = player.Inventory.Amount(Data.Amounts.Energy);
            // She walks to it from beside her ship, as the view goes with her and it wakes as it is seen.
            player.Position = PixelPosition.FromWhole(1030, 1180);
            for (int update = 0; update < 600 && hopper.Updates == 0; update++)
                play.Session.Step(new GameInput([GameAction.Left], []));
            Pixels stood = hopper.Position.X;
            play.Until(_ => hopper.Position.X > stood + Pixels.FromWhole(8));
            play.Until(_ => hopper.Playing == "idle" && hopper.Updates > 2);
            player.Position = hopper.Position;
            play.Run(2);
            Expect.Equal(energy, player.Inventory.Amount(Data.Amounts.Energy));
            play.Until(_ => hopper.Playing == "bouncing");
            player.Position = hopper.Position;
            play.Until(_ => player.Inventory.Amount(Data.Amounts.Energy) < energy);
            Expect.Equal(energy - 10, player.Inventory.Amount(Data.Amounts.Energy));
        }
    }

    /// <summary>A page of a mod's own has the rows its code gives, and does what its code says of the one chosen; BACK leads to the mods.</summary>
    [Check]
    public void APageOfAModsOwnIsCode()
    {
        using var play = new ModPlaying(static () => new ScriptedPage("pages/example_hints.json", "example"), "code");
        play.Press(GameAction.MenuDown);
        play.Press(GameAction.Confirm);
        string said = string.Join(" ", Everything(play.Session.Mode).OfType<Godot.Label>().Where(label => label.Name.ToString().StartsWith("Said", StringComparison.Ordinal) && !label.IsQueuedForDeletion()).Select(label => label.Text));
        Expect.True(said.StartsWith("THEY FALL", StringComparison.Ordinal), said);
        play.Press(GameAction.Cancel);
        Expect.True(play.Session.Mode is ModsMode, $"{play.Session.Mode.GetType().Name} follows");
    }

    /// <summary>
    /// A mod whose values for Samus cannot be read stops play on the screen of its failure as the room
    /// Samus plays in is set up, and the room is left behind with Samus taken out of it, never having entered (#5181).
    /// </summary>
    [Check]
    public void SamusWhoseModdedValuesCannotBeReadIsTakenOutOfTheRoomSheNeverEntered()
    {
        using var play = new ModPlaying(static () => new HandsOver(static () => new PlayingMode("rooms/crateria/landing_site.room", "AtGunship")), mods => mods.Install(folder =>
        {
            File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile), "{ \"id\": \"older\", \"name\": \"Older\", \"version\": \"1\", \"game_versions\": \"0\" }");
            File.WriteAllText(InstalledMods.PlaceIn(folder, "samus/samus.json"), "{ \"rules\": [] }");
        }));
        play.Run(1);
        Expect.True(play.Session.Mode is ModFailureMode, $"{play.Session.Mode.GetType().Name} is in control");
        Player samus = play.Session.Player;
        Expect.True(samus.GetParent() is not Room, $"Samus is in {samus.GetParent()?.Name}");
        play.Run(2);
    }

    /// <summary>A preview larger than the screen is shown at its own size, and one the player has taken away stops play on the screen that names it.</summary>
    [Check]
    public void APreviewIsShownWhateverItsSizeAndOneThatIsGoneIsNamed()
    {
        string picture = "";
        using var play = new ModPlaying(static () => new ModsMode("m"), mods => picture = Path.Combine(mods.Install(folder =>
        {
            File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile), "{ \"id\": \"m\", \"name\": \"M\", \"version\": \"1\", \"game_versions\": \"0\", \"previews\": [\"a.png\"] }");
            File.WriteAllBytes(InstalledMods.PlaceIn(folder, "a.png"), Godot.Image.CreateEmpty(300, 240, false, Godot.Image.Format.Rgba8).SavePngToBuffer());
        }).Folder, "a.png"));
        play.Run(60);
        play.Press(GameAction.MenuDown);
        play.Press(GameAction.MenuDown);
        play.Press(GameAction.Confirm);
        Expect.Equal(new Godot.Vector2(300, 240), Everything(play.Session.Mode).OfType<Godot.TextureRect>().Single(shown => shown.Name == "Preview").Size);
        play.Press(GameAction.Cancel);
        File.Delete(picture);
        play.Press(GameAction.Confirm);
        Expect.True(play.Session.Mode is ModFailureMode, $"{play.Session.Mode.GetType().Name} is in control");
        Expect.True(Everything(play.Session.Mode).OfType<Godot.Label>().Any(label => label.Text.Contains("A.PNG", StringComparison.Ordinal)), "it names the file");
    }

    /// <summary>
    /// L and R turn a mod's pictures on its page, the strip over the picture saying which of how many it is; its pictures
    /// over the whole screen begin from the one turned to, and the page shows the one shown there last.
    /// </summary>
    [Check]
    public void LAndRTurnAModsPicturesOnItsPageAndOverTheScreen()
    {
        using var play = new ModPlaying(static () => new ModsMode("m"), mods => mods.Install(folder =>
        {
            File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile), "{ \"id\": \"m\", \"name\": \"M\", \"version\": \"1\", \"game_versions\": \"0\", \"previews\": [\"a.png\", \"b.png\"] }");
            File.WriteAllBytes(InstalledMods.PlaceIn(folder, "a.png"), Godot.Image.CreateEmpty(300, 240, false, Godot.Image.Format.Rgba8).SavePngToBuffer());
            File.WriteAllBytes(InstalledMods.PlaceIn(folder, "b.png"), Godot.Image.CreateEmpty(200, 300, false, Godot.Image.Format.Rgba8).SavePngToBuffer());
        }));
        // A page drawn again leaves the one before until the frame ends: what is shown is what nothing above is freed of.
        static bool Live(Godot.Node node)
        {
            for (Godot.Node? at = node; at is not null; at = at.GetParent())
            {
                if (at.IsQueuedForDeletion())
                    return false;
            }

            return true;
        }

        string Count() => Everything(play.Session.Mode).OfType<Godot.Label>().Single(label => label.Name == "Count" && Live(label)).Text;
        play.Run(60);
        Expect.Equal("1 OF 2", Count());
        play.Press(Game.Data.Actions.MenuPageRight);
        Expect.Equal("2 OF 2", Count());
        play.Press(Game.Data.Actions.MenuPageRight);
        Expect.Equal("1 OF 2", Count());
        play.Press(Game.Data.Actions.MenuPageLeft);
        Expect.Equal("2 OF 2", Count());
        play.Press(GameAction.MenuDown);
        play.Press(GameAction.MenuDown);
        play.Press(GameAction.Confirm);
        Godot.Vector2 Shown() => Everything(play.Session.Mode).OfType<Godot.TextureRect>().Single(shown => shown.Name == "Preview" && Live(shown)).Size;
        Expect.Equal(new Godot.Vector2(200, 300), Shown());
        play.Press(Game.Data.Actions.MenuPageLeft);
        Expect.Equal(new Godot.Vector2(300, 240), Shown());
        play.Press(GameAction.Cancel);
        Expect.Equal("1 OF 2", Count());
    }

    /// <summary>
    /// While a repository is typed on ADD, a tap on the row keeps the typing, as it brings back a touch screen's keyboard;
    /// a controller's cancel or a tap off the row puts it away and gives the page back; a key's cancel is a letter typed.
    /// </summary>
    [Check]
    public void TypingIsPutAwayByAControllersCancelOrATapOffItsRow()
    {
        using var play = new ModPlaying(static () => new ModsMode(), static _ => { });
        Godot.LineEdit? Typing() => Everything(play.Session.Mode).OfType<Godot.LineEdit>().SingleOrDefault(entry => !entry.IsQueuedForDeletion());
        void Ask()
        {
            play.Press(GameAction.MenuDown);
            play.Press(GameAction.Confirm);
            play.Run(30);
            Expect.True(Typing() is not null, "ADD asks for a repository");
        }

        void Tap(Godot.Vector2 at)
        {
            play.Session.Step(new GameInput([], [], pointer: new Pointer(new Godot.Vector2I(Godot.Mathf.FloorToInt(at.X), Godot.Mathf.FloorToInt(at.Y)), Moved: true, Pressed: true, Back: false, Wheel: 0, Tapped: true)));
            play.Run(1);
        }

        play.Run(60);
        play.Press(GameAction.MenuDown);
        play.Press(GameAction.MenuDown);
        play.Press(GameAction.Confirm);
        play.Run(30);
        Ask();
        Godot.LineEdit entry = Typing()!;
        Tap(entry.GetGlobalTransformWithCanvas() * (entry.Size / 2));
        Expect.True(Typing() is not null, "a tap on the row keeps the typing");
        play.Session.Step(new GameInput([GameAction.Cancel], [GameAction.Cancel], ["key:C"]));
        play.Run(1);
        Expect.True(Typing() is not null, "a key's cancel is a letter typed");
        play.Session.Step(new GameInput([GameAction.Cancel], [GameAction.Cancel], ["face:0"]));
        play.Run(1);
        Expect.True(Typing() is null, "a controller's cancel puts it away");
        Expect.True(play.Session.Mode is ModsMode, $"{play.Session.Mode.GetType().Name} follows");
        play.Press(GameAction.MenuUp);
        Ask();
        Tap(new Godot.Vector2(2, 2));
        Expect.True(Typing() is null, "a tap off the row puts it away");
        play.Press(GameAction.MenuUp);
        Ask();
        play.Session.Step(new GameInput([], [], pointer: new Pointer(new Godot.Vector2I(2, 2), Moved: false, Pressed: false, Back: true, Wheel: 0)));
        play.Run(1);
        Expect.True(Typing() is null, "and so does the pointer's back");
    }

    /// <summary>
    /// Words entered with Enter, or put away with Escape, are taken in the next update given to the typing, which takes the
    /// whole of it: the key is not also a press of the menu's in that update, as Enter is the menus' start.
    /// </summary>
    [Check]
    public void TheKeyThatEndsTypingIsNotAlsoTheMenus()
    {
        var entry = new Godot.LineEdit();
        try
        {
            var ended = new List<string>();
            var typing = new Typing(entry, words => ended.Add($"entered {words}"), () => ended.Add("cancelled"));
            entry.EmitSignal(Godot.LineEdit.SignalName.TextSubmitted, "FOG");
            Expect.Equal(0, ended.Count, "nothing is done as Enter is heard");
            typing.Step(new GameInput([GameAction.Pause], [GameAction.Pause], ["key:Enter"]));
            Expect.Equal("entered FOG", string.Join(", ", ended), "the update the menu gives the typing takes the words");
            typing.Step(new GameInput([GameAction.Cancel], [GameAction.Cancel], ["face:1"]));
            Expect.Equal("entered FOG, cancelled", string.Join(", ", ended), "after, the update is the typing's as before");
        }
        finally
        {
            entry.Free();
        }
    }

    /// <summary>
    /// The options' Filter search is put away as the MODS page's typing is: a tap on its box keeps it, a key's cancel is a
    /// letter, and a controller's cancel, a tap off the box or the pointer's back puts it away.
    /// </summary>
    [Check]
    public void TheFilterSearchIsPutAwayByAControllersCancelOrATapOffIt()
    {
        using var play = new ModPlaying(OptionsMenuMode.AtHome, static _ => { });
        static bool Live(Godot.Node node)
        {
            for (Godot.Node? at = node; at is not null; at = at.GetParent())
            {
                if (at.IsQueuedForDeletion())
                    return false;
            }

            return true;
        }

        Godot.LineEdit? Typing() => Everything(play.Session.Mode).OfType<Godot.LineEdit>().SingleOrDefault(Live);
        void Ask()
        {
            typeof(OptionsMenuMode).GetMethod("AskPresetSearch", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(play.Session.Mode, []);
            play.Run(1);
            Expect.True(Typing() is not null, "the search is asked for");
        }

        void Step(GameInput input)
        {
            play.Session.Step(input);
            play.Run(1);
        }

        static Pointer Tap(Godot.Vector2 at) => new(new Godot.Vector2I(Godot.Mathf.FloorToInt(at.X), Godot.Mathf.FloorToInt(at.Y)), Moved: true, Pressed: true, Back: false, Wheel: 0, Tapped: true);
        play.Run(120);
        Ask();
        Godot.LineEdit entry = Typing()!;
        Step(new GameInput([], [], pointer: Tap(entry.GetGlobalTransformWithCanvas() * (entry.Size / 2))));
        Expect.True(Typing() is not null, "a tap on the box keeps the typing");
        Step(new GameInput([GameAction.Cancel], [GameAction.Cancel], ["key:C"]));
        Expect.True(Typing() is not null, "a key's cancel is a letter typed");
        Step(new GameInput([GameAction.Cancel], [GameAction.Cancel], ["face:0"]));
        Expect.True(Typing() is null, "a controller's cancel puts it away");
        Expect.True(play.Session.Mode is OptionsMenuMode, $"{play.Session.Mode.GetType().Name} follows");
        Ask();
        Step(new GameInput([], [], pointer: Tap(new Godot.Vector2(2, 2))));
        Expect.True(Typing() is null, "a tap off the box puts it away");
        Ask();
        Step(new GameInput([], [], pointer: new Pointer(new Godot.Vector2I(2, 2), Moved: false, Pressed: false, Back: true, Wheel: 0)));
        Expect.True(Typing() is null, "and so does the pointer's back");
    }

    /// <summary>Two mods that need each other, both off, are switched on together from either's page, and nothing is set aside.</summary>
    [Check]
    public void TwoModsThatNeedEachOtherAreSwitchedOnTogether()
    {
        InstalledMods? kept = null;
        using var play = new ModPlaying(static () => new ModsMode("a"), mods =>
        {
            foreach ((string id, string other) in new[] { ("a", "b"), ("b", "a") })
            {
                mods.Install(folder => File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile),
                    $"{{ \"id\": \"{id}\", \"name\": \"{id}\", \"version\": \"1.0.0\", \"game_versions\": \"0\", \"requires\": {{ \"{other}\": \"1.0.0\" }} }}"));
                mods.Switch(id, on: false);
            }

            kept = mods;
        });
        play.Run(60);
        play.Press(GameAction.Confirm);
        InstalledMods mods = kept ?? throw new InvalidOperationException("No mods were installed.");
        Expect.True(mods.Find("a").On && mods.Find("b").On, $"a is {mods.Find("a").On}, b {mods.Find("b").On}");
        play.Run(2);
        Expect.Equal("", string.Join("\n", mods.AllSetAside), "nothing is set aside");
    }

    /// <summary>A controller's confirm, on whatever button its labels put it, opens the row chosen on MODS, and is not taken as the corner's BACK where that button is the cartridge's B.</summary>
    [Check]
    public void AControllersConfirmIsNotTakenAsTheCornersBack()
    {
        using var play = new ModPlaying(static () => new ModsMode(), static _ => { });
        play.Run(60);
        play.Session.Step(new GameInput([GameAction.Confirm], [GameAction.Confirm], ["face:0", Engine.Input.InputMapping.PrintedConfirm]));
        play.Run(60);
        Expect.True(play.Session.Mode is ModsMode, $"{play.Session.Mode.GetType().Name} follows");
        Expect.Equal("Installed", $"{typeof(ModsMode).GetField("_page", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(play.Session.Mode)}", "the page open");
    }

    /// <summary>
    /// Going back while a download is under way stops it and goes back, the corner showing BACK while it can; while files are
    /// written, which cannot be stopped, the corner shows no BACK and going back waits.
    /// </summary>
    [Check]
    public void GoingBackStopsADownloadAndWaitsForFilesWritten()
    {
        using var play = new ModPlaying(static () => new ModsMode(), static _ => { });
        const System.Reflection.BindingFlags Inside = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        string Page() => $"{typeof(ModsMode).GetField("_page", Inside)!.GetValue(play.Session.Mode)}";
        bool ShowsBack() => Everything(play.Session.Mode).OfType<CornerButtons>().Single(node => !node.IsQueuedForDeletion())
            .GetChildren().Any(child => child.Name == Game.Data.Controls.B && !child.IsQueuedForDeletion());
        play.Run(60);
        play.Press(GameAction.Confirm);
        Expect.Equal("Installed", Page());

        System.Threading.CancellationToken stopped = default;
        Func<System.Threading.CancellationToken, System.Threading.Tasks.Task<Action>> download = stop =>
        {
            stopped = stop;
            return System.Threading.Tasks.Task.Delay(System.Threading.Timeout.Infinite, stop).ContinueWith<Action>(static _ => static () => { }, System.Threading.CancellationToken.None);
        };
        typeof(ModsMode).GetMethod("BeginStoppable", Inside)!.Invoke(play.Session.Mode, [download]);
        Expect.True(ShowsBack(), "BACK is shown while the download goes on");
        play.Press(GameAction.Cancel);
        Expect.True(stopped.IsCancellationRequested, "going back stops the download");
        Expect.Equal("Top", Page());

        play.Press(GameAction.Confirm);
        var writing = new System.Threading.Tasks.TaskCompletionSource<Action>();
        typeof(ModsMode).GetMethod("Begin", Inside)!.Invoke(play.Session.Mode, [writing.Task, null]);
        Expect.False(ShowsBack(), "no BACK is shown while files are written");
        play.Press(GameAction.Cancel);
        Expect.Equal("Installed", Page());
        writing.SetResult(static () => { });
        play.Run(1);
        Expect.True(ShowsBack(), "BACK is shown once they are");
    }

    /// <summary>A notice too long for the corner beside its buttons is cut short to fit, not left unshown.</summary>
    [Check]
    public void ANoticeTooLongForTheCornerIsCutShort()
    {
        using var play = new ModPlaying(static () => new ModsMode(), static _ => { });
        play.Run(60);
        CornerButtons corner = Everything(play.Session.Mode).OfType<CornerButtons>().Single(node => !node.IsQueuedForDeletion());
        corner.Show([new CornerButtons.Button(GameAction.Cancel.Name, "menu_back")], new CornerButtons.Notice(new string('W', 400), Godot.Colors.White));
        Godot.Node2D notice = corner.GetChildren().OfType<Godot.Node2D>().Single(child => child.Name == "Notice");
        int letters = Everything(notice).Count(node => node.Name == "Letter");
        Expect.True(letters is > 3 and < 400, $"the notice is cut short to {letters} letters");
    }

    /// <summary>A mod switched off whose manifest cannot be read can still be switched on from its page, to be told of as it is laid.</summary>
    [Check]
    public void AModThatCannotBeReadCanBeSwitchedOn()
    {
        InstalledMods? kept = null;
        using var play = new ModPlaying(static () => new ModsMode("bare"), mods =>
        {
            mods.Install(folder => File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile),
                "{ \"id\": \"bare\", \"name\": \"bare\", \"version\": \"1.0.0\", \"game_versions\": \"0\" }"));
            mods.Switch("bare", on: false);
            File.WriteAllText(Path.Combine(mods.Find("bare").Folder, InstalledMods.ManifestFile), "{");
            mods.ReadAgain();
            kept = mods;
        });
        InstalledMods mods = kept ?? throw new InvalidOperationException("No mods were installed.");
        Expect.True(mods.Find("bare").Unread is not null, "its manifest cannot be read");
        play.Run(60);
        play.Press(GameAction.Confirm);
        Expect.True(mods.Find("bare").On, "it is switched on");
    }

    /// <summary>Over the whole screen, a tap on the corner's L shows a mod's picture before, and a tap anywhere else the next.</summary>
    [Check]
    public void ATapOnTheCornersLShowsThePictureBefore()
    {
        using var play = new ModPlaying(static () => new ModsMode("m"), mods => mods.Install(folder =>
        {
            File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile), "{ \"id\": \"m\", \"name\": \"M\", \"version\": \"1\", \"game_versions\": \"0\", \"previews\": [\"a.png\", \"b.png\", \"c.png\"] }");
            File.WriteAllBytes(InstalledMods.PlaceIn(folder, "a.png"), Godot.Image.CreateEmpty(300, 240, false, Godot.Image.Format.Rgba8).SavePngToBuffer());
            File.WriteAllBytes(InstalledMods.PlaceIn(folder, "b.png"), Godot.Image.CreateEmpty(200, 300, false, Godot.Image.Format.Rgba8).SavePngToBuffer());
            File.WriteAllBytes(InstalledMods.PlaceIn(folder, "c.png"), Godot.Image.CreateEmpty(100, 100, false, Godot.Image.Format.Rgba8).SavePngToBuffer());
        }));
        static bool Live(Godot.Node node)
        {
            for (Godot.Node? at = node; at is not null; at = at.GetParent())
            {
                if (at.IsQueuedForDeletion())
                    return false;
            }

            return true;
        }

        void Tap(Godot.Vector2 at)
        {
            play.Session.Step(new GameInput([], [], pointer: new Pointer(new Godot.Vector2I(Godot.Mathf.FloorToInt(at.X), Godot.Mathf.FloorToInt(at.Y)), Moved: true, Pressed: true, Back: false, Wheel: 0, Tapped: true)));
            play.Run(1);
        }

        Godot.Vector2 Shown() => Everything(play.Session.Mode).OfType<Godot.TextureRect>().Single(shown => shown.Name == "Preview" && Live(shown)).Size;
        play.Run(60);
        play.Press(GameAction.MenuDown);
        play.Press(GameAction.MenuDown);
        play.Press(GameAction.Confirm);
        Expect.Equal(new Godot.Vector2(300, 240), Shown());
        CornerButtons corner = Everything(play.Session.Mode).OfType<CornerButtons>().Single(Live);
        Godot.TextureRect left = Everything(corner).OfType<Godot.Node2D>().Single(button => button.Name == Game.Data.Controls.L)
            .GetChildren().OfType<Godot.Node2D>().First().GetChildren().OfType<Godot.TextureRect>().Last();
        Tap(left.GetGlobalTransformWithCanvas() * (left.Size / 2));
        Expect.Equal(new Godot.Vector2(200, 200), Shown());
        Tap(new Godot.Vector2(20, 20));
        Expect.Equal(new Godot.Vector2(300, 240), Shown());
    }

    /// <summary>An error in code stops play on the screen of a mod's failure, which names the mod, the file and the line; and so does code the player stops as it goes on without end.</summary>
    [Check]
    public void AFailureOfCodeStopsPlayAndNamesItsLine()
    {
        foreach ((string code, int line, string says) in new[]
        {
            ("local M = {}\nfunction M.step(self)\n  self:begin_gam()\nend\nreturn M", 3, "begin_gam"),
            ("local M = {}\nfunction M.step(self)\n  self:write(1, 2, 3, 4)\nend\nreturn M", 3, "Text is wanted"),
            ("local M = {}\nfunction M.step(self)\n  self.grant(3)\nend\nreturn M", 3, "Thing is wanted"),
        })
        {
            using var play = new ModPlaying(static () => new ScriptedMode("modes/wrong.json", []), mods => mods.Install(folder =>
            {
                File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile), "{ \"id\": \"wrong\", \"name\": \"Wrong\", \"version\": \"1\", \"game_versions\": \"0\" }");
                File.WriteAllText(InstalledMods.PlaceIn(folder, "modes/wrong.json"), "{ \"name\": \"Wrong\", \"code\": \"code/wrong.luau\" }");
                File.WriteAllText(InstalledMods.PlaceIn(folder, "code/wrong.luau"), code);
            }));
            play.Run(1);
            Expect.True(play.Session.Mode is ModFailureMode, $"{says}: {play.Session.Mode.GetType().Name} is in control");
            string[] told = [.. Everything(play.Session.Mode).OfType<Godot.Label>().Select(label => label.Text)];
            Expect.True(told.Any(text => text.Contains($"CODE/WRONG.LUAU, LINE {line}", StringComparison.Ordinal)), string.Join(" / ", told));
            Expect.True(string.Join(" ", told).Contains(says.ToUpperInvariant(), StringComparison.Ordinal), string.Join(" / ", told));
        }

        using var hung = new LuauMod("hung", static (code, milliseconds) =>
        {
            if (milliseconds is not null)
                code.Stop();
        });
        int module = hung.Load("code/hung.luau", "local M = {}\nfunction M.go()\n  while true do end\nend\nfunction M.fine() return 1 end\nreturn M");
        ModCodeException? stopped = null;
        try
        {
            hung.Call(hung.Find(module, "go")!.Value, [], []);
        }
        catch (ModCodeException exception)
        {
            stopped = exception;
        }

        Expect.Equal("code/hung.luau:3: stopped by the player", stopped?.Problem ?? "nothing");
        Expect.Equal(1, hung.Call(hung.Find(module, "fine")!.Value, [], new ModValue[1]), "what is called next runs");
    }

    /// <summary>A mode that hands control on at its first update, as a menu hands it to the next.</summary>
    private sealed partial class HandsOver(Func<GameMode> next) : GameMode
    {
        public HandsOver() : this(() => throw new InvalidOperationException("No next mode.")) { }

        public override GameMode Step(GameInput input) => next();
    }

    private static IEnumerable<Godot.Node> Everything(Godot.Node node) => node.GetChildren().SelectMany(child => Everything(child).Prepend(child));

    /// <summary>
    /// A mod whose rooms cannot be read, or do not fit the world, is told of as the world is read at the game's start, by its
    /// file and the line, and the game goes on to its title from there: a value of the wrong form, a door that leads to a
    /// room or a door there is none of, a door taken away that another leads to, a thing defined by no file, and an item
    /// remembered as another is.
    /// </summary>
    [Check]
    public void ARoomOfAModsThatDoesNotFitIsToldOfAsTheGameStarts()
    {
        const string landing = "rooms/crateria/landing_site.room", tube = "rooms/crateria/crateria_tube.room";
        foreach ((string file, string room, string says) in new[]
        {
            (landing, "{ \"map_cell\": \"here\" }", "is not a list"),
            (landing, "{ \"things\": { \"ToCrateriaTube\": { \"leads_to_room\": \"rooms/crateria/no_such.room\" } } }", "rooms/crateria/no_such.room, which does not exist"),
            (landing, "{ \"things\": { \"ToCrateriaTube\": { \"leads_to_exit\": \"NoSuch\" } } }", "which has no such exit"),
            (landing, "{ \"things\": { \"ToCrateriaTube\": { \"leads_to_exit\": \"\" } } }", "but names no exit there"),
            (tube, "{ \"things\": { \"ToLandingSite\": null } }", "which has no such exit"),
            (landing, "{ \"things\": { \"New\": { \"definition\": \"enemies/no_such.json\", \"at\": [0, 0] } } }", "enemies/no_such.json\", a file that does not exist"),
            (landing, "{ \"things\": { \"New\": { \"definition\": \"items/bombs.json\", \"at\": [0, 0], \"remembered_as\": \"alpha_power_bomb_chozo_power_bomb_tank\" } } }", "as another item is"),
        })
        {
            using var play = new ModPlaying(static () => new TitleMode(TitleMode.Beginning.AtRest), mods => mods.Install(folder =>
            {
                File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile), "{ \"id\": \"wrong\", \"name\": \"Wrong\", \"version\": \"1\", \"game_versions\": \"0\" }");
                File.WriteAllText(InstalledMods.PlaceIn(folder, file), room);
            }));
            GameSession session = play.Session;
            ModFailure? failure = null;
            try
            {
                _ = session.WorldIndex;
            }
            catch (ContentException wrong)
            {
                failure = ModFailure.Of(wrong, session.Mods, session.Content);
            }

            Expect.Equal($"wrong {file} 1", $"{failure?.Mod} {failure?.File} {failure?.Line}");
            Expect.True(failure!.Problem!.Contains(says, StringComparison.Ordinal), failure.Problem);
            session.ReadWorld();
            Expect.True(session.Mode is ModFailureMode, $"{says}: {session.Mode.GetType().Name} is in control");
            play.Press(GameAction.Confirm);
            Expect.True(session.Mode is TitleMode, $"{says}: {session.Mode.GetType().Name} is in control");
        }
    }

    /// <summary>Progress a download tells after its page has closed is let go, not shown on the bar freed with the page.</summary>
    [Check]
    public void ProgressToldAfterThePageClosesIsLetGo()
    {
        var bar = new Godot.ProgressBar { MaxValue = 1, Step = 0 };
        ModsMode.Measure(bar, 0.25);
        Expect.Equal(0.25, bar.Value, "the bar shows the progress told while it is there");
        bar.Free();
        ModsMode.Measure(bar, 0.5);
    }

    private sealed class ModPlaying : IDisposable
    {
        private readonly GameLoop _loop = new() { Name = "ExampleLoop" };
        private readonly string _folder = Path.Combine(Path.GetTempPath(), "example-mod-" + Guid.NewGuid().ToString("N"));
        private readonly ModdedGame _game;

        /// <summary>Plays with the project's example mod, its options <paramref name="on"/> switched on and the rest off.</summary>
        public ModPlaying(Func<GameMode> first, params string[] on)
            : this(first, ProjectMods.InstallInto, new ProjectMod("example", on))
        {
        }

        public ModPlaying(Func<GameMode> first, Action<InstalledMods> installs)
            : this(first, (folder, _) =>
            {
                var mods = new InstalledMods(folder, ProjectDefinition.Loaded.IsLookOrSound);
                installs(mods);
                return mods;
            })
        {
        }

        private ModPlaying(Func<GameMode> first, Func<string, IReadOnlyList<ProjectMod>, InstalledMods> installs, params ProjectMod[] mods)
        {
            _game = ModdedGame.Of(first);
            Options options = Options.Load(Path.Combine(_folder, "options.json"), _game.StandardBindings);
            options.AddMissingControls(_game.StandardControls);
            InstalledMods installed = installs(Path.Combine(_folder, InstalledMods.Folder), mods);
            _loop.Start(_game, new NothingPressed(), ContentLibrary.ForProject(), installed, new SaveFile(Path.Combine(_folder, "saves"), _game.SaveSlots), options);
            TestRunner.Stage.AddChild(_loop);
            _loop.SetPhysicsProcess(false);
            Expect.Equal("", string.Join("\n", installed.AllSetAside), "no mod is left out");
        }

        public GameSession Session => _loop.Session;

        public void Run(int updates)
        {
            for (int update = 0; update < updates; update++)
                Session.Step(GameInput.None);
        }

        public void Press(GameAction action)
        {
            Session.Step(new GameInput([action], [action]));
            Run(1);
        }

        /// <summary>Plays with nothing held until <paramref name="holds"/>, which it does within the updates a check can wait.</summary>
        public void Until(Func<GameSession, bool> holds)
        {
            for (int update = 0; update < 2000; update++)
            {
                if (holds(Session))
                    return;
                Run(1);
                Expect.True(Session.Mode is not ModFailureMode, "play stops at a failure of the mod");
            }

            throw new CheckFailedException($"It was not so in 2000 updates; {Session.Mode.GetType().Name} is in control.");
        }

        /// <summary>Puts Samus in <paramref name="room"/>, come in by <paramref name="entry"/>.</summary>
        public Room Enter(string room, string entry)
        {
            Until(static session => session.Mode is PlayingMode);
            var playing = (PlayingMode)Session.Mode;
            playing.ChangeRoom(room, new RoomEntry(entry, PixelVelocity.Zero, Facing.Right));
            return playing.Room;
        }

        public void Dispose()
        {
            TestRunner.Stage.RemoveChild(_loop);
            _loop.Free();
            _game.Dispose();
            Directory.Delete(_folder, recursive: true);
        }
    }
}
