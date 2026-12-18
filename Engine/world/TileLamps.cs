using Engine.Content;
using Godot;

namespace Engine.World;

/// <summary>
/// The light a room's lamps set in its tiles throw about them (#4570): each tile whose kind lights (<see
/// cref="TileDefinition.Lights"/>, an elevator platform's zaps and blinking lamps) casts a glow's light (<see
/// cref="GlowLight"/>) shaped as what its picture's emission map shows now, in that map's colour, following the tile
/// from picture to picture, and dark while its picture shows nothing glowing. Set in rock, a lamp casts from the open
/// nearest it (<see cref="Terrain.OpenNear"/>). Its glow on the tile itself is <see cref="TerrainGlow"/>'s. Its terrain
/// makes it as it enters play lit. Shown while the glows are. Presentation alone: nothing of play reads it.
/// </summary>
public partial class TileLamps : Node2D
{
    /// <summary>How strongly a lamp's light falls about it: as strongly as a glowing thing's own does, at the share every light is given (<see cref="WorldLight.Given"/>).</summary>
    private const float Strength = 2.6f;

    /// <summary>The terrain whose tiles it lights from.</summary>
    public required Terrain Of { get; init; }

    /// <summary>The content its tiles' pictures and their maps are read from.</summary>
    public required ContentLibrary Content { get; init; }

    /// <summary>The light of each tile that lights, by its row and column (<see cref="LightPerPicture"/>).</summary>
    private readonly Dictionary<(int Row, int Column), LightPerPicture> _lamps = [];

    /// <inheritdoc/>
    public override void _Ready()
    {
        FindLamps();
        Of.TilesChanged += FindLamps;
    }

    /// <inheritdoc/>
    public override void _ExitTree() => Of.TilesChanged -= FindLamps;

    /// <summary>Finds the tiles that light as they are now: a patch may set one or take one away.</summary>
    private void FindLamps()
    {
        var lit = Of.TilesThatLight().ToHashSet();
        foreach (((int Row, int Column) at, LightPerPicture lamp) in _lamps)
        {
            if (!lit.Contains(at))
                lamp.Off();
        }

        foreach ((int Row, int Column) at in lit)
        {
            if (!_lamps.ContainsKey(at))
                _lamps[at] = new LightPerPicture(this, GlowLight.Make);
        }
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (GetParent()?.GetParent() is not Room room)
            return;
        bool shown = room.Session.Light.Shows(Look.Lighting);
        float strength = Strength * room.Session.Light.Given;
        int size = Of.TileSize;
        Transform2D canvas = GetGlobalTransform();
        foreach (((int row, int column), LightPerPicture lamp) in _lamps)
        {
            string picture = Of.PictureShownAt(row, column);
            if (!shown || !Of.LightsAt(row, column) || picture.Length == 0 || Content.LoadMapOf(picture, ContentLibrary.EmissionMap) is not { } map)
            {
                lamp.Off();
                continue;
            }

            (ImageTexture shape, Color colour, Vector2 drawn) = GlowLight.ShapeOf(map);
            PointLight2D light = lamp.Of(shape);
            light.Color = colour;
            light.Energy = strength;
            light.Enabled = true;
            // The light stands at the middle of what glows, its shape spread about that middle so that what glows lies
            // where it is drawn (as a glowing thing's does).
            Vector2 source = new Vector2((column + 0.5f) * size, (row + 0.5f) * size) + drawn;
            Vector2 spreadFrom = source - drawn * GlowLight.Reach;
            Vector2 standsAt = Of.HasShadows ? Of.OpenNear(canvas, source, $"the tile {column}, {row}") : source;
            light.Position = standsAt;
            light.Offset = spreadFrom - standsAt;
        }
    }
}
