namespace Engine.World.Objects;

/// <summary>A thing in a room that works for the player a while, for what shows how far along it is to look at.</summary>
public interface IShowsWork
{
    /// <summary>How far along its work is, from nought to one, which it is on the update it finishes; none while it does no work.</summary>
    float? WorkDone { get; }

    /// <summary>The message that says its work is done, by name; empty for none.</summary>
    string DoneMessage { get; }
}
