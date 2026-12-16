using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// Water dripping from a ceiling, in place of the drips the cartridge draws there as blocks (#4389: the owner asked for
/// them gone and a dripping water effect in their place). Of the places the drips hung (<see cref="DripsFile"/>, written
/// by the asset extractor beside the room's layout: the ceiling's tile edge each hung from) every other one drips, the
/// first, the third and on, each at its own pace: the owner asked for half the drops, fewer and not slower
/// (2026-12-03). There a bead of water swells, lets go and falls, faster as it falls, and splashes where it comes down
/// on solid ground: a few droplets thrown up and out that fall back. A drip that hangs within rock falls clear of it
/// first. The beads are lit by the room's lights, her visor's too, like anything in the
/// room. How long each bead takes to swell is drawn from a generator of the effect's own, never the game's random
/// number. With effects in depth switched off (<see cref="Engine.World.Look.InDepth"/>) no water drips, and the
/// cartridge's drip blocks, which the file lists too, are drawn where they hung (#4641). Presentation alone: nothing of
/// play reads it.
/// </summary>
public partial class DrippingWater : Node2D
{
    /// <summary>One place a drip hangs: where, the bead swelling there and how long it takes, and its falling drop.</summary>
    private sealed class Drip
    {
        public Vector2 From;
        public float Swelling, SwellsFor;
        public Vector2? Falling;
        public float Speed;
        public bool Cleared;
    }

    /// <summary>One droplet of a splash: where it is, how it moves, and how long it has left.</summary>
    private struct Droplet
    {
        public Vector2 At;
        public Vector2 Moving;
        public float Left;
    }

    /// <summary>The data file of the places the drips hang, in the room's pixels: the asset extractor's, beside the layout.</summary>
    [Export]
    public string DripsFile { get; set; } = "";

    /// <summary>How long a bead takes to swell before it lets go, at least and at most, in seconds.</summary>
    private const float SwellLeast = 1.2f, SwellMost = 4.5f;

    /// <summary>How fast a drop falls faster, in pixels a second each second, and the fastest it falls.</summary>
    private const float Gravity = 520, Fastest = 420;

    /// <summary>The largest a bead swells to, across, in pixels, and how long a falling drop's streak grows at most.</summary>
    private const float BeadMost = 2.2f, StreakMost = 5;

    /// <summary>How droplets fall back, in pixels a second each second, and how long one lasts at most, in seconds.</summary>
    private const float DropletFall = 420, DropletLife = 0.3f;

    private static readonly Color Water = new(0.74f, 0.9f, 1f, 0.85f);

    private Random? _chance;

    /// <summary>The chance it goes by, its own from the first time it is asked.</summary>
    private Random Chance => _chance ??= EffectNoise.OwnChance();
    private readonly List<Drip> _drips = [];
    private readonly List<Droplet> _droplets = [];
    private readonly List<(Vector2 At, Texture2D Picture)> _blocks = [];
    private Room? _room;

    /// <summary>Lit as the room's things are, by every light, her visor's too.</summary>
    public DrippingWater() => LightMask = BehindFront.Lit;

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (_room is null)
            Begin();
        Room room = _room ?? throw new InvalidOperationException($"The dripping water \"{Name}\" is in no room.");
        float seconds = (float)delta;
        foreach (Drip drip in _drips)
            Step(room, drip, seconds);
        for (int i = _droplets.Count - 1; i >= 0; i--)
        {
            Droplet droplet = _droplets[i];
            droplet.Left -= seconds;
            droplet.Moving.Y += DropletFall * seconds;
            droplet.At += droplet.Moving * seconds;
            if (droplet.Left <= 0)
                _droplets.RemoveAt(i);
            else
                _droplets[i] = droplet;
        }

