using Godot;

namespace Game.Tests.MenuWalk;

/// <summary>
/// Godot's map of actions to keys as a walk found it, put back as the walk ends: binding a key in a walk writes it into
/// that map, which is the whole program's, and a later check would otherwise read the walk's keys.
/// </summary>
public sealed class KeptInputMap
{
    private readonly Dictionary<StringName, (float Deadzone, InputEvent[] Events)> _kept = [];

    /// <summary>Keeps the map as it is now.</summary>
    public KeptInputMap()
    {
        foreach (StringName action in InputMap.GetActions())
            _kept[action] = (InputMap.ActionGetDeadzone(action), [.. InputMap.ActionGetEvents(action)]);
    }

    /// <summary>Puts the map back as it was kept: actions added since taken out, and every kept action's keys as they were.</summary>
    public void PutBack()
    {
        foreach (StringName action in InputMap.GetActions())
        {
            if (!_kept.ContainsKey(action))
                InputMap.EraseAction(action);
        }

        foreach ((StringName action, (float deadzone, InputEvent[] events)) in _kept)
        {
            if (!InputMap.HasAction(action))
                InputMap.AddAction(action, deadzone);
            InputMap.ActionSetDeadzone(action, deadzone);
            InputMap.ActionEraseEvents(action);
            foreach (InputEvent @event in events)
                InputMap.ActionAddEvent(action, @event);
        }
    }
}
