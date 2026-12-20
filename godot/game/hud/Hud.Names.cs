using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Core;
using Engine.Shared;
using Engine.World;
using Engine.World.Objects;
using Game.Settings;
using Godot;

namespace Game;

// The names the visor shows with the HUD on it (PlayerSettings.ShowsVisorNames): the area's as she enters one, a
// station's as she enters its room, and a boss's as it shows itself.
public partial class Hud
{
    /// <summary>How many updates a name shows for, powering on and off included, and how many of them it powers off in.</summary>
    private const int NameUpdates = 180, NameOffUpdates = 6;

    // The channel a name's sound plays on, so a new name's cuts the last one's.
    private const string NameChannel = "visor_name";

    // Where a name stands when it cannot at the top: under the countdown's place, and a little further down, clear of the
    // boxes of the strip's items, while they show there (WEAPON OFF).
    private const int NameUnderCountdown = 38, NameUnderItems = NameUnderCountdown + 6;

    // The name shown, how many updates it has shown, the area last named, and the Samus it was named for: a new one has the
    // area she is in named again.
    private VisorName? _name;
    private int _nameUpdates = NameUpdates;
    private string? _namedArea;

    private Player? _namedFor;

    // The sound of the name shown and how loud, until the name reads whole (VisorName.Reads), so it lands with the word
    // rather than with the rules that open before it, or on the black of a door transition. None where the styles name none.
    private (string Sound, float Gain)? _nameSound;

    // The room the visor last saw her in, whether it has named the boss whose fight started there, how many updates in
    // all that boss has shown itself, and its pictures, gathered once.
    private Room? _nameRoom;
    private bool _bossNamed;
    private int _bossShown;
    private (Node Boss, ActorVisual[] Visuals)? _bossVisuals;

    /// <summary>
    /// The name on the visor as it stands this update, as a part for it to light, or none. It <paramref name="shows"/> only while
    /// nothing else is at the top, and waits while it cannot, so a name that comes due then shows once it can. It stands in
    /// <paramref name="top"/>, between her energy and the map, where it fits there, and else under the strip, in
    /// <paramref name="under"/>; centred on <paramref name="middle"/> where it can be. The pause screen refreshes the HUD as
    /// her equipment changes: the name neither moves on nor shows then.
    /// </summary>
    private VisorPart? StepName(GameSession session, Room room, bool steps, bool shows, (int From, int To, int Y)? top, int middle, (int From, int To) under)
    {
        if (!ReferenceEquals(room.Player, _namedFor) || !PlayerSettings.ShowsVisorNames(session.Settings))
            ForgetNames(room.Player);
        bool playing = session.Mode is not PauseScreen;
        VisorPart? part = null;
        if (playing && shows && PlayerSettings.ShowsVisorNames(session.Settings))
        {
            if (steps)
                NameDue(session, room);
            if (_name is { } name && _nameUpdates < NameUpdates)
            {
                VisorCues.BannerPlace? atTop = top is { } edges ? name.Fit(edges.From, edges.To, middle) : null;
                if ((atTop ?? name.Fit(under.From, under.To, middle)) is { } place)
                {
                    Rect2I covers = name.Stand(place, top is not { } at ? NameUnderItems : atTop is null ? NameUnderCountdown : at.Y, atTop is not null);
                    bool moves = VisorOptics.Moves(session.Settings);
                    name.Show(_nameUpdates, moves);
                    int off = _nameUpdates - (NameUpdates - NameOffUpdates);
                    part = new VisorPart(covers, moves ? _nameUpdates / 60f : VisorGlass.LongOn, off < 0 ? -1 : off / 60f);
                }
            }
        }

        if (_name is not null)
            _name.Visible = part is not null;
        if (part is not null && _nameUpdates > 0 && _name!.Reads(_nameUpdates, VisorOptics.Moves(session.Settings)) && _nameSound is { } sound)
        {
            session.Sounds.PlayMade(NameChannel, session.Content.LoadSound(sound.Sound), gain: sound.Gain);
            _nameSound = null;
        }
        return part;
    }

    // Nothing named: the next update names the area she is in.
    private void ForgetNames(Player? samus)
    {
        _name?.QueueFree();
        (_name, _nameUpdates, _namedArea, _nameRoom, _namedFor, _nameSound) = (null, NameUpdates, null, null, samus, null);
    }

