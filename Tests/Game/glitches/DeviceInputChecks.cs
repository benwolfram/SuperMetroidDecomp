using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>The player's keys through every layer of input (#5088): the device, their buttons, the control scheme, and what play and the menus are asked for.</summary>
public sealed class DeviceInputChecks
{
    /// <summary>A key held is held for play and for the menus until it is let go, one tapped between two updates is pressed once, and one Godot lets go of by itself is down no more.</summary>
    [Check]
    public void KeysAreHeldTappedAndLetGo()
    {
        using var play = new GlitchPlay(GlitchRoom.Open("device_input", 16, 16, (_, row) => row == 12), PixelPosition.FromWhole(128, 171), Rebirth.Shared.Facing.Right);
        ControlSchemes schemes = play.Session.Schemes;
        var devices = new DeviceInputSource();
        try
        {
            devices.Watch(play.Session.Options);
            var sampler = new InputSampler(new MappedDevices(devices));
            GameInput Next() => schemes.IntentsOf(sampler.Sample(schemes));
            void Key(Key key, bool pressed)
            {
                var @event = new InputEventKey { Keycode = key, Pressed = pressed };
                Input.ParseInputEvent(@event);
                Input.FlushBufferedEvents();
                devices._Input(@event);
            }

            Key(Godot.Key.Left, pressed: true);
            GameInput first = Next(), second = Next();
            Expect.True(first.WasPressed(GameAction.Left) && first.WasPressed(GameAction.MenuLeft), "the key goes down, for play and for the menus");
            Expect.True(second.IsHeld(GameAction.Left) && !second.WasPressed(GameAction.Left), "it is held yet, and not pressed again");
            Key(Godot.Key.Left, pressed: false);
            Expect.False(Next().IsHeld(GameAction.Left), "let go, it is held no more");

            Key(Godot.Key.X, pressed: true);
            Key(Godot.Key.X, pressed: false);
            GameInput tapped = Next();
            Expect.True(tapped.WasPressed(GameAction.Jump) && tapped.WasPressed(GameAction.Confirm), "a tap between two updates is seen once");
            Expect.False(Next().IsHeld(GameAction.Jump), "and once alone");

            Key(Godot.Key.D, pressed: true);
            GameInput held = Next();
            Expect.True(held.IsHeld(Game.Data.Actions.AngleUp) && held.IsHeld(Game.Data.Actions.MenuPageRight), "the cartridge's R aims up and turns the pause screen's page");
            Input.ParseInputEvent(new InputEventKey { Keycode = Godot.Key.D, Pressed = false });
            Input.FlushBufferedEvents();
            Expect.False(Next().IsHeld(Game.Data.Actions.AngleUp), "a key let go while the window was not in focus, which no event tells of, is down no more");
        }
        finally
        {
            devices.Free();
        }
    }
}
