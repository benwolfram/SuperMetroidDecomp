namespace Engine.World.Objects;

/// <summary>
/// How an item's collection is heard and how long its message holds: the sound asked for as it is collected, on its
/// channel (none when empty); the music played while its message shows (none when empty); and how many updates the
/// message stays up before it can be dismissed. The game says which (<see cref="Engine.Core.GameDefinition.AnnouncesItem"/>).
/// </summary>
public readonly record struct ItemAnnouncement(string Sound, string SoundChannel, string Fanfare, int MessageHoldUpdates)
{
    /// <summary>The item type's own: its sound, its fanfare and its message's hold.</summary>
    public static ItemAnnouncement Of(ItemType type) => new(type.Sound, "objects", type.Fanfare, type.MessageHoldUpdates);
}
