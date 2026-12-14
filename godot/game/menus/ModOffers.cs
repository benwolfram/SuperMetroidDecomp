using Engine.Content;
using System.Threading.Tasks;
using Engine.Core;
using Godot;

namespace Game.Menus;

/// <summary>
/// Where the page of mods (<see cref="ModsMode"/>) reads the mods a repository offers, and installs, updates and shows
/// the previews of them: GitHub, through <see cref="ModRepository"/>; and where IMPORT asks for a file: the system's file
/// chooser. The game makes it for each session (<see cref="SuperMetroid.CreateServices"/>), so that a game made for a
/// check offers stand-in mods, asks no network, and has its file chooser answered by the check.
/// </summary>
public class ModOffers : ISessionService
{
    /// <summary>
    /// The repository <paramref name="named"/>, as it writes its name, and the mods it offers to a game of version
    /// <paramref name="running"/>, read a frame of <paramref name="frames"/> at a time.
    /// </summary>
    /// <exception cref="IOException">The repository could not be read.</exception>
    /// <exception cref="InvalidDataException">Its manifest is wrong.</exception>
    public virtual Task<(string Repository, IReadOnlyList<RepositoryMod> Mods)> List(string named, NuGetVersion? running, SceneTree frames) =>
        ModRepository.List(named, running, frames);

    /// <summary>Installs <paramref name="mod"/> into <paramref name="mods"/> (<see cref="ModRepository.Install"/>).</summary>
    public virtual Task<InstalledMod> Install(InstalledMods mods, RepositoryMod mod, SceneTree frames, IProgress<double> progress) =>
        ModRepository.Install(mods, mod, frames, progress);

    /// <summary>
    /// Updates <paramref name="mod"/> from the repository it names to the newest version it offers a game of version
    /// <paramref name="running"/>, or gives null where that is no newer (<see cref="ModRepository.Update"/>).
    /// </summary>
    public virtual Task<InstalledMod?> Update(InstalledMods mods, InstalledMod mod, NuGetVersion? running, SceneTree frames, IProgress<double> progress) =>
        ModRepository.Update(mods, mod, running, frames, progress);

    /// <summary>The preview pictures of <paramref name="mod"/>, in its manifest's order (<see cref="ModRepository.Previews"/>).</summary>
    public virtual Task<IReadOnlyList<byte[]>> Previews(RepositoryMod mod, SceneTree frames) =>
        ModRepository.Previews(mod, frames);

    /// <summary>
    /// Opens the system's file chooser, titled <paramref name="title"/>, for a file of one of <paramref name="filters"/>;
    /// it answers <paramref name="chosen"/> as <see cref="DisplayServer.FileDialogShow"/> does.
    /// </summary>
    /// <returns>Whether the chooser could be shown.</returns>
    public virtual Error ChooseFile(string title, string[] filters, Callable chosen) =>
        DisplayServer.FileDialogShow(title, "", "", false, DisplayServer.FileDialogMode.OpenFile, filters, chosen);

    /// <inheritdoc/>
    public void BeginAgain()
    {
    }

    /// <inheritdoc/>
    public void Step(GameSession session)
    {
    }

    /// <inheritdoc/>
    public bool WantsToTakeOver => false;

    /// <inheritdoc/>
    public GameMode? TakesOver(PlayingMode playing) => null;
}
