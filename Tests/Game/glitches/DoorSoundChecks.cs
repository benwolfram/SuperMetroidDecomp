using Engine.Actors;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Compatibility;
using static Game.Tests.Glitches.Captures;

namespace Game.Tests.Glitches;

/// <summary>
/// The cartridge's exchange of its sounds with the sound program, which a door's passage waits on: Classic's
/// processing verifications (#422), each against the original CPU's records its capture keeps. The probes queued
/// sounds 1 to 3 at the lowest priority that admits three (the cartridge's "Max3" queueing) and answered each library's
/// port with what the game had written to it, <c>lag</c> updates and one later; the game's library queues
/// (<see cref="SoundLibraryQueue"/>) are played with the same answers.
/// </summary>
public sealed class DoorSoundChecks
{
    /// <summary>
    /// The three libraries together, 0 to 3 sounds queued in each (the 64 combinations), the ring begun at 0 or 14,
    /// and each library answered after a lag of 0, 1 or 2 updates, rising or falling with the library: on each of 32
    /// updates, how many sounds wait in each library, what each writes to its port (a sound, nothing asked, or no write)
    /// and whether any sound waits at all, the door's question, match the original CPU's: Classic's combined sound
    /// queues (#422, <c>door-sound-422.zip</c>, entry <c>combined-sound-422.csv</c>, all 24,576 rows). Where the ring
    /// begins is the cartridge's bookkeeping; the count waiting is what it keeps.
    /// </summary>
    [Check]
    public void SoundQueuesTakeTurnsAsOnTheCartridge()
    {
        string[] lines = Lines("door-sound-422.zip", "combined-sound-422.csv");
        string[] header = lines[0].Split(',');
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        (int countsColumn, int startColumn, int reverseColumn, int frameColumn, int libraryColumn, int readColumn, int writeColumn, int portColumn, int queuedColumn) =
            (Column("counts"), Column("start"), Column("reverse"), Column("frame"), Column("library"), Column("read"), Column("write"), Column("port"), Column("queued"));
        var failures = new List<string>();
        int cases = 0;
        foreach (var group in lines.Skip(1).Select(line => line.Split(',')).GroupBy(fields => (Counts: int.Parse(fields[countsColumn]), Start: fields[startColumn], Reverse: fields[reverseColumn] == "1")))
        {
            cases++;
            var queues = new SoundLibraryQueue[3];
            var answers = new Answers[3];
            for (int library = 0; library < 3; library++)
            {
                queues[library] = Queued((group.Key.Counts >> (library * 2)) & 3);
                answers[library] = new Answers(group.Key.Reverse ? 2 - library : library);
            }

            var rows = group.ToLookup(fields => int.Parse(fields[frameColumn]));
            for (int frame = 0; frame < 32; frame++)
            {
                string[] ports = new string[3];
                for (int library = 0; library < 3; library++)
                    ports[library] = answers[library].Turn(queues[library], frame);
                bool queued = queues.Any(queue => queue.Waiting > 0);
                foreach (string[] fields in rows[frame])
                {
                    int library = int.Parse(fields[libraryColumn]);
                    int waiting = (int.Parse(fields[writeColumn]) - int.Parse(fields[readColumn])) & 15;
                    string expected = $"{waiting},{fields[portColumn]},{fields[queuedColumn]}";
                    string actual = $"{queues[library].Waiting},{ports[library]},{(queued ? 1 : 0)}";
                    if (actual != expected && failures.Count < 10)
                        failures.Add($"counts {group.Key.Counts} start {group.Key.Start} reverse {group.Key.Reverse} update {frame} library {library}: waiting,port,queued expected {expected}, got {actual}");
                }
            }
        }

        Expect.Equal(256, cases);
        Expect.Equal(0, failures.Count, string.Join("; ", failures));
    }

