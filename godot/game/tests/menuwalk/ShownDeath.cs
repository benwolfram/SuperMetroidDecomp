using Engine.Actors.Components;
using Engine.Ui;
using Godot;

namespace Game.Tests.MenuWalk;

/// <summary>
/// What Samus's death shows, read from what it draws, as the player sees it: how far everything but her is covered, 0
/// not at all to 1 wholly; the colour it is covered in; and whether she is shown over that cover.
/// </summary>
public sealed record ShownDeath(float Covering, Color Cover, bool SamusShown)
{
    /// <summary>Reads what <paramref name="death"/> shows.</summary>
    public static ShownDeath Of(DeathMode death)
    {
        ScreenFade cover = death.GetNode<ScreenFade>("Cover");
        ActorVisual figure = death.GetNode<ActorVisual>("Samus/Figure");
        return new ShownDeath(cover.Covering, cover.Colour, figure.IsVisibleInTree() && figure.Picture.Length > 0);
    }

    /// <summary>Whether everything but her is wholly covered in black.</summary>
    public bool Black => Covering == 1f && Cover.R == 0f && Cover.G == 0f && Cover.B == 0f;

    /// <summary>Whether everything but her is wholly covered in a colour lighter than black: the whiteout.</summary>
    public bool Whitened => Covering == 1f && Cover.V > 0f;
}
