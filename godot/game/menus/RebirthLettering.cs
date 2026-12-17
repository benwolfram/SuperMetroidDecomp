using Engine.Shared;
using Engine.Ui;
using Godot;

namespace Game.Menus;

/// <summary>
/// The word REBIRTH under the title's logo: the project's own lettering, not the cartridge's, drawn in the logo's own
/// colours so that the logo's steps of colours fade it as they fade the logo. It answers for the logo's picture, which
/// is how a change of colours written for the logo is shown on it.
/// </summary>
public sealed partial class RebirthLettering : Sprite2D, IRecoloured
{
    /// <summary>The lettering, in the colours the logo's picture has them.</summary>
    private static readonly Texture2D Lettering = GD.Load<Texture2D>("res://game/menus/rebirth.png");

    /// <summary>Where its top-left corner lies from the logo's: it overlaps the foot of METROID's depth, drawn over it.</summary>
    public static readonly Vector2I FromLogo = new(20, 59);

    private string _logoPicture = "";
    private Recolouring? _recolouring;

    /// <summary>The lettering for the logo whose picture is <paramref name="logoPicture"/>, its top-left corner at <paramref name="logoCorner"/>; unseen until its turn.</summary>
    public static RebirthLettering Of(string logoPicture, Vector2I logoCorner)
    {
        ArgumentException.ThrowIfNullOrEmpty(logoPicture);
        return new RebirthLettering
        {
            _logoPicture = logoPicture,
            Name = "Rebirth",
            Texture = Lettering,
            Centered = false,
            Position = logoCorner + FromLogo,
            Visible = false,
        };
    }

    /// <inheritdoc/>
    public void Recolour(string source, IReadOnlyList<ColourSwap> swaps) => (_recolouring ??= new Recolouring(this)).Recolour(source, swaps);

    /// <inheritdoc/>
    public bool ShowsPicturesIn(string place) => Recolouring.LiesIn(_logoPicture, place);
}
