namespace Engine.World.Objects;

/// <summary>
/// How an item's collection is heard and how long its message holds: the sound asked for as it is collected, on its
/// channel (none when empty); the music played while its message shows (none when empty); and how many updates the
/// message stays up before it can be dismissed. Each is the item type's data (<see cref="Of"/>), which a mod changes
/// as VARIA's no item fanfare does.
/// </summary>
public readonly record struct ItemAnnouncement(string Sound, string SoundChannel, string Fanfare, int MessageHoldUpdates)
{
    /// <summary>The channel an item's sound is heard on where its type gives none.</summary>
    public const string ObjectsChannel = "objects";

    /// <summary>The item type's own: its sound on its channel, its fanfare and its message's hold.</summary>
    public static ItemAnnouncement Of(ItemType type)
    {
        ArgumentNullException.ThrowIfNull(type);
        return new(type.Sound, type.SoundChannel, type.Fanfare, type.MessageHoldUpdates);
    }
}