        QueueRedraw();
    }

    /// <summary>Finds its room and reads where the drips hang, each bead part swollen.</summary>
    /// <exception cref="InvalidOperationException">It is in no room, or is given no drips file.</exception>
    private void Begin()
    {
        for (Node? node = GetParent(); node is not null; node = node.GetParent())
        {
            if (node is Room room)
            {
                _room = room;
                break;
            }
        }

        Room found = _room ?? throw new InvalidOperationException($"The dripping water \"{Name}\" is in no room.");
        if (DripsFile.Length == 0)
            throw new InvalidOperationException($"The dripping water \"{Name}\" is given no file of where its drips hang.");
        var drips = new DripsData();
        found.Content.ReadData(DripsFile, drips.Deserialize);
        foreach (DripBlockData block in drips.Blocks)
            _blocks.Add((new Vector2(block.X, block.Y), found.Content.LoadTexture(block.Picture)));

        List<List<int>> places = drips.Drips;
        for (int index = 0; index < places.Count; index += 2)
        {
            List<int> place = places[index];
            float swellsFor = Between(SwellLeast, SwellMost);
            _drips.Add(new Drip { From = new Vector2(place[0], place[1]), SwellsFor = swellsFor, Swelling = Between(0, swellsFor) });
        }
    }

    /// <summary>Swells a drip's bead, lets it go once swollen, and moves its drop down until it splashes.</summary>
    private void Step(Room room, Drip drip, float seconds)
    {
        if (drip.Falling is not { } at)
        {
            drip.Swelling += seconds;
            if (drip.Swelling < drip.SwellsFor)
                return;
            (drip.Falling, drip.Speed, drip.Cleared) = (drip.From, 0, false);
            (drip.Swelling, drip.SwellsFor) = (0, Between(SwellLeast, SwellMost));
            return;
        }

        drip.Speed = Math.Min(Fastest, drip.Speed + Gravity * seconds);
        Vector2 next = at + new Vector2(0, drip.Speed * seconds);
        Terrain terrain = room.Terrain;
        if (next.Y >= terrain.HeightInPixels)
        {
            drip.Falling = null;
            return;
        }

        // A drip hanging within rock falls clear of it before it can come down on anything.
        for (float y = at.Y + 1; y <= next.Y; y++)
        {
            bool solid = IsSolidAt(terrain, new Vector2(at.X, y));
            if (!solid)
            {
                drip.Cleared = true;
                continue;
            }

            if (!drip.Cleared)
                continue;
            Splash(new Vector2(at.X, (float)Math.Floor(y)));
            drip.Falling = null;
            return;
        }

        drip.Falling = next;
    }

    /// <summary>Whether the terrain is solid at a point in the room's pixels.</summary>
    private static bool IsSolidAt(Terrain terrain, Vector2 at)
    {
        int x = (int)Math.Floor(at.X), y = (int)Math.Floor(at.Y);
        return x >= 0 && y >= 0 && x < terrain.WidthInPixels && y < terrain.HeightInPixels
            && terrain.IsSolidIn(new PixelRect(x, y, 1, 1), SlopeTreatment.Climb);
    }

    /// <summary>A splash where a drop came down: a few droplets thrown up and out.</summary>
    private void Splash(Vector2 at)
    {
        int count = 2 + Chance.Next(2);
        for (int i = 0; i < count; i++)
        {
            _droplets.Add(new Droplet
            {
                At = at,
                Moving = new Vector2(Between(-45, 45), -Between(40, 90)),
                Left = Between(DropletLife * 0.5f, DropletLife),
            });
        }
    }

    private float Between(float least, float most) => least + (float)Chance.NextDouble() * (most - least);

    /// <inheritdoc/>
    public override void _Draw()
    {
        if (_room?.Session.Light.Shows(Engine.World.Look.InDepth) == false)
        {
            foreach ((Vector2 at, Texture2D picture) in _blocks)
                DrawTexture(picture, at);
            return;
        }

        foreach (Drip drip in _drips)
        {
            if (drip.Falling is { } at)
            {
                // A falling drop draws out into a streak as it gathers speed.
                float streak = Math.Max(1, StreakMost * drip.Speed / Fastest);
                DrawRect(new Rect2(at.X, at.Y - streak, 1, streak), Water);
                continue;
            }

            // The bead swells under where the drip hangs.
            float bead = BeadMost * drip.Swelling / drip.SwellsFor;
            if (bead >= 0.5f)
                DrawRect(new Rect2(drip.From.X + 0.5f - bead / 2, drip.From.Y, bead, bead), Water);
        }

        foreach (Droplet droplet in _droplets)
            DrawRect(new Rect2(droplet.At - new Vector2(0.25f, 0.25f), new Vector2(0.5f, 0.5f)), Water with { A = Water.A * Math.Clamp(droplet.Left / DropletLife, 0, 1) });
    }
}
