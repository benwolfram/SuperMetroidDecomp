using Engine.Content;
using Engine.Shared;

namespace Engine.World;

/// <summary>
/// A kind of liquid: how it slows what moves in it, the ongoing damage it does, which equipment cancels each, and how
/// it looks.
/// </summary>
/// <remarks>
/// <code>
/// { "name": "lava", "speed_times": 1, "speed_over": 2, "slowing_cancelled_by": ["gravity suit"],
///   "damage_hundredths": 50, "damage_cancelled_by": ["gravity suit"],
///   "surface": { "steps": [ { "picture": "liquids/{graphics}/lava_surface_0.png", "updates": 13 } ], "loops_to": 0 },
///   "body": { "steps": [ { "picture": "liquids/{graphics}/lava_body_0.png", "updates": 13 } ], "loops_to": 0 },
///   "blend": "add", "drift": 0 }
/// </code>
/// "surface" is the timeline of the strip drawn along its surface, whose offset says how far above the surface the
/// strip's picture starts, and "body" that of the picture tiled under the strip to the bottom of the view; both are needed to draw it, and a liquid with neither is not drawn. "blend" says
/// how they are drawn over the room, as an overlay's does. "drift" is how far they move across each update in a
/// room whose liquid drifts.
/// </remarks>
public sealed class LiquidType
{
    /// <summary>The liquid's name, which is also the name of its ongoing damage.</summary>
    public string Name { get; private init; } = "";

    /// <summary>Movement in the liquid is at this many…</summary>
    public int SpeedTimes { get; private init; } = 1;

    /// <summary>…over this many of the usual speed.</summary>
    public int SpeedOver { get; private init; } = 1;

    /// <summary>The equipment that lets its owner move in the liquid as in air.</summary>
    public IReadOnlyList<string> SlowingCancelledBy { get; private init; } = [];

    /// <summary>The ongoing damage it does each update, in hundredths of a point.</summary>
    public int DamageHundredths { get; private init; }

    /// <summary>The equipment that protects its owner from that damage.</summary>
    public IReadOnlyList<string> DamageCancelledBy { get; private init; } = [];

    /// <summary>The timeline of the strip drawn along its surface; null for a liquid that is not drawn.</summary>
    public FrameTimeline? Surface { get; private init; }

    /// <summary>The timeline of the picture tiled under the strip; null for a liquid that is not drawn.</summary>
    public FrameTimeline? Body { get; private init; }

    /// <summary>How its pictures are drawn over the room.</summary>
    public Godot.CanvasItemMaterial.BlendModeEnum Blend { get; private init; } = Godot.CanvasItemMaterial.BlendModeEnum.Mix;

    /// <summary>How far its pictures move across each update, where the room's liquid drifts.</summary>
    public Pixels Drift { get; private init; }

    /// <summary>The effect left where something crosses its surface, by the data file of its timeline; empty for none.</summary>
    public string SplashEffect { get; private init; } = "";

    /// <summary>The sound of something going under its surface, by name; empty for none.</summary>
    public string SplashSound { get; private init; } = "";

    /// <summary>The sound of something coming out through its surface, by name; empty for none.</summary>
    public string SplashOutSound { get; private init; } = "";

    /// <summary>Reads a liquid type from its data file.</summary>
    /// <summary>The kind of liquid the data file at <paramref name="path"/> writes.</summary>
    /// <exception cref="ContentException">The file cannot be read, or its values cannot make one.</exception>
    public static LiquidType Read(ContentLibrary content, string path)
    {
        ArgumentNullException.ThrowIfNull(content);
        var data = new LiquidTypeData();
        content.ReadData(path, data.Deserialize);
        return ContentLibrary.Made(path, () => From(data));
    }

    /// <summary>The kind of liquid <paramref name="data"/> writes.</summary>
    /// <exception cref="InvalidDataException">It gives one of a surface and a body, or a share of speed or a damage that makes no sense.</exception>
    public static LiquidType From(LiquidTypeData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        var type = new LiquidType
        {
            Name = data.Name,
            SpeedTimes = data.SpeedTimes ?? 1,
            SpeedOver = data.SpeedOver ?? 1,
            SlowingCancelledBy = data.SlowingCancelledBy ?? [],
            DamageHundredths = data.DamageHundredths ?? 0,
            DamageCancelledBy = data.DamageCancelledBy ?? [],
            Surface = data.Surface is { } surface ? FrameTimeline.From(surface) : null,
            Body = data.Body is { } body ? FrameTimeline.From(body) : null,
            Blend = OverlayEffect.BlendOf(data.Blend ?? OverlayBlend.Mix),
            Drift = data.Drift ?? Pixels.Zero,
            SplashEffect = data.Splash ?? "",
            SplashSound = data.SplashSound ?? "",
            SplashOutSound = data.SplashOutSound ?? "",
        };
        if ((type.Surface is null) != (type.Body is null))
            throw new InvalidDataException($"The liquid {data.Name} gives one of a surface and a body, and a liquid is drawn with both or neither.");
        if (type.SpeedOver <= 0 || type.SpeedTimes < 0 || type.DamageHundredths < 0)
            throw new InvalidDataException($"The liquid {data.Name} gives a speed share or a damage that is not a sensible number.");
        return type;
    }
}
