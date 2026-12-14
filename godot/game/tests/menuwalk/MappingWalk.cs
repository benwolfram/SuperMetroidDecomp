using Engine.Core;
using Engine.Input;
using Engine.Tests;
using Engine.Ui;
using Game.Menus;
using Godot;

namespace Game.Tests.MenuWalk;

/// <summary>
/// The game begun on its title, the real one, with the options it keeps as a check gives them or none yet, and its
/// options opened from there at their Mapping page, CONTROLS &gt; MAPPING, for a check to bind buttons on and read as the
/// player does: no ROM and no extracted assets.
/// </summary>
public sealed class MappingWalk : GameWalk
{
    private MappingWalk(Action<string> folder, string? kept)
        : base(() => new TitleMode(TitleMode.Beginning.AtRest), assets =>
        {
            StandInTitleAssets.Write(assets);
            if (kept is not null)
                System.IO.File.WriteAllText(System.IO.Path.Combine(assets.Folder, "options.json"), kept);
            folder(assets.Folder);
        }) =>
        Opening(() =>
        {
            // Each action of play is put on its control and the keys bound in Godot's input map, as the game's own start
            // does, which a walk's leaves out.
            Session.Options.AddMissingControls(Session.Definition.StandardControls);
            Session.Options.ApplyBindings(Session.Definition.AllActions);
            OpenMapping();
        });

    /// <summary>Where the game keeps the player's options, the buttons bound among them, as it next starts reads them.</summary>
    public string OptionsFile { get; private set; } = "";

    /// <summary>
    /// Begins the game, its options as <paramref name="kept"/> holds them, the file as the game writes it, or none kept
    /// yet, and opens its Mapping page.
    /// </summary>
    public static MappingWalk Open(string? kept = null)
    {
        string folder = "";
        var walk = new MappingWalk(made => folder = made, kept);
        walk.OptionsFile = System.IO.Path.Combine(folder, "options.json");
        return walk;
    }

    /// <summary>What the options show now.</summary>
    public ShownMenu Shown => ShownMenu.Of(Session.Mode as OptionsMenuMode
        ?? throw new CheckFailedException($"The options are not shown: {Session.Mode.GetType().Name} is."));

    /// <summary>What each row of the options' page shows beside it, by the row's words: a button's name, or nothing.</summary>
    public IReadOnlyDictionary<string, string> Values
    {
        get
        {
            var menu = Session.Mode as OptionsMenuMode ?? throw new CheckFailedException($"The options are not shown: {Session.Mode.GetType().Name} is.");
            MenuRows rows = ShownMenu.Live<MenuRows>(menu).Single();
            Label[] labels = [.. ShownMenu.Live<Label>(rows)];
            string? ValueOf(int at) => labels.FirstOrDefault(label => label.Name == $"Value{at}")?.Text;
            return labels.Where(label => label.Name.ToString().StartsWith("Name", StringComparison.Ordinal))
                .ToDictionary(label => label.Text, label => ValueOf(int.Parse(label.Name.ToString()["Name".Length..])) ?? "");
        }
    }

    /// <summary>Opens the options from the title at rest, and their page CONTROLS, and on it MAPPING.</summary>
    public void OpenMapping()
    {
        Until(() => Title.AtRest, "The title coming to its rest");
        Choose(ShownTitle.Options);
        Press(GameAction.Confirm);
        Until(() => Session.Mode is OptionsMenuMode, "The options opening");
        for (int update = 0; update < Most; update++)
            Wait();
        OpenPage(Words("menu_controls"));
        OpenPage(Words("menu_mapping"));
    }

    /// <summary>Moves the cursor down onto the row that opens the page <paramref name="row"/>, its words and a mark after them, and confirms it.</summary>
    public void OpenPage(string row)
    {
        GoTo(Shown.Rows.FirstOrDefault(each => each.StartsWith(row + " ", StringComparison.Ordinal)) ?? row);
        Press(GameAction.Confirm);
        Expect.Equal(row, Shown.Page, $"the page {row} opens");
    }

    /// <summary>Moves the cursor down onto the row <paramref name="row"/>.</summary>
    public void GoTo(string row)
    {
        for (int press = 0; Shown.Rows[Shown.Row] != row; press++)
        {
            if (press > Shown.Rows.Count)
                throw new CheckFailedException($"{Shown.Page}: down never comes to {row}; the page has {string.Join(", ", Shown.Rows)}.");
            Press(GameAction.MenuDown);
        }
    }

    /// <summary>The game's own words named <paramref name="name"/>, in English, as the stand-in assets give them.</summary>
    public static string Words(string name) => Rebirth.Shared.OwnWords.English[name];
}
