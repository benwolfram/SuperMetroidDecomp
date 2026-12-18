using Engine.Core;
using Godot;

namespace Game.Tests;

/// <summary>The game hosted another way: by what plays a recording through it or renders it, or a check that begins it its own way.</summary>
public static class GameHosting
{
    /// <summary>The game as <typeparamref name="T"/> runs it, everything <paramref name="game"/> was given kept.</summary>
    public static T Of<T>(GameDefinition game) where T : SuperMetroid, new()
    {
        ArgumentNullException.ThrowIfNull(game);
        var hosted = new T();
        foreach (Godot.Collections.Dictionary property in game.GetPropertyList())
        {
            var usage = (PropertyUsageFlags)property["usage"].AsInt64();
            if (!usage.HasFlag(PropertyUsageFlags.ScriptVariable) || !usage.HasFlag(PropertyUsageFlags.Storage))
                continue;
            StringName name = property["name"].AsStringName();
            hosted.Set(name, game.Get(name));
        }

        return hosted;
    }
}
