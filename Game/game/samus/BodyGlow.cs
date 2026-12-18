using Engine.Actors.Components;
using Engine.World;
using Godot;

namespace Game;

/// <summary>
/// The light Samus's body gives off while it glows (the experiment of #3999): with the speed booster, the screw attack, a
/// pseudo screw attack, a shinespark or a crystal flash, a light from her middle in the colour her colouring gives her then
/// (<see cref="SamusColours.Tint"/>), the booster's blue, the pseudo screw attack's pulse, the spark's yellow or the
/// crystal flash's bubble, so it changes with her colouring update by update. It casts the terrain's shadows and shows
/// in the room's air about her, a glow round her. Through a shinespark, a crystal flash and the screw attack's spin (<see cref="Samus.BodyShines"/>)
/// her body shines as a lamp does too: shown at its own colours, the room's dark undone for it and no other light
/// falling on it, so the flash's colours are seen as they are, bright and unclipped, every shade of them kept; and its
/// light is stronger and reaches farther. Presentation alone: nothing of play reads it.
/// </summary>
public partial class BodyGlow : Node2D
{
    /// <summary>
    /// How strongly her body's light falls about her, and how far it reaches: more of both while her body shines, and most
    /// through a crystal flash, the brightest of them.
    /// </summary>
    private const float Strength = 1.5f, ShiningStrength = 3f, FlashStrength = 12f, Reach = 0.7f, ShiningReach = 1.8f, FlashReach = 3.2f;

    /// <summary>The pink of a crystal flash's bubble at its most coloured (its shade ffcece), for its light.</summary>
    private static readonly Color FlashPink = Color.Color8(0xff, 0xce, 0xce);

    /// <summary>The Samus whose body it is.</summary>
    internal Samus? Of { get; set; }

    private readonly PointLight2D _light = new()
    {
        Name = "Light", Texture = LightPictures.Round, TextureScale = Reach, Energy = Strength, Height = 40, Enabled = false,
        ShadowEnabled = true, ShadowFilter = Light2D.ShadowFilterEnum.Pcf13, ShadowFilterSmooth = 4, ShadowItemCullMask = 1 | BlocksLight.Mask,
    };

    public BodyGlow()
    {
        AirLight.ShowIn(_light);
        AddChild(_light);
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        // Out of a room, unseen, or not glowing, she gives off nothing.
        if (Of is not { } samus || samus.GetParent() is not Room room)
        {
            _light.Enabled = false;
            return;
        }

        // Shining, her body is shown at its own colours: the room's dark undone for it, and no other light on it. With
        // glows switched off, it neither shines nor gives off light.
        bool glows = room.Session.Light.Shows(Look.Lighting);
        bool shines = samus.BodyShines && samus.Visible && glows;
        var figure = samus.GetNode<Node2D>("Visual");
        float shining = room.Session.Light.Shining.R;
        figure.Modulate = shines ? new Color(shining, shining, shining) : Colors.White;
        samus.GetNode<Engine.Actors.Components.ActorVisual>("Visual/Picture").GivesOwnLightBy(this, shines);

        // A step of her glow that shows her suit as it is gives off nothing: the pulse's light comes and goes with it.
        if (!glows || !samus.Visible || samus.BodyGlowShade is not { } shade || samus.Colours.Tint(shade) is not { } tint)
        {
            _light.Enabled = false;
            return;
        }

        bool flash = samus.State is CrystalFlashState;
        // A crystal flash's light is its bubble's pink at its strongest: the mean of its pale pinks is near white, and lit
        // only grey on the dark rock about her (the owner's, 2026-11-30: it did not look to throw light).
        _light.Color = flash ? new Color(tint.R, tint.G, tint.B).Lerp(FlashPink, 0.85f) : tint;
        // At the share every light is given (#4673).
        _light.Energy = (flash ? FlashStrength : shines ? ShiningStrength : Strength) * room.Session.Light.Given;
        _light.TextureScale = flash ? FlashReach : shines ? ShiningReach : Reach;
        _light.Enabled = true;
        Engine.Shared.PixelRect body = samus.BodyRect;
        GlobalPosition = room.ToGlobal(new Vector2(body.Left + body.Width / 2f, body.Top + body.Height / 2f));
    }
}
