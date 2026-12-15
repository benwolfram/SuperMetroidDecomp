using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;

namespace Game.Tests.Glitches;

/// <summary>
/// The Super Metroid Redux mod's Item Sounds: an expansion tank collected plays library one's sound 0x22 (the charged
/// Plasma Beam's) in place of the item fanfare, so the room's music plays on and the message box leaves the sounds
/// playing, but for a Missile, Super Missile or Power Bomb tank in a Chozo ball, which keeps the fanfare; and an item
/// that keeps its fanfare still has every sound stopped with it. Nothing of it but the items' and the message box's
/// data.
/// </summary>
public sealed class ReduxItemSoundsChecks
{
    /// <summary>The Morph Ball's room and its place there, in the open.</summary>
    private static readonly Setting Open = new(
        "res://game/rooms/brinstar/morph_ball.tscn", "morph_ball_exposed_morph_ball",
        1360, 640, 1080, 40, Facing.Right, null);

    /// <summary>The first Missile tank's room and its place there, in a Chozo ball, which she bursts first.</summary>
    private static readonly Setting ChozoBall = new(
        "res://game/rooms/brinstar/first_missile.tscn", "first_missile_chozo_missile_tank",
        120, 128, 120, 4, Facing.Left, 124);

    /// <summary>Library one's sound 0x22, which the cartridge gives the charged Plasma Beam with Wave.</summary>
    private const string Short = "samus_charged_plasma";

    /// <summary>
    /// A Missile tank collected with Item Sounds asks for the charged Plasma Beam's sound and no fanfare, leaves the
    /// room's music playing and the sounds uncut; without it, the fanfare plays, the sounds are cut, and no such sound
    /// is asked for.
    /// </summary>
    [Check]
    public void AMissileTankPlaysTheShortSoundInPlaceOfTheFanfare()
    {
        Pickup cartridge = Collect(Open, "items/missile_tank.json", [new ProjectMod("redux")]);
        Pickup redux = Collect(Open, "items/missile_tank.json", [new ProjectMod("redux", "item_sounds")]);
        Expect.True(redux.RoomMusic.Length > 0, "the room's music plays");
        Expect.True(cartridge.Musics.Contains("item_fanfare"), "the fanfare plays without the option");
        Expect.False(cartridge.Sounds.Contains(Short), "no short sound is asked for without the option");
        Expect.True(cartridge.CutSoundsOff, "the box cuts the sounds off without the option");
        Expect.True(redux.Sounds.Contains(Short), "the short sound is asked for with the option");
        Expect.False(redux.Musics.Contains("item_fanfare"), "no fanfare plays with the option");
        Expect.Equal(1, redux.Musics.Count,
            $"the room's music plays on with the option: {string.Join(", ", redux.Musics)}");
        Expect.False(redux.CutSoundsOff, "the box leaves the sounds playing with the option");
    }

    /// <summary>
    /// A Missile tank in a Chozo ball keeps the item fanfare with Item Sounds, as Redux leaves the orgs of $84:E4A1,
    /// $84:E4D3 and $84:E505 out: no short sound is asked for, and the fanfare stops the sounds; without it, the same.
    /// </summary>
    [Check]
    public void AMissileTankInAChozoBallKeepsTheFanfare()
    {
        Pickup cartridge = Collect(ChozoBall, "items/missile_tank.json", [new ProjectMod("redux")]);
        Pickup redux = Collect(ChozoBall, "items/missile_tank.json", [new ProjectMod("redux", "item_sounds")]);
        Expect.True(redux.Musics.Contains("item_fanfare"), "the fanfare plays with the option");
        Expect.False(redux.Sounds.Contains(Short), "no short sound is asked for with the option");
        Expect.True(redux.CutSoundsOff, "the fanfare cuts the sounds off with the option");
        Expect.True(cartridge.Musics.Contains("item_fanfare"), "the fanfare plays without the option");
        Expect.False(cartridge.Sounds.Contains(Short), "no short sound is asked for without the option");
        Expect.True(cartridge.CutSoundsOff, "the box cuts the sounds off without the option");
    }

