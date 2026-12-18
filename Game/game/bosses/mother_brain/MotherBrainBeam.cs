using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// Mother Brain's great beam as it is drawn (#4711): a ray from her mouth in the colour of the rainbow it is at, laid
/// over what lies behind it as a deep tint the room shows through. It is a light itself: nothing lights it, and it
/// throws its own light on the room along its length, in its own colour. Presentation alone: nothing of play reads
/// it.
/// </summary>
public partial class MotherBrainBeam : Polygon2D
{
    /// <summary>How far along the beam from her mouth its lamps stand, in pixels.</summary>
    private static readonly float[] LampsAt = [40f, 110f, 190f];

    /// <summary>How strong each of its lamps is, at the full share of light given.</summary>
    private const float LampEnergy = 2.4f;

    /// <summary>
    /// How much of what lies behind it its colour covers: a colour added onto the room was paled by the room's own grey,
    /// and the owner wanted it deeper ("MORE SATURATION", 2026-12-07), but the room still shows through it.
    /// </summary>
    private const float Covers = 0.7f;

    /// <summary>The narrowest a lamp's light is spread, in pixels across, where the beam is no wider than a line.</summary>
    private const float NarrowestLamp = 24f;

    /// <summary>How far past the beam's own width its light is thrown, as a share of that width.</summary>
    private const float Throw = 6f;

    private readonly PointLight2D[] _lamps = new PointLight2D[LampsAt.Length];

    public override void _Ready()
    {
        Visible = false;
        Material = new CanvasItemMaterial
        {
            LightMode = CanvasItemMaterial.LightModeEnum.Unshaded,
        };
        for (int at = 0; at < _lamps.Length; at++)
        {
            var lamp = new PointLight2D { Name = $"Lamp{at}", Texture = LightPictures.Round, Enabled = false };
            GlowLight.Throw(lamp);
            AddChild(lamp);
            _lamps[at] = lamp;
        }
    }

    /// <summary>
    /// Shows it as the ray from <paramref name="mouth"/> between its edges' far ends <paramref name="left"/> and
    /// <paramref name="right"/>, in <paramref name="colour"/>, with the room's light as <paramref name="light"/> has it.
    /// </summary>
    public void Show(Vector2 mouth, Vector2 left, Vector2 right, Color colour, WorldLight light)
    {
        ArgumentNullException.ThrowIfNull(light);
        Visible = true;
        Polygon = [mouth, left, right];
        Color = colour with { A = Covers };
        Vector2 far = (left + right) / 2;
        float reach = (far - mouth).Length();
        Vector2 along = (far - mouth) / reach;
        float widening = (right - left).Length() / reach;
        for (int at = 0; at < _lamps.Length; at++)
        {
            PointLight2D lamp = _lamps[at];
            lamp.Position = mouth + along * LampsAt[at];
            float across = Math.Max(widening * LampsAt[at], NarrowestLamp) * Throw;
            lamp.TextureScale = across / LightPictures.Round.GetWidth();
            lamp.Color = colour;
            lamp.Energy = LampEnergy * light.Given;
            lamp.Enabled = true;
        }
    }

    /// <summary>Shows nothing of it: the beam has stopped, and its light with it.</summary>
    public void Stop()
    {
        Visible = false;
        foreach (PointLight2D lamp in _lamps)
            lamp.Enabled = false;
    }
}