    /// <summary>
    /// A door's passage waiting for the sounds to run out: one library at a time, 0 to 3 sounds queued and answered
    /// after a lag of 0, 1 or 2 updates. The door asks whether any sound waits on its turn, before the update's sound
    /// turns (<see cref="Engine.Core.SoundRequests.HasQueuedSounds"/>, read by the passage's wait): it goes on on the
    /// first update that finds none, an empty queue on its first, one sound on its second whatever its answer, and what
    /// each update writes to the port matches the original CPU's: Classic's door wait hand-off (#422, entry
    /// <c>door-wait-handoff-422.csv</c>, all 36 cases). Samus is held where she is meanwhile, as the capture keeps her.
    /// </summary>
    [Check]
    public void DoorsWaitForTheSoundsAsOnTheCartridge()
    {
        string[] lines = Lines("door-sound-422.zip", "door-wait-handoff-422.csv");
        string[] header = lines[0].Split(',');
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        (int libraryColumn, int countColumn, int lagColumn, int frameColumn, int phaseColumn, int portColumn) =
            (Column("library"), Column("count"), Column("lag"), Column("frame"), Column("phase"), Column("port"));
        var failures = new List<string>();
        int cases = 0;
        foreach (var group in lines.Skip(1).Select(line => line.Split(',')).GroupBy(fields => (Library: fields[libraryColumn], Count: int.Parse(fields[countColumn]), Lag: int.Parse(fields[lagColumn]))))
        {
            cases++;
            SoundLibraryQueue queue = Queued(group.Key.Count);
            var answers = new Answers(group.Key.Lag);
            foreach (string[] fields in group.OrderBy(fields => int.Parse(fields[frameColumn])))
            {
                int frame = int.Parse(fields[frameColumn]);
                bool goesOn = queue.Waiting == 0;
                string port = answers.Turn(queue, frame);
                string expected = $"{(fields[phaseColumn] == "E29E" ? "waits" : "goes on")},{fields[portColumn]}";
                string actual = $"{(goesOn ? "goes on" : "waits")},{port}";
                if (actual != expected)
                {
                    failures.Add($"library {group.Key.Library} count {group.Key.Count} lag {group.Key.Lag} update {frame}: door,port expected {expected}, got {actual}");
                    break;
                }
            }
        }

        Expect.Equal(36, cases);
        Expect.Equal(0, failures.Count, string.Join("; ", failures));
    }

    /// <summary>
    /// What eleven of her actions queue in each library, which a door's passage then waits on: choosing an item, a spin
    /// jump begun, a Space Jump, a Screw Attack turned about in the air (nothing), a spin ended by an aim, the same while
    /// charging, a Power Beam and a Wave Beam shot, a charged shot let go, a bomb's burst, and a shinespark's windup begun
    /// while charging; each again with a Power Bomb's blast under way, which turns every sound away. How many sounds each
    /// library is asked for on the action's update matches the original CPU's: Classic's processing actions (#422,
    /// <c>door-sound-422.zip</c>, entry <c>processing-actions-422.csv</c>, all 22). Which sound it is, is what is heard.
    /// The probe's charging spin end was two calls of the cartridge's look at her shot, the charge's sound asked for
    /// again on the second, and its shinespark the windup's start with the launch's sound: here the spin's end and the
    /// update after, and the windup from the jump to the launch.
    /// </summary>
    [Check]
    public void ActionsQueueTheirSoundsAsOnTheCartridge()
    {
        string[] lines = Lines("door-sound-422.zip", "processing-actions-422.csv");
        string[] header = lines[0].Split(',');
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        (int actionColumn, int bombColumn, int samusColumn, int enemyColumn, int roomColumn) =
            (Column("action"), Column("power_bomb"), Column("lib1_count"), Column("lib2_count"), Column("lib3_count"));
        GlitchRoom room = GlitchRoom.Open("processing", 40, 20, (_, row) => row == 16);
        int lifetime = PowerBombLifetime(room);
        using var assets = new GlitchAssets();
        var failures = new List<string>();
        foreach (string[] fields in lines.Skip(1).Select(line => line.Split(',')))
        {
            string action = fields[actionColumn];
            using var play = new GlitchPlay(room, PixelPosition.FromWhole(200, 235), Facing.Right, assets: assets);
            Samus samus = play.Samus;
            samus.Inventory.SetCapacity(Amounts.Energy, 99);
            samus.Inventory.Fill(Amounts.Energy);
            if (fields[bombColumn] == "1")
            {
                // A Power Bomb's blast under way, well away from her.
                samus.Inventory.Grant(Equipment.MorphBall);
                PowerBomb blast = LayPowerBomb(samus, PixelPosition.FromWhole(560, 235));
                for (int update = 0; !blast.IsExploding; update++)
                {
                    if (update == lifetime)
                        throw new CheckFailedException("The Power Bomb's blast did not begin.");
                    play.Step();
                }
            }

            IReadOnlyList<AcceptedSound> heard = Act(play, samus, action);
            string actual = string.Join(",", new[] { "samus", "enemy", "room" }.Select(library => heard.Count(sound => sound.Channel == library)));
            string expected = string.Join(",", fields[samusColumn], fields[enemyColumn], fields[roomColumn]);
            if (actual != expected)
                failures.Add($"{action} power bomb {fields[bombColumn]}: samus,enemy,room expected {expected}, got {actual} ({string.Join(" ", heard.Select(sound => sound.Sound))}) in {samus.State.GetType().Name}");
        }

        Expect.Equal(0, failures.Count, string.Join("; ", failures));
    }

