namespace Game.Tests.Movies;

/// <summary>
/// Where a movie is played from: <paramref name="Repository"/>, the folder its movie file is read from by the path the
/// repository gives it (<see cref="MovieFile"/>), and <paramref name="Scratch"/>, the folder its game's saves are kept
/// in while it plays. On a computer they are the checkout and the system's temporary folder; a device is given its own
/// (<see cref="AndroidMovie"/>).
/// </summary>
public sealed partial record MovieFolders(string Repository, string Scratch);
