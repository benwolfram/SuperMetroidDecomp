using System.Threading.Tasks;
using Engine.Core;
using Godot;

namespace Game.Menus;

/// <summary>
/// Where the page of mods (<see cref="ModsMode"/>) reads the mods a repository offers: GitHub, through
/// <see cref="ModRepository.List"/>. The game makes it for each session (<see cref="SuperMetroid.CreateServices"/>), so
/// that a game made for a check reads stand-in mods and asks no network.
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