    /// <summary>
    /// With the Screw Attack on too, a space jump asks for no sound: the cartridge's setting up of the spin from a spin
    /// asks for the Space Jump's sound only, and the Screw Attack's looping one goes on ($91:F624).
    /// </summary>
    [Check]
    public void AScrewAttacksSpaceJumpAsksForNoSound()
    {
        GlitchRoom room = GlitchRoom.Open("processing", 40, 20, (_, row) => row == 16);
        using var assets = new GlitchAssets();
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(200, 235), Facing.Right, assets: assets);
        play.Samus.Inventory.Grant(Equipment.ScrewAttack);

        IReadOnlyList<AcceptedSound> heard = Act(play, play.Samus, "space-jump-check");

        Expect.Equal(0, heard.Count, string.Join(" ", heard.Select(sound => sound.Sound)));
    }

    /// <summary>Plays up to <paramref name="action"/> and then its update, returning what was asked for on that update.</summary>
    private static IReadOnlyList<AcceptedSound> Act(GlitchPlay play, Samus samus, string action)
    {
        Inventory inventory = samus.Inventory;
        GameAction[] Until(Func<bool> ready, Func<GameAction[]> held, int most = 120)
        {
            for (int update = 0; !ready(); update++)
            {
                if (update == most)
                    throw new CheckFailedException($"{action}: the moment did not come; she is in {samus.State.GetType().Name}.");
                play.Step(held());
            }

            return [];
        }

        IReadOnlyList<AcceptedSound> On(GameAction[] held)
        {
            play.Session.Sounds.TakeAccepted();
            play.Step(held);
            return play.Session.Sounds.TakeAccepted();
        }

        void Spin(GameAction[] also)
        {
            for (int update = 0; update < 8; update++)
                play.Step([GameAction.Right, .. also]);
            play.Step([GameAction.Right, GameAction.Jump, .. also]);
            Until(() => samus.State is SpinJumpingState && samus.Velocity.Y > Pixels.Zero, () => [GameAction.Right, GameAction.Jump, .. also]);
        }

        switch (action)
        {
            case "hud-select":
                inventory.SetCapacity(Amounts.Missiles, 5);
                inventory.Fill(Amounts.Missiles);
                play.Step();
                return On([Actions.ItemSelect]);
            case "spin-start":
                for (int update = 0; update < 8; update++)
                    play.Step([GameAction.Right]);
                return On([GameAction.Right, GameAction.Jump]);
            case "space-jump-check":
                // A fresh press of Jump on each update of the spin's fall in turn, until one is in the Space Jump's
                // reach and sets her rising again: that update is the check's.
                inventory.Grant(Equipment.SpaceJump);
                Spin([]);
                for (int update = 0; update < 60 && samus.State is SpinJumpingState; update++)
                {
                    play.Step([GameAction.Right]);
                    IReadOnlyList<AcceptedSound> tried = On([GameAction.Right, GameAction.Jump]);
                    if (samus.Velocity.Y < Pixels.Zero)
                        return tried;
                }

                throw new CheckFailedException("No press of Jump in the spin's fall was a Space Jump.");
            case "screw-attack-control":
                inventory.Grant(Equipment.ScrewAttack);
                Spin([]);
                return On([GameAction.Left, GameAction.Jump]);
            case "break-spin":
                Spin([]);
                return On([Actions.AngleUp]);
            case "break-spin-charging":
                inventory.Grant(Equipment.ChargeBeam);
                for (int update = 0; update < 30; update++)
                    play.Step([GameAction.Attack]);
                Spin([GameAction.Attack]);

                // The spin's end and the update after it, on which the charge's sound is asked for again, as the
                // cartridge's next look at her shot does: the probe's two calls.
                IReadOnlyList<AcceptedSound> ended = On([GameAction.Attack, Actions.AngleUp]);
                return [.. ended, .. On([GameAction.Attack, Actions.AngleUp])];
            case "fire-power-beam":
                play.Step();
                return On([GameAction.Attack]);
            case "fire-wave-beam":
                inventory.Grant(Equipment.WaveBeam);
                play.Step();
                return On([GameAction.Attack]);
            case "release-charge":
                inventory.Grant(Equipment.ChargeBeam);
                for (int update = 0; update < 90; update++)
                    play.Step([GameAction.Attack]);
                return On([]);
            case "bomb-explosion":
                inventory.Grant(Equipment.MorphBall);
                inventory.Grant(Equipment.Bombs);
                samus.ChangeState(new CrawlingState());
                for (int update = 0; update < 8; update++)
                    play.Step();
                play.Step([GameAction.Attack]);
                Bomb bomb = play.Room.Projectiles.OfType<Bomb>().Single();
                Until(() => bomb.Age >= bomb.Settings.LastsUpdates - 1, () => []);
                return On([]);
            case "shinespark-activation":
                inventory.Grant(Equipment.SpeedBooster);
                inventory.Grant(Equipment.ChargeBeam);
                for (int update = 0; update < 30; update++)
                    play.Step([GameAction.Attack]);
                samus.StoreShine();

                // From the jump to the launch: the windup's stop of the charge's sound as it begins, and the spark's
                // own as it launches.
                var activated = new List<AcceptedSound>(On([GameAction.Attack, GameAction.Up, GameAction.Jump]));
                for (int update = 0; samus.State is not ShinesparkState { IsWindingUp: false }; update++)
                {
                    if (update == 60)
                        throw new CheckFailedException($"The spark did not launch; she is in {samus.State.GetType().Name}.");
                    activated.AddRange(On([GameAction.Attack, GameAction.Up, GameAction.Jump]));
                }

                return activated;
            default:
                throw new CheckFailedException($"The capture names an action \"{action}\" the check does not know.");
        }
    }

    /// <summary>A library's queue with sounds 1 to <paramref name="count"/> waiting, queued as the probes queued them.</summary>
    private static SoundLibraryQueue Queued(int count)
    {
        var queue = new SoundLibraryQueue();
        for (int sound = 1; sound <= count; sound++)
            Expect.True(queue.Admit(sound.ToString(System.Globalization.CultureInfo.InvariantCulture), SoundPriority.Low, turnedAway: false).Admitted, "the probe's three sounds are let in");
        return queue;
    }

    /// <summary>
    /// The sound program as the probes answered it: a library's port reports what the game last wrote to it, as it stood
    /// <c>lag</c> updates and one before.
    /// </summary>
    private sealed class Answers(int lag)
    {
        private readonly int[] _written = new int[32];

        /// <summary>Plays the library's turn of <paramref name="frame"/> and says what it wrote to its port: a sound, 0 for nothing asked, or 255 for no write.</summary>
        public string Turn(SoundLibraryQueue queue, int frame)
        {
            int reported = frame > lag ? _written[frame - lag - 1] : 0;
            bool wrote = queue.TakeTurn(reported == 0 ? null : reported.ToString(System.Globalization.CultureInfo.InvariantCulture), out string? asked);
            int port = wrote ? asked is null ? 0 : int.Parse(asked, System.Globalization.CultureInfo.InvariantCulture) : 255;
            _written[frame] = port != 255 ? port : frame > 0 ? _written[frame - 1] : 0;
            return port.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
