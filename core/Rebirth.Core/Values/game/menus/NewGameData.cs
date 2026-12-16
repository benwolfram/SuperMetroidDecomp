namespace Rebirth.Values;

/// <summary>Where a new game begins, once its difficulty is chosen.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class NewGameData
{
    /// <summary>Whether the opening is played first, as on the cartridge.</summary>
    public bool Opening { get; set; } = true;

    /// <summary>The room it begins in, by its file's path, as <c>rooms/ceres/ceres_elevator.room</c>.</summary>
    public string Room { get; set; } = "";

    /// <summary>The way into that room she begins at, by its name there.</summary>
    public string EntryPoint { get; set; } = "";

    /// <summary>
    /// Whether it is saved there before anything of it is played and the map of where it was saved is shown, from which it
    /// is taken up as any game saved there is. The entry point is then one the save map marks. The cartridge's is not: it
    /// is saved as she arrives.
    /// </summary>
    public bool SavedFirst { get; set; }
}
