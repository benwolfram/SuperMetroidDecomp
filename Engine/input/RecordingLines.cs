namespace Engine.Input;

/// <summary>
/// The first line of a recording (<see cref="InputRecording"/>): what the session starts from, the player's files as
/// they stood, each as its text.
/// </summary>
[Rebirth.Json.JsonSerializable]
[Rebirth.Json.JsonLine]
[Rebirth.Shared.NotForMods("A recording of the player's input.")]
public sealed partial class RecordingStart
{
    /// <summary>The form of the recording: 2, <see cref="InputRecording.Form"/>, or the first form, 1.</summary>
    public int Recording { get; set; }

    /// <summary>The game's version that made the recording.</summary>
    public string? Version { get; set; }

    /// <summary>When the recording started, as a round-trip date and time.</summary>
    public string? Started { get; set; }

    /// <summary>The player's files, by their path within the player's folder, each its text; in the form 2.</summary>
    public Dictionary<string, string>? Files { get; set; }

    /// <summary>The mods that change play the session started with, first first; missing in a recording made before they were kept, which is played with none (#4974).</summary>
    public List<Content.RecordedMod>? Mods { get; set; }

    /// <summary>The options file's text, or none; in the first form alone.</summary>
    public string? Options { get; set; }

    /// <summary>The saves, by their names, each its text; in the first form alone.</summary>
    public Dictionary<string, string>? Saves { get; set; }
}

/// <summary>
/// A line of a recording after its first (<see cref="InputRecording"/>), in an update: the actions held in it, the
/// buttons that went down and what of the pointer changed; the size of the picture, as it changes; or a room the player
/// comes into, and by what.
/// </summary>
[Rebirth.Json.JsonSerializable]
[Rebirth.Json.JsonLine]
[Rebirth.Shared.NotForMods("A recording of the player's input.")]
public sealed partial class RecordingLine
{
    /// <summary>The update, counting from 1.</summary>
    public long Update { get; set; }

    /// <summary>The names of the actions held, in order of their names.</summary>
    public List<string>? Held { get; set; }

    /// <summary>The devices' buttons that went down, in the order they went down; with <see cref="Held"/>.</summary>
    public List<string>? Buttons { get; set; }

    /// <summary>
    /// Where the pointer came to stand, in the game's pixels: across and down; with <see cref="Held"/>, in an update it
    /// moved in, and none in one it did not (<see cref="Pointer.Moved"/>).
    /// </summary>
    public List<int>? Pointer { get; set; }

    /// <summary>Whether the pointer was pressed; with <see cref="Held"/>, true in an update it was, none in one it was not.</summary>
    public bool? Press { get; set; }

    /// <summary>Whether the pointer asked to go back; with <see cref="Held"/>, true in an update it did, none in one it did not.</summary>
    public bool? Back { get; set; }

    /// <summary>The steps the pointer's wheel turned; with <see cref="Held"/>, in an update it turned in, none in one it did not.</summary>
    public int? Wheel { get; set; }

    /// <summary>Whether the pointer's press was a tap; with <see cref="Held"/>, true in an update it was, none in one it was not.</summary>
    public bool? Tap { get; set; }

    /// <summary>The way a finger was swiped (<see cref="Input.Swipe"/>); with <see cref="Held"/>, in an update one was, none in one none was.</summary>
    public Swipe? Swipe { get; set; }

    /// <summary>
    /// Where the fingers on a touch screen are (#4814, #4846), each across and down, and its number; with
    /// <see cref="Held"/>, in an update they are not as they were in the update before, and none in one they are.
    /// </summary>
    public List<List<int>>? Touches { get; set; }

    /// <summary>The scene of the room the player came into.</summary>
    public string? Room { get; set; }

    /// <summary>The entry the player came into <see cref="Room"/> by, "" for a place given.</summary>
    public string? Entry { get; set; }

    /// <summary>The size of the picture, in the game's pixels: its width and its height.</summary>
    public List<int>? Screen { get; set; }
}
