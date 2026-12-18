using Godot;

namespace Engine.World;

/// <summary>
/// One thing a <see cref="Relay"/> does on hearing a word: it puts a terrain patch in place.
/// </summary>
[Tool]
[GlobalClass]
public partial class RelayRule : Resource
{
    /// <summary>The word that sets this off.</summary>
    [Export]
    public string Hears { get; set; } = "";

    /// <summary>The terrain patch put in place, by name; empty for none.</summary>
    [Export]
    public string AppliesPatch { get; set; } = "";
}
