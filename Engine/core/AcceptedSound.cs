namespace Engine.Core;

/// <summary>A sound gameplay asked for and was granted.</summary>
/// <param name="Sound">The sound, by name.</param>
/// <param name="Channel">The channel it sounds on.</param>
/// <param name="From">What in the room it is heard from; none for a sound of no one place.</param>
public readonly record struct AcceptedSound(string Sound, string Channel, ISoundSource? From = null);
