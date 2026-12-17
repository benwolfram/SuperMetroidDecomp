using Engine.Input;
using Engine.Tests.Core;

namespace Engine.Tests.Input;

/// <summary>Checks that each update's sample says what is down and what is newly pressed.</summary>
public sealed class InputSamplerChecks
{
    private static readonly string Jump = GameAction.Jump.Name, Left = GameAction.Left.Name, Attack = GameAction.Attack.Name;

    [Check]
    public void AnInputIsNewlyPressedOnlyOnTheUpdateItGoesDown()
    {
        using var game = new StandInGame();
        ControlSchemes schemes = game.Session.Schemes;
        var sampler = new InputSampler(new ScriptedInputSource([GameAction.Jump], [GameAction.Jump], [], [GameAction.Jump]));

        InputSample first = sampler.Sample(schemes);
        Expect.True(first.Down.Contains(Jump));
        Expect.True(first.Pressed.Contains(Jump));

        InputSample second = sampler.Sample(schemes);
        Expect.True(second.Down.Contains(Jump));
        Expect.False(second.Pressed.Contains(Jump));

        InputSample third = sampler.Sample(schemes);
        Expect.False(third.Down.Contains(Jump));
        Expect.False(third.Pressed.Contains(Jump));
        Expect.True(sampler.Sample(schemes).Pressed.Contains(Jump));
    }

    [Check]
    public void InputsAreReadIndependently()
    {
        using var game = new StandInGame();
        var sampler = new InputSampler(new ScriptedInputSource([GameAction.Left], [GameAction.Left, GameAction.Attack]));
        sampler.Sample(game.Session.Schemes);
        InputSample second = sampler.Sample(game.Session.Schemes);
        Expect.True(second.Down.Contains(Left));
        Expect.False(second.Pressed.Contains(Left));
        Expect.True(second.Pressed.Contains(Attack));

        GameInput wanted = game.Session.Schemes.IntentsOf(second);
        Expect.True(wanted.IsHeld(GameAction.Left) && !wanted.WasPressed(GameAction.Left), "an input held is its intent held");
        Expect.True(wanted.WasPressed(GameAction.Attack), "and one pressed, pressed");
        Expect.True(wanted.Answers(GameAction.Jump) && !wanted.IsHeld(GameAction.Jump), "one let go is answered, and not held");
    }
}
