namespace Game.Tests.Movies;

/// <summary>A movie played on a computer is played from the checkout.</summary>
public sealed partial record MovieFolders
{
    /// <summary>The checkout the project is in, and the system's temporary folder.</summary>
    public static MovieFolders OfProject() => new(Engine.Tests.RepositoryFolder.Root, Path.GetTempPath());
}
