using Engine.Actors;
using Engine.Actors.Components;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// An enemy a power bomb has killed, crumbling to dust where it died (#4320), as the corpses the baby Metroid has
/// drained do, but faster: each of its pictures as it showed them as it died comes apart a row at a time from the bottom
/// up (<see cref="RowCrumble"/>), dust falling from it as its rows reach the ground. The death the cartridge plays for
/// it is not seen while it crumbles; what the death does in play (its drop, its place, what comes back in its stead)
/// goes on as ever. It is no part of the room's play: it lies among the room's nodes only to be drawn with them, and
/// goes once nothing of it is left or the room is left. With effects in depth switched off
/// (<see cref="Look.InDepth"/>) it shows nothing and the death shows as the cartridge's. Presentation alone.
/// </summary>
public partial class DustCrumble : Node2D
{
    /// <summary>
    /// How many of the crumbling's steps it plays every two updates: half as fast as it once did (#4609), still faster
    /// than a drained corpse's one an update, which keeps its own.
    /// </summary>
    private const int StepsPerTwoUpdates = 3;

    /// <summary>One of the enemy's pictures as it showed it, and how it comes apart.</summary>
    private sealed record Piece(ActorVisual Shown, RowCrumble Crumble, CpuParticles2D Dust);

    private readonly List<Piece> _pieces = [];
    private Room? _room;
    private Remains? _remains;
    private long _steppedTo;

    /// <summary>
    /// Starts <paramref name="enemy"/>, which a power bomb has just killed, crumbling where it died, in the room it died
    /// in; its death's remains, if it left any, are not seen while it crumbles. Shows nothing with effects in depth
    /// switched off, or for an enemy that showed nothing as it died.
    /// </summary>
    public static void Begin(Enemy enemy)
    {
        ArgumentNullException.ThrowIfNull(enemy);
        if (enemy.GetParent() is not Room room || !room.Session.Light.Shows(Look.InDepth))
            return;
        var crumble = new DustCrumble { Name = "DustCrumble", _room = room, _remains = enemy.LeftRemains, _steppedTo = room.Session.Clock.Updates };
        foreach (ActorVisual visual in enemy.Visuals)
        {
            if (visual.ShownPicture is not { } picture || !visual.IsVisibleInTree() || picture.GetHeight() < 2)
                continue;

            // The picture as it was shown, where it was shown, at the depth it was drawn at, in its colours.
            var shown = new ActorVisual
            {
                Position = room.ToLocal(visual.GlobalPosition), Material = visual.Material,
                Modulate = visual.Modulate, ZIndex = visual.ZAsRelative ? enemy.ZIndex + visual.ZIndex : visual.ZIndex, ZAsRelative = false,
            };
            crumble.AddChild(shown);
            shown.Bind(room.Content);
            shown.Show(visual.Picture);
            shown.PictureOffset = visual.ShownOffset;
            shown.Mirror(visual.ShownMirrored);

            // Its dust falls from the foot of what is drawn of it.
            Vector2 size = picture.GetSize();
            float middle = visual.ShownOffset.X + size.X / 2;
            var dust = new CpuParticles2D
            {
                Name = "Dust", Emitting = false, OneShot = false, Amount = 24, Lifetime = 0.6, Explosiveness = 0,
                UseFixedSeed = true, Seed = EffectNoise.Chance.Randi(),
                EmissionShape = CpuParticles2D.EmissionShapeEnum.Rectangle, EmissionRectExtents = new Vector2(size.X * 0.35f, 1),
                Position = new Vector2(visual.ShownMirrored ? -middle : middle, visual.ShownOffset.Y + size.Y * 0.8f),
                Direction = new Vector2(0, -1), Spread = 70, Gravity = new Vector2(0, 160), InitialVelocityMin = 8, InitialVelocityMax = 26,
                ScaleAmountMin = 1, ScaleAmountMax = 2, Color = new Color(0.62f, 0.55f, 0.48f),
                ColorRamp = new Gradient { Colors = [new Color(0.75f, 0.68f, 0.6f, 0.9f), new Color(0.45f, 0.4f, 0.36f, 0)] },
                ZIndex = shown.ZIndex + 1, ZAsRelative = false,
            };
            shown.AddChild(dust);
            crumble._pieces.Add(new Piece(shown, new RowCrumble((int)size.Y), dust));
        }

        if (crumble._pieces.Count == 0)
        {
            crumble.Free();
            return;
        }

        room.AddChild(crumble);
    }

    /// <summary>Whether it keeps <paramref name="remains"/> from being seen: the remains of the enemy crumbling.</summary>
    public bool Hides(Remains remains) => ReferenceEquals(_remains, remains) && IsShowing;

    /// <summary>Whether it shows now: with effects in depth switched on.</summary>
    private bool IsShowing => _room is { } room && IsInstanceValid(room) && room.Session.Light.Shows(Look.InDepth);

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (_room is not { } room || !IsInstanceValid(room))
            return;
        bool showing = IsShowing;
        Visible = showing;

        // The death the cartridge plays is not seen while it crumbles; switched back to the cartridge's look, it is.
        if (_remains is { } remains && IsInstanceValid(remains))
        {
            foreach (ActorVisual death in remains.GetChildren().OfType<ActorVisual>())
                death.Modulate = showing ? new Color(1, 1, 1, 0) : Colors.White;
        }

        // It crumbles by the room's updates, however many have passed since it was last drawn.
        long now = room.Session.Clock.Updates;
        for (; _steppedTo < now; _steppedTo++)
        {
            foreach (Piece piece in _pieces.Where(piece => !piece.Crumble.IsOver))
            {
                // The update's share of the steps: those of the two updates' whole that fall to it.
                long steps = (_steppedTo + 1) * StepsPerTwoUpdates / 2 - _steppedTo * StepsPerTwoUpdates / 2;
                for (int step = 0; step < steps && !piece.Crumble.IsOver; step++)
                    piece.Crumble.Step(() => { });
                piece.Shown.ShowRows(piece.Crumble.Rows);
                piece.Dust.Emitting = !piece.Crumble.IsOver;
                if (piece.Crumble.IsOver)
                    piece.Shown.Show("");
            }
        }

        // Gone once nothing of it is left, and the death it keeps from being seen is over: shown again, a death that
        // outlasted it would burst late.
        if (_pieces.All(piece => piece.Crumble.IsOver) && (_remains is null || !IsInstanceValid(_remains) || !_remains.IsInsideTree()))
            QueueFree();
    }
}