    // Shows a name for a while, where one is due (VisorCues.BannerFor): the area's as Samus enters an area, the first she is
    // in included; a station's words with the area's name under it as she enters its room; and a boss's name as it shows
    // itself. Else the name shown moves on.
    private void NameDue(GameSession session, Room room)
    {
        bool entered = !ReferenceEquals(room, _nameRoom);
        if (entered)
            (_nameRoom, _bossNamed, _bossShown, _bossVisuals) = (room, false, 0, null);
        string boss = "";
        // A boss is named once it has risen to fight (Enemy.HasRisenToFight) and shown itself for a moment (VisorCues.BossShows),
        // so Kraid, under the floor as his fight starts, is named as he rises, Ridley as he comes out of the dark, a Torizo once
        // he stands up from his seat, Mother Brain once she rises on her feet, and Phantoon, who has nothing to shoot or touch,
        // as he fades in.
        if (!_bossNamed && room.HasBoss && room.Objects.OfType<BossEncounter>().FirstOrDefault(fight => fight.HasStarted && !fight.IsFinished) is { } started
            && started.GetNodeOrNull(started.Boss) is Enemy { HasRisenToFight: true } risen)
        {
            Collider[] parts = [.. EntityNode.CollidersOf(risen).Where(part => part.Enabled && part.Role is ColliderRole.Hurtbox or ColliderRole.Hitbox)];
            // Its visuals are gathered again if it has changed, or a part has gone.
            if (_bossVisuals is not { } gathered || gathered.Boss != risen || !gathered.Visuals.All(IsInstanceValid))
                _bossVisuals = gathered = (risen, [.. VisualsOf(risen)]);
            if (VisorCues.BossShows(risen.IsHitBy(HitSide.Player), parts.Length > 0,
                    parts.Where(part => part.Role == ColliderRole.Hurtbox).Select(part => part.RoomRect), PicturesShown(room, risen, gathered.Visuals), session.Camera.View))
                _bossShown++;
            if (_bossShown >= VisorCues.BossSeenUpdates)
                (boss, _bossNamed) = (VisorCues.BossWords(risen.Name), true);
        }

        string area = room.Place.Area;
        if (VisorCues.BannerFor(area, _namedArea, entered, entered ? StationWords(room) : "", boss) is { } words
            && session.Text.Has(words.Title) && (words.Under.Length == 0 || session.Text.Has(words.Under)))
        {
            // A boss's name stands for the area's too, so the area's does not follow it.
            _namedArea = area;
            _name?.QueueFree();
            HudStylesData styles = _styles ??= StylesOf(session.Content);
            StationBarLook look = _barLook ??= StationBarLook.Read(session.Content, styles.Station);
            _name = new VisorName(session.Text.Get(words.Title), words.Under.Length > 0 ? session.Text.Get(words.Under) : "", look.Large, look.Figures, new Color(styles.Edge));
            (_visor ?? throw new InvalidOperationException("A name is shown on the visor alone.")).Drawn.AddChild(_name);
            _nameUpdates = 0;
            // A boss's name sounds louder and graver than an area's or a station's.
            (string sound, float gain) = boss.Length > 0 ? (styles.BossNameSound, styles.BossNameSoundGain) : (styles.NameSound, styles.NameSoundGain);
            _nameSound = sound.Length > 0 ? (sound, gain) : null;
        }
        else if (_nameUpdates < NameUpdates)
        {
            _nameUpdates = VisorCues.NameStep(_nameUpdates, entered, NameUpdates);
        }
    }

    // The visuals of an actor and its parts.
    private static IEnumerable<ActorVisual> VisualsOf(Node actor)
    {
        var under = new Stack<Node>([actor]);
        while (under.TryPop(out Node? node))
        {
            foreach (Node child in node.GetChildren())
                under.Push(child);
            if (node is ActorVisual visual)
                yield return visual;
        }
    }

    // Where the pictures of an actor's visuals lie in the room, those shown at least half solid (VisorCues.SeenSolid).
    private static IEnumerable<PixelRect> PicturesShown(Room room, Node actor, ActorVisual[] visuals)
    {
        Transform2D toRoom = room.GetGlobalTransform().AffineInverse();
        foreach (ActorVisual visual in visuals)
        {
            if (!visual.IsVisibleInTree() || visual.ShownPicture is not { } picture || Solidity(visual, actor) < VisorCues.SeenSolid)
                continue;
            Vector2 size = picture.GetSize();
            Rect2 placed = toRoom * visual.GetGlobalTransform() * new Rect2(visual.ShownMiddle - size / 2, size);
            yield return new PixelRect((int)placed.Position.X, (int)placed.Position.Y, (int)Math.Ceiling(placed.Size.X), (int)Math.Ceiling(placed.Size.Y));
        }
    }

    // How solid a visual is shown, its own and its holders' up to the actor: Phantoon fades in as a whole (a group's own opacity).
    private static float Solidity(CanvasItem visual, Node actor)
    {
        float solid = visual.SelfModulate.A;
        for (Node? node = visual; node is not null; node = node == actor ? null : node.GetParent())
        {
            if (node is CanvasItem item)
                solid *= item.Modulate.A * (node != visual && item is CanvasGroup ? item.SelfModulate.A : 1f);
        }

        return solid;
    }

    // The words of the stations in a room, as the visor shows them over the area's name, or none (VisorCues.StationWords).
    private static string StationWords(Room room)
    {
        Station[] stations = [.. room.Objects.OfType<Station>()];
        bool Does(Station.Does kind) => stations.Any(station => station.Kind == kind);
        bool Refills(bool energy) => stations.Any(station => station.Kind == Station.Does.Refills
            && station.Values.Refills.Contains(Inventory.Energy) == energy);
        return VisorCues.StationWords(Does(Station.Does.Saves), Does(Station.Does.RevealsMap), Refills(true), Refills(false));
    }
}
