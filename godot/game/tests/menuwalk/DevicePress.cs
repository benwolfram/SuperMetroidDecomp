using Engine.Core;
using Engine.Input;
using Godot;

namespace Game.Tests.MenuWalk;

/// <summary>
/// A key or a controller's button pressed, as the player's devices give it to the game (<see cref="DeviceInputSource"/>):
/// the button itself, as a binding writes it, and the actions it gives as the bindings stand. A key gives the actions
/// Godot's input map binds it to; a controller's button, those whose control it is bound to, and confirm and cancel by
/// the face buttons the menus take on a controller labelled as an Xbox's (<see cref="FaceButtons.MenuButton"/>).
/// </summary>
public static class DevicePress
{
    /// <summary>The update's input with <paramref name="button"/> pressed and held, and the actions it gives.</summary>
    public static GameInput Of(GameSession session, string button)
    {
        GameAction[] actions = [.. Gives(session, button)];
        return new GameInput(actions, actions, [button]);
    }

    /// <summary>The actions <paramref name="button"/> gives in <paramref name="session"/>, as its bindings stand.</summary>
    public static IEnumerable<GameAction> Gives(GameSession session, string button)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentException.ThrowIfNullOrEmpty(button);
        if (button.StartsWith("key:", StringComparison.Ordinal))
        {
            Key key = OS.FindKeycodeFromString(button["key:".Length..]);
            if (key == Key.None)
                throw new ArgumentException($"{button} names no key.", nameof(button));
            var pressed = new InputEventKey { Keycode = key, Pressed = true };
            return session.Definition.AllActions.Where(action => InputMap.HasAction(action.Name) && pressed.IsActionPressed(action.Name));
        }

        return session.Definition.AllActions.Where(action => FaceButtons.MenuButton(action, FaceLabels.Xbox) is { } face
            ? face == button
            : session.Options.ButtonsOf(action.Name).Contains(button));
    }
}