    /// <summary>
    /// The Morph Ball keeps its fanfare with Item Sounds, and the sounds are still cut as it plays.
    /// </summary>
    [Check]
    public void TheMorphBallKeepsItsFanfareAndStillStopsTheSounds()
    {
        Pickup cartridge = Collect(Open, "items/morph_ball.json", [new ProjectMod("redux")]);
        Pickup redux = Collect(Open, "items/morph_ball.json", [new ProjectMod("redux", "item_sounds")]);
        Expect.True(redux.Musics.Contains("item_fanfare"), "the fanfare plays with the option");
        Expect.False(redux.Sounds.Contains(Short), "no short sound is asked for with the option");
        Expect.True(redux.CutSoundsOff, "the fanfare cuts the sounds off with the option");
        Expect.True(cartridge.Musics.Contains("item_fanfare"), "the fanfare plays without the option");
        Expect.True(cartridge.CutSoundsOff, "the box cuts the sounds off without the option");
    }

    /// <summary>
    /// What collecting <paramref name="typeFile"/>, laid at <paramref name="setting"/>'s place, is with
    /// <paramref name="mods"/>: the sounds asked for and the music played from her walk to it to the message's handing
    /// back, whether the message cut the sounds off, with a button pressed on every other update. She bursts a Chozo
    /// ball with a shot first, and its sounds are left out.
    /// </summary>
    private static Pickup Collect(Setting setting, string typeFile, IReadOnlyList<ProjectMod> mods)
    {
        using var play = new GlitchPlay(
            setting.Room, PixelPosition.FromWhole(setting.LoadX, setting.LoadY), Facing.Left,
            projectMods: mods, tasSync: false);
        GameSession session = play.Session;
        WorldIndex index = session.WorldIndex;
        var items = new Dictionary<string, string>(index.Authored.Items) { [setting.Place] = typeFile };
        session.UseLayout(
            index.Laid(index.Authored.Leads, items, index.Authored.Places, new Dictionary<string, Godot.Vector2I>()));
        play.Restart(PixelPosition.FromWhole(setting.X, play.RestingY(setting.X, setting.FirstRow)), setting.Facing);
        // The room's music, where it has any, has begun by then.
        play.Steps(60);
        // A Chozo ball lies on a ledge as high as her head: she is set in the air level with it, shoots, and lands.
        if (setting.BurstsFrom is { } height)
        {
            play.Restart(PixelPosition.FromWhole(setting.X, height), setting.Facing);
            play.Step(GameAction.Attack);
            play.Steps(60);
        }

        session.Sounds.TakeAccepted();
        var sounds = new HashSet<string>(StringComparer.Ordinal);
        string roomMusic = session.Sounds.Music;
        var musics = new HashSet<string>(StringComparer.Ordinal) { roomMusic };
        GameAction toward = setting.Facing == Facing.Right ? GameAction.Right : GameAction.Left;
        for (int update = 0; session.Mode is not MessageBoxMode; update++)
        {
            if (update > 120)
                throw new CheckFailedException("She did not collect the item in 120 updates.");
            play.Step(setting.BurstsFrom is null ? [toward] : [toward, GameAction.Jump]);
            sounds.UnionWith(session.Sounds.TakeAccepted().Select(sound => sound.Sound));
        }

        MessageBoxMode box = (MessageBoxMode)session.Mode;
        int updates = 0;
        while (session.Mode is not PlayingMode)
        {
            if (++updates > 1000)
                throw new CheckFailedException("The message did not hand back in 1000 updates.");
            play.Step(updates % 2 == 0 ? [GameAction.Jump] : []);
            sounds.UnionWith(session.Sounds.TakeAccepted().Select(sound => sound.Sound));
            musics.Add(session.Sounds.Music);
        }

        return new Pickup(roomMusic, sounds, musics, box.CutSoundsOff);
    }

    /// <summary>
    /// Where an item is laid and collected: the room loaded at (<paramref name="LoadX"/>, <paramref name="LoadY"/>),
    /// the place laid, and where she stands, on the first floor from block row <paramref name="FirstRow"/> down, facing
    /// it; and for an item in a shell, the height in the air she shoots it from first, jumping to it after.
    /// </summary>
    private sealed record Setting(
        string Room, string Place, int LoadX, int LoadY, int X, int FirstRow, Facing Facing, int? BurstsFrom);

    /// <summary>What collecting an item is, as <see cref="Collect"/> measures it, and the room's music before it.</summary>
    private sealed record Pickup(string RoomMusic, HashSet<string> Sounds, HashSet<string> Musics, bool CutSoundsOff);
}
