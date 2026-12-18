namespace Engine.Tests;

/// <summary>Marks a public, parameterless method as one check. The test runner runs every such method.</summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class CheckAttribute : Attribute
{
    /// <summary>
    /// Whether the check plays many cases and asks for each whether this process plays it (<see cref="CheckShard.Takes"/>):
    /// run side by side, every process runs it with its share of the cases, and one that never asks fails.
    /// </summary>
    public bool SplitsCases { get; init; }
}
