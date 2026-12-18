namespace Rebirth.Values;

/// <summary>One update of the pause around a message box.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MessagePauseUpdateData
{
    /// <summary>Whether the music plays in it.</summary>
    public bool Music { get; set; }

    /// <summary>How many turns the sounds are given in it.</summary>
    public int SoundTurns { get; set; }

    /// <summary>Whether the room is open in it.</summary>
    public bool OpensRoom { get; set; }
}
