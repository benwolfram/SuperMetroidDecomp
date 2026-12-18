using Engine.Actors.Components;
using Godot;

namespace Game.Effects;

/// <summary>
/// The Chainsaw's shot spinning like a thrown shuriken (#4621, the owner's ask; the Godot game's own look): it turns
/// the shot's picture about the picture's own middle, a whole turn every <see cref="TurnSeconds"/> seconds. A child of
/// the shot's scene; presentation alone, nothing of play reads it.
/// </summary>
public partial class ChainsawSpin : Node
{
    /// <summary>How long one whole turn takes, in seconds.</summary>
    private const float TurnSeconds = 0.25f;

    private float _turned;

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        // The shot's picture is made as the shot is launched, beside this node.
        if (GetParent().GetNodeOrNull<ActorVisual>("Visual") is not { } picture)
            return;
        _turned = Mathf.Wrap(_turned + (float)delta * Mathf.Tau / TurnSeconds, 0f, Mathf.Tau);

        // Turned about its middle: the picture's origin goes round that middle as the picture turns.
        Vector2 middle = picture.ShownMiddle;
        picture.Rotation = _turned;
        picture.Position = middle - middle.Rotated(_turned);
    }
}
