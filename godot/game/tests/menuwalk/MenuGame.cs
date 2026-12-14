using Engine.Core;

namespace Game.Tests.MenuWalk;

/// <summary>The game begun straight in a screen a menu is opened over, on stand-in assets the check writes itself: no ROM and no extracted assets.</summary>
public partial class MenuGame : SuperMetroid
{
    private Func<GameMode> _first = () => throw new InvalidOperationException("The menu walk names no screen to begin on.");

    /// <summary>The game as the project defines it, begun on the screen <paramref name="first"/> makes.</summary>
    public static MenuGame Of(Func<GameMode> first)
    {
        MenuGame game = Hosting<MenuGame>(ProjectDefinition.Loaded);
        game._first = first;
        return game;
    }

    /// <inheritdoc/>
    public override GameMode CreateFirstMode() => _first();

    /// <inheritdoc/>
    protected override Assists.TesterAssists CreateAssists() => Assists.TesterAssists.Off();

    /// <summary>The options at home show a stand-in picture of the game, the Landing Site being the cartridge's.</summary>
    protected override Menus.GraphicsPreviews CreateGraphicsPreviews() => new(static () => new StandInPreview());

    /// <summary>The mods the repositories offer, read in place of GitHub's, which no check asks: none but those a check gives.</summary>
    public IReadOnlyList<Menus.RepositoryMod> ModsOffered { get; set; } = [];

    /// <inheritdoc/>
    protected override Menus.ModOffers CreateModOffers() => new StandInModOffers(ModsOffered);

    /// <summary>The machine the game runs as, which some pages' rows go by: the one the check runs on, but where a check names another.</summary>
    public Menus.Platform Machine { get; set; } = new();

    /// <inheritdoc/>
    protected override Menus.Platform CreatePlatform() => Machine;

    /// <summary>How the program ends where the player asks it to: the ask is noted, and the check's program goes on.</summary>
    public StandInProgramEnd ProgramEnd { get; } = new();

    /// <inheritdoc/>
    protected override Menus.ProgramEnd CreateProgramEnd() => ProgramEnd;
}
