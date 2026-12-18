using Engine.Core;
using Godot;

namespace Game.Tests;

/// <summary>
/// The project's game definition as its file has it, loaded once for the whole check process and kept, for every
/// check and play that begins from it. Its root is a resource with a C# script: one let go is still found by Godot's
/// loader by its path, and one found after the collector took its managed half and before its finalizer ran leaves
/// the finalizer a released handle, which ends the process ("gchandle.is_released"). The glitch checks' plays, each
/// loading it afresh, did so between two plays.
/// </summary>
internal static class ProjectDefinition
{
    /// <summary>The path of the definition's file.</summary>
    public const string Path = "res://game/game_definition.tres";

    /// <summary>The definition, loaded on first use and kept.</summary>
    public static GameDefinition Loaded { get; } = ResourceLoader.Load<GameDefinition>(Path)
        ?? throw new InvalidOperationException($"There is no game definition at \"{Path}\".");
}
