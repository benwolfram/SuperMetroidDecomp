using System.IO.Compression;
using System.Threading;
using System.Threading.Tasks;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Filters;
using Game.MusicPacks;
using Game.Settings;
using Game.Sprites;
using Godot;

namespace Game.Menus;

/// <summary>
/// The page of mods (#4860), MODS on the title's own menu, a mod manager in the look of the Godot game's own menus
/// (<see cref="OptionsMenuLook"/>): INSTALLED, BROWSE and REPOSITORIES, each with how many it holds at the right of their
/// block in the small lettering, and under a rule beneath them what the row the cursor is on holds; A OPEN, SEL IMPORT and
/// B BACK are buttons in its corner. It reads what the repositories offer as it opens, beside it: INSTALLED's count is lit
/// with an up arrow and how many of the mods installed have a newer version offered (#4904).
/// The pages under it stand in the pause screen's options frame (<see cref="OptionsPieces"/>), the path to each at its top,
/// their rows in the small lettering, what the row chosen does under a rule beneath them, and their buttons in the corner;
/// where the frame is wide, the picture of the mod the page is of, or the cursor is on, stands at the right of the rows
/// with what its manifest says, and where it is narrow, under a mod's name on its own pages.
/// <list type="bullet">
/// <item>INSTALLED lists the mods installed (<see cref="InstalledMods"/>) A to Z by name, each switched ON or OFF, X
/// switching the one the cursor is on, with its version, or lit the version an update brings; the order they are laid in
/// is the one they were installed in. A mod chosen shows its rows: to switch it, to switch each of its options (#4859),
/// named as the mod names them, what each does said beneath while the cursor is on it; X updates it from the repository it
/// came from and Y uninstalls it, asking first.</item>
/// <item>BROWSE lists every mod the repositories offer the running game (<see cref="ModRepository"/>), A to Z: the project's own,
/// always, and those the player added, under TAG, which narrows them to the mods with one tag, and FIND, to those whose
/// name, maker, id, description or a tag holds what is typed. A mod chosen shows its page: X installs or updates it, Y
/// uninstalls it.</item>
/// <item>REPOSITORIES lists the repositories with how many mods each offers, A removing one the player added, and ADD
/// adds one.</item>
/// <item>A mod's page, installed or offered, has DETAILS: its version and maker, the game versions it is made for, its
/// repository, its tags, what it needs and what it cannot be beside, and what it does, which up and down scroll. PICTURES
/// shows its pictures one at a time over the whole screen, as they are or enlarged a whole number of times, the next on a
/// press, a tap or a swipe; a mod offered's are downloaded as its page or the cursor comes to it.</item>
/// <item>IMPORT opens the system's file chooser for a mod's archive (a zip) made for the running game, a RetroArch shader
/// pack's zip as it is downloaded (#4884) or a single shader file (#4885), each made into a mod of its own
/// (<see cref="ShaderImport"/>), or a SpriteSomething sprite sheet (a PNG), which is made into a sprite set and
/// installed as a mod of its own.</item>
/// </list>
/// What is under way, and what came of it, is said beneath the rows, a download's progress under it; a failure says why
/// and leaves what was installed as it was. Whatever changes the mods lays them again over the assets at once
/// (<see cref="ShownSettings.Apply"/>). Cancel, or B BACK, goes back a page; from the first, to the title at its rest. The
/// pointer marks the row it moves onto and chooses the one it presses (#4627), and a tap flashes what it takes (#4838).
/// </summary>
/// <param name="opens">The mod, by its id, whose page it opens on where it is installed, as a failure of it leads here (<see cref="ModFailureMode"/>); null to begin at the first page.</param>
public partial class ModsMode(string? opens = null) : GameMode
{
    /// <summary>How far apart the first page's lines stand.</summary>
    private const int LineStep = 10;

    /// <summary>
    /// The frame of the pages under the first: where its middle stands across, as the pause screen's options frame's does;
    /// how far above the corner's words its foot stands; and how wide it must be for a mod's picture to stand at the
    /// right of the rows.
    /// </summary>
    private const int Middle = OptionsMenuLook.ScreenWidth / 2, FootRoom = 3, WideFrom = 320;

    /// <summary>
    /// Within the frame: where the path stands in from its left and down from its top, and the rule under it; where the
    /// rows begin across and end in from the right, and down; the room a row takes, a rule before one, a group's heading,
    /// and a line of words.
    /// </summary>
    private const int PathX = 14, PathY = 10, RuleY = 20, RowsX = 10, RowsEnd = 12, RowsY = 28, RowStep = 11, RuleRoom = 6,
        GroupRoom = 12, GroupGap = 4, WordsStep = 9;

    /// <summary>How tall the bar of a download's progress is, under the words beneath the rows.</summary>
    private const int MeasureHeight = 6;

    /// <summary>A mod's picture at the right of the rows, and as it stands under its name where the frame is narrow.</summary>
    private const int PictureWidth = 144, PictureHeight = 81, SmallPictureWidth = 96, SmallPictureHeight = 54;

    /// <summary>How tall the strip over a picture's foot stands, that says which of a mod's pictures it is.</summary>
    private const int StripHeight = 11;

    /// <summary>What the frame's inside is filled with, so its words stand clear of the backdrop, which shows dimly through.</summary>
    private static readonly Color Ground = new(0, 0, 0, 0.8f);

    /// <summary>The pages.</summary>
    private enum Page
    {
        Top,
        Installed,
        InstalledMod,
        Browse,
        Offered,
        Repositories,
        Details,
        Preview,
        Ask,
    }

    /// <summary>What a row does.</summary>
    private enum Act
    {
        Open,
        Installed,
        Browse,
        Import,
        Back,
        OpenInstalled,
        Switch,
        SwitchOption,
        OfferedOption,
        Update,
        Uninstall,
        Search,
        Repositories,
        OpenOffered,
        Install,
        Repository,
        AddRepository,
        Tag,
        Details,
        Previews,
        Needs,
        OpenPage,
        Reload,
        Yes,
        No,
        SwitchListed,
        Nothing,
    }

    /// <summary>A row: what it does, and what it names: a mod installed, an option of the mod shown, a mod offered, or a repository.</summary>
    private readonly record struct Row(Act Act, string? Key = null);

    private OptionsMenuData? _data;
    private ScreenLayer? _layer;
    private CinematicSprite? _cursor;
    private MenuRows? _rows;
    private Control? _heading;
    private ScreenFade? _fade;
    private Func<GameMode>? _afterFade;
    private readonly TapTake _tapTake = new();
    private readonly List<Control> _lines = [];

    /// <summary>
    /// The pieces of the pause screen's options page: its lettering of its rows and its colours, which the first page's
    /// counts and words are written in, and its frame, which the pages under it are drawn in.
    /// </summary>
    private OptionsPieces? _pieces;

    /// <summary>A page under the first as it is drawn, in the frame; null on the first page and the pictures'.</summary>
    private Control? _framed;

    /// <summary>Where each row of a page in the frame stands, by its place among the rows, of those shown.</summary>
    private readonly Dictionary<int, Rect2> _places = [];

    /// <summary>The pictures of mods made ready to draw, by a mod installed's id or a mod offered's key and the picture's place; none where it cannot be read.</summary>
    private readonly Dictionary<(string Mod, int At), Texture2D?> _pictures = [];

    /// <summary>The key of the mod whose pictures L and R turn, and the one turned to; a mod reached shows its first.</summary>
    private string? _pictureOf;
    private int _pictureAt;

    /// <summary>The buttons in the corner: on a mod's page, X to install, update or read it again, and Y to uninstall it.</summary>
    private CornerButtons? _corner;

    /// <summary>The lettering of the game's messages, whose glyphs of L and R mark the strip over a mod's picture.</summary>
    private MessageLettering? _lettering;

    /// <summary>
    /// The page YES or NO is asked from: a mod installed's or a mod offered's, to uninstall it; REPOSITORIES, to remove
    /// the repository the page asked of is.
    /// </summary>
    private Page _askFrom;

    /// <summary>The page shown, what it is of (a mod installed's id, a mod offered's key, a repository), its rows, and the one the cursor is on.</summary>
    private Page _page;
    private string? _key;
    private Row[] _shown = [];
    private int _row;

    /// <summary>The version of the game running; null for a developer's build, which every mod is made for.</summary>
    private NuGetVersion? _running;

    /// <summary>The mods the repositories offer, once read; null until they are, and again when the repositories change.</summary>
    private IReadOnlyList<RepositoryMod>? _offered;

    /// <summary>
    /// The reading of the mods the repositories offer, begun as the page opens and again as the repositories change, run
    /// beside the page: INSTALLED marks the mods with a newer version as it ends, and BROWSE and SEARCH wait on it. Null
    /// while none is under way.
    /// </summary>
    private Task<(IReadOnlyList<RepositoryMod> Offered, IReadOnlySet<string> NotFound)>? _reading;

    /// <summary>The repositories the last reading found nothing at, as the player named them; REPOSITORIES says NOT FOUND of each.</summary>
    private IReadOnlySet<string> _notFound = new HashSet<string>();

    /// <summary>Why the last reading failed, said on BROWSE and SEARCH; null where it did not.</summary>
    private string? _readFailed;

    /// <summary>What BROWSE is narrowed to; empty for every mod.</summary>
    private string _search = "";

    /// <summary>What was last done, said beneath the rows until the cursor moves; null for what the cursor's row is.</summary>
    private string? _said;

    /// <summary>What the bottom left says of the work last begun: that it goes on, failed, or is done; none where nothing is said.</summary>
    private CornerButtons.Notice? _notice;

    /// <summary>The work under way (an install, a download), whose end gives what the page does with what came of it; null while none is.</summary>
    private Task<Action>? _work;

    /// <summary>What stops the work under way, where going back may: what it waits on from GitHub; null where it cannot be left, as files are written.</summary>
    private CancellationTokenSource? _stop;

    /// <summary>
    /// How far a download and install has come, beneath what is said while it runs (#4926), as the assets' setup shows
    /// its making (<see cref="StatusScreen"/>); hidden while no such work is under way.
    /// </summary>
    private readonly ProgressBar _measure = new()
    {
        Name = "Measure",
        MinValue = 0,
        MaxValue = 1,
        Step = 0,
        ShowPercentage = false,
        Visible = false,
    };

    /// <summary>
    /// Where words are typed, while a repository or a search is asked for: unseen, the words showing in the row they are
    /// asked by, as they are typed.
    /// </summary>
    private LineEdit? _entry;

    /// <summary>Puts the asking away as cancelling it does, while words are typed (<see cref="Ask"/>).</summary>
    private Action? _cancelTyping;

    /// <summary>The tag SEARCH finds the mods with; null for none.</summary>
    private string? _tag;

    /// <summary>The page of the mod a page of its description or its previews was opened from: a mod installed's, or a mod offered's.</summary>
    private Page _from;

    /// <summary>The first line of a mod's description its DETAILS page shows.</summary>
    private int _detailsAt;

    /// <summary>The preview pictures shown, and the one shown now; empty while none are.</summary>
    private IReadOnlyList<Image> _previews = [];
    private int _previewAt;

    /// <summary>The preview picture shown; null while none is.</summary>
    private TextureRect? _picture;

    /// <summary>The pictures of mods offered being brought, by the mods' keys, taken as each bringing ends.</summary>
    private readonly Dictionary<string, Task<IReadOnlyList<Image>>> _bringing = [];

    /// <summary>The preview pictures of the mods offered, by their keys, once downloaded.</summary>
    private readonly Dictionary<string, IReadOnlyList<Image>> _offeredPreviews = [];

    private InstalledMods Mods => Session.Mods;

    /// <inheritdoc/>
    protected override void Enter()
    {
        _running = NuGetVersion.Running();
        OptionsMenuData data = _data = new OptionsMenuData();
        Session.Content.ReadData(OptionsMenuLook.DataFile, data.Deserialize);
        _pieces = new OptionsPieces(Session, PauseScreen.OptionsDressOf(Session.Content));
        (ScreenLayer layer, CinematicSprite cursor, _) = OptionsMenuLook.Lay(this, Session, data, depth: 10);
        (_layer, _cursor) = (layer, cursor);
        layer.AddChild(_measure);
        _corner = new CornerButtons(Session, goesBack: true);
        _lettering = CornerButtons.LetteringOf(Session);
        layer.AddChild(_corner);
        if (opens is not null && Mods.Has(opens))
            Open(Page.InstalledMod, opens, 0);
        else
            Open(Page.Top, null, 0);
        Read();
        _fade = new ScreenFade { Name = "Fade", Layer = 20, Levels = data.FadeLevels };
        AddChild(_fade);
        _fade.FadeIn(_fade.Levels);
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        (_cursor ?? throw NotShown()).Step();
        ScreenFade fade = _fade ?? throw NotShown();
        if (!fade.IsDone)
        {
            fade.Step();
            if (!fade.IsDone || _afterFade is not { } then)
                return this;
            _afterFade = null;
            return then();
        }

        // The mods offered, read beside the page, are taken as the reading ends.
        if (_reading is { IsCompleted: true } reading)
            ReadingEnded(reading);

        // The pictures brought beside the page are taken as each bringing ends.
        foreach ((string key, Task<IReadOnlyList<Image>> bringing) in _bringing.Where(each => each.Value.IsCompleted).ToList())
            Brought(key, bringing);

        // While work is under way, or words are typed, the page waits for it; going back stops work that waits on GitHub.
        if (_work is { } work)
        {
            if (work.IsCompleted)
                Finish(work);
            else if (_stop is { } stop && (input.AsksBack || (_corner ?? throw NotShown()).Pressed(input, Data.Controls.B)))
                return Stop(work, stop);
            return this;
        }

        // While words are typed the keys go to them. A controller's cancel, the pointer's back or a tap off the row puts the
        // asking away as Escape does; a tap on the row brings back a touch screen's keyboard, as the player may have put it
        // away.
        if (_entry is { } typing)
        {
            if (input.Pointer.Back || (input.WasPressed(GameAction.Cancel) && !input.ButtonsPressed.Any(Options.IsKey))
                || (input.Pointer.Tapped && input.Pointer.Beside(typing) is { } at && !typing.GetRect().HasPoint(at)))
                _cancelTyping?.Invoke();
            else if (input.Pointer.Tapped)
            {
                typing.GrabFocus();
                typing.Unedit();
                typing.Edit();
            }

            return this;
        }

        if (input.AsksBack)
            return GoBack();
        if (_page == Page.Preview)
            return StepPreview(input);

        // L and R turn the pictures of the mod shown, where it has more than one.
        int turn = input.WasPressed(Data.Actions.MenuPageLeft) ? -1 : input.WasPressed(Data.Actions.MenuPageRight) ? 1 : 0;
        if (turn != 0 && _page != Page.Top && ModShown() is { Pictures: > 1 } turned)
        {
            Sound(menu => menu.MoveSound);
            _pictureAt = (turned.At + turn + turned.Pictures) % turned.Pictures;
            ShowFramed();
            return this;
        }

        // TAG's arrows choose the next tag or the one before; the corner's CHANGE is taken by a tap alone.
        int side = input.WasAsked(GameAction.MenuLeft) ? -1 : input.WasAsked(GameAction.MenuRight) ? 1 : 0;
        if (side != 0 && _shown[_row].Act == Act.Tag)
        {
            Sound(menu => menu.MoveSound);
            NextTag(side);
            return this;
        }

        // The corner's buttons, by their own buttons or a tap; a tap on one takes no row.
        CornerButtons corner = _corner ?? throw NotShown();
        foreach ((CornerButtons.Button button, Act act) in CornerOf())
        {
            if (!corner.Pressed(input, button.Control))
                continue;
            Sound(menu => menu.SelectSound);
            Take(new Row(act));
            return this;
        }

        (int? pointed, bool taken) = input.Pointer.Asks(corner.On(input.Pointer) ? null : RowAt(input.Pointer));
        if (pointed is { } row && row != _row)
        {
            MoveTo(row);
            if (!taken)
                return this;
        }

        taken = _tapTake.Taken(taken, input.Pointer.Tapped, () => Flash(_row));

        // DETAILS has no row to choose: up and down scroll its description.
        if (_page == Page.Details)
        {
            int by = input.WasAsked(GameAction.MenuUp) ? -1 : input.WasAsked(GameAction.MenuDown) ? 1 : 0;
            if (by != 0)
            {
                _detailsAt = Math.Max(0, _detailsAt + by);
                ShowFramed();
            }

            return this;
        }

        int move = input.WasAsked(GameAction.MenuUp) ? _shown.Length - 1 : input.WasAsked(GameAction.MenuDown) ? 1 : 0;
        if (move != 0 && !taken)
        {
            MoveTo((_row + move) % _shown.Length);
            return this;
        }

        if (!taken && !input.WasPressed(GameAction.Confirm) && !input.WasPressed(GameAction.Pause))
            return this;
        Sound(menu => menu.SelectSound);
        Take(_shown[_row]);
        return this;
    }

    /// <summary>Does what <paramref name="row"/> does.</summary>
    private void Take(Row row)
    {
        switch (row.Act)
        {
            case Act.Open:
                Take(_shown[_row]);
                return;
            case Act.Installed:
                Open(Page.Installed, null, 0);
                return;
            case Act.Browse:
                // A reading that failed is begun again.
                if (_offered is null && _reading is null)
                    Read();
                Open(Page.Browse, null, 0);
                return;
            case Act.Import:
                ChooseFile();
                return;
            case Act.Back:
                GoBack();
                return;
            case Act.Nothing:
                return;
            case Act.SwitchListed when _shown[_row] is { Act: Act.OpenInstalled } listed && !IsHeldOff(Mods.Find(Key(listed))):
                Switch(Mods.Find(Key(listed)));
                return;
            case Act.SwitchListed:
                return;
            case Act.OpenInstalled:
                Open(Page.InstalledMod, row.Key, 0);
                return;
            case Act.Switch when !IsHeldOff(Mods.Find(KeyShown())):
                Switch(Mods.Find(KeyShown()));
                return;
            case Act.SwitchOption when IsLive(Mods.Find(KeyShown())):
                Mods.SwitchOption(KeyShown(), Key(row), !OptionOf(row).On);
                Changed(null);
                return;
            case Act.Switch or Act.SwitchOption or Act.OfferedOption:
                return;
            case Act.Update when _page == Page.InstalledMod:
                InstalledMod updated = Mods.Find(KeyShown());
                BeginStoppable(stop => Then(ModRepository.Newer(updated, _running, GetTree(), stop),
                    newer =>
                    {
                        if (newer is null)
                            Changed(Done(Session.Text.Get("mods_up_to_date")));
                        else
                            Install(newer);
                    }));
                return;
            case Act.Update:
            case Act.Install:
                Install(OfferedShown());
                return;
            case Act.Uninstall:
                // UNINSTALL asks first, NO chosen.
                _askFrom = _page;
                Open(Page.Ask, _key, 1);
                return;
            case Act.No:
                GoBack();
                return;
            case Act.Yes when _askFrom == Page.Repositories:
                string removed = KeyShown();
                Mods.RemoveSource(removed);
                Read();
                (_page, _key) = (Page.Repositories, null);
                Changed(Done(Session.Text.Get("mods_removed", ("repository", removed.ToUpperInvariant()))));
                return;
            case Act.Yes:
                string id = UninstallingId();
                string name = NameOf(Mods.Find(id).Manifest);
                Mods.Uninstall(id);
                _page = _askFrom == Page.InstalledMod ? Page.Installed : _askFrom;
                Changed(Done(Session.Text.Get("mods_uninstalled", ("name", name))));
                return;
            case Act.Search:
                // The mods found change as the words are typed; cancel puts back those found before.
                string before = _search;
                Ask("Search", _search, typed =>
                {
                    _search = typed.Trim();
                    ShowRows(_row);
                }, typed =>
                {
                    _search = typed.Trim();
                    ShowRows(_row);
                }, () =>
                {
                    _search = before;
                    ShowRows(_row);
                });
                return;
            case Act.Repositories:
                Open(Page.Repositories, null, 0);
                return;
            case Act.OpenOffered:
                Open(Page.Offered, row.Key, 0);
                return;
            case Act.Repository when !IsProject(row.Key):
                // REMOVE asks first, NO chosen, as UNINSTALL does.
                _askFrom = _page;
                Open(Page.Ask, Key(row), 1);
                return;
            case Act.Repository:
                return;
            case Act.AddRepository:
                Ask("Repository", "", _ => ShowLines(), typed => BeginStoppable(stop => AddRepository(RepositoryOf(typed), stop)), ShowLines);
                return;
            case Act.Tag:
                NextTag(1);
                return;
            case Act.Reload:
                Session.ReadModsAgain();
                Changed(null);
                return;
            case Act.Needs:
                // The quick way to what a mod needs: the page of the one installed, to switch it on; else the page of the
                // one offered, to install it.
                if (InstalledAs(Key(row)) is { } needed)
                    Open(Page.InstalledMod, needed.Id, 0);
                else if ((_offered ?? []).FirstOrDefault(mod => mod.Id == Key(row)) is { } offeredNeeded)
                    Open(Page.Offered, KeyOf(offeredNeeded), 0);
                else
                    Say(Session.Text.Get("mods_needs_none", ("name", NameById(Key(row)))));
                return;
            case Act.OpenPage:
                string page = Key(row), of = KeyShown();
                ScreenFade fade = _fade ?? throw NotShown();
                fade.FadeOut(fade.Levels);
                _afterFade = () => new ScriptedPage(page, of);
                return;
            case Act.Details:
                (_from, _detailsAt) = (_page, 0);
                Open(Page.Details, _key, 0);
                return;
            case Act.Previews when _page == Page.InstalledMod:
                InstalledMod previewed = Mods.Find(KeyShown());
                OpenPreviews([.. (previewed.Manifest.Previews ?? []).Select(preview => PreviewOf(previewed, preview))]);
                return;
            case Act.Previews:
                RepositoryMod offered = OfferedShown();
                if (_offeredPreviews.TryGetValue(KeyOf(offered), out IReadOnlyList<Image>? downloaded))
                    OpenPreviews(downloaded);
                else
                    BeginStoppable(stop => Then(ModRepository.Previews(offered, GetTree(), stop), pictures =>
                    {
                        _offeredPreviews[KeyOf(offered)] = pictures;
                        OpenPreviews(pictures);
                    }));
                return;
        }
    }

    /// <summary>Chooses for BROWSE the tag <paramref name="by"/> after the one chosen, or before it, ALL standing before the first.</summary>
    private void NextTag(int by)
    {
        IReadOnlyList<string> tags = TagsOffered();
        int at = _tag is null ? -1 : tags.ToList().FindIndex(tag => string.Equals(tag, _tag, StringComparison.OrdinalIgnoreCase));
        int next = (at + 1 + by + tags.Count + 1) % (tags.Count + 1) - 1;
        _tag = next < 0 ? null : tags[next];
        Open(Page.Browse, null, _row);
    }

    /// <summary>Goes back a page, the cursor on what it came from; from the first page, to the title at its rest.</summary>
    private ModsMode GoBack()
    {
        Sound(menu => menu.SelectSound);
        string? from = _key;
        Row[] Rows(Page page) => RowsOf(page, null);
        int At(Page page, Func<Row, bool> came) => Math.Max(0, Array.FindIndex(Rows(page), row => came(row)));
        switch (_page)
        {
            case Page.Top:
                ScreenFade fade = _fade ?? throw NotShown();
                fade.FadeOut(fade.Levels);
                _afterFade = static () => new TitleMode(TitleMode.Beginning.AtRest);
                return this;
            case Page.Installed:
                Open(Page.Top, null, At(Page.Top, row => row.Act == Act.Installed));
                return this;
            case Page.InstalledMod:
                Open(Page.Installed, null, At(Page.Installed, row => row.Key == from));
                return this;
            case Page.Browse:
                Open(Page.Top, null, At(Page.Top, row => row.Act == Act.Browse));
                return this;
            case Page.Offered:
                Open(Page.Browse, null, At(Page.Browse, row => row.Key == from));
                return this;
            default:
                Open(Page.Top, null, At(Page.Top, row => row.Act == Act.Repositories));
                return this;
            case Page.Ask when _askFrom == Page.Repositories:
                Open(Page.Repositories, null, At(Page.Repositories, row => row.Key == from));
                return this;
            case Page.Ask:
                Open(_askFrom, _key, 0);
                return this;
            case Page.Details:
            case Page.Preview:
                Act came = _page == Page.Details ? Act.Details : Act.Previews;
                Open(_from, _key, Math.Max(0, Array.FindIndex(RowsOf(_from, _key), row => row.Act == came)));
                return this;
        }
    }

    /// <summary>Shows <paramref name="page"/>, of <paramref name="key"/>, the cursor on <paramref name="row"/>; what was said goes.</summary>
    private void Open(Page page, string? key, int row)
    {
        (_page, _key, _said, _notice) = (page, key, null, null);
        ShowRows(row);
    }

    /// <summary>Lays the mods again over the assets, as they now are, and shows the page again, the bottom left saying <paramref name="notice"/>.</summary>
    private void Changed(CornerButtons.Notice? notice)
    {
        ShownSettings.Apply(Session);
        _pictures.Clear();
        _notice = notice;
        ShowRows(_row);
    }

    /// <summary>The corner's buttons on the page shown, and the notice at the bottom left.</summary>
    private void ShowCorner() => (_corner ?? throw NotShown()).Show([.. CornerOf().Select(each => each.Button)], _notice);

    /// <summary>Says <paramref name="notice"/> at the bottom left.</summary>
    private void Tell(CornerButtons.Notice notice)
    {
        _notice = notice;
        ShowCorner();
    }

    /// <summary>A notice of work that goes on or is done, in grey.</summary>
    private CornerButtons.Notice Done(string words) => new(words, (_pieces ?? throw NotShown()).Dim);

    /// <summary>A notice of work that failed, lit, saying in a few words why (<see cref="ModRules.FailureWords"/>).</summary>
    private CornerButtons.Notice Failed(Exception why) => new(Session.Text.Get(ModRules.FailureWords(why)), (_pieces ?? throw NotShown()).Lit);

    /// <summary>Lays the mods again with <paramref name="mod"/>, just installed or updated, read from its files, and shows the page again, saying so.</summary>
    private void Took(InstalledMod mod)
    {
        Session.LayModsAgain();
        Changed(Done(Installed(mod)));
    }

    /// <summary>Begins reading the mods the repositories offer, beside the page, in place of those read before.</summary>
    private void Read()
    {
        (_offered, _readFailed) = (null, null);
        _reading = Offered();
    }

    /// <summary>
    /// Reads the mods every repository offers: the project's, then the player's, in the order they were added; and each
    /// repository GitHub has nothing at, as one moved or gone, which the others are read without.
    /// </summary>
    private async Task<(IReadOnlyList<RepositoryMod> Offered, IReadOnlySet<string> NotFound)> Offered()
    {
        var offered = new List<RepositoryMod>();
        var notFound = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string repository in Repositories())
        {
            try
            {
                offered.AddRange((await ModRepository.List(repository, _running, GetTree())).Mods);
            }
            catch (GitHubNotFoundException gone)
            {
                GD.PushWarning($"Nothing is at the repository {repository}: {gone.Message}");
                notFound.Add(repository);
            }
        }

        return (offered, notFound);
    }

    /// <summary>
    /// Takes the mods offered the reading that ended read, and shows them where the page lists mods; a failure is written
    /// to the log in full, and said on BROWSE and SEARCH.
    /// </summary>
    private void ReadingEnded(Task<(IReadOnlyList<RepositoryMod> Offered, IReadOnlySet<string> NotFound)> reading)
    {
        _reading = null;
        if (reading.Exception is { } failed)
        {
            Exception why = failed.InnerException ?? failed;
            GD.PushError($"The mods the repositories offer could not be read: {why}");
            _readFailed = Session.Text.Get(ModRules.FailureWords(why));
        }
        else
        {
            (_offered, _notFound) = reading.Result;
        }

        if (_page is not Page.Preview && _work is null && _entry is null)
            ShowRows(_row);
    }

    /// <summary>Reads <paramref name="repository"/>, and adds it, as GitHub writes its name, to the places mods are found in.</summary>
    private async Task<Action> AddRepository(string repository, CancellationToken stop)
    {
        (string found, _) = await ModRepository.List(repository, _running, GetTree(), stop);
        return () =>
        {
            if (!Repositories().Contains(found, StringComparer.OrdinalIgnoreCase))
                Mods.AddSource(found);
            Read();
            Changed(Done(Session.Text.Get("mods_added", ("repository", found.ToUpperInvariant()))));
        };
    }

    /// <summary>The repositories mods are found in: the project's, always, then the player's.</summary>
    private IEnumerable<string> Repositories() => [GitHub.Project, .. Mods.Sources];

    /// <summary>Work that ends by doing <paramref name="then"/> with what <paramref name="work"/> gives.</summary>
    private static async Task<Action> Then<T>(Task<T> work, Action<T> then)
    {
        T done = await work;
        return () => then(done);
    }

    /// <summary>Opens the system's file chooser for a mod's archive, a music pack, a shader or a sprite sheet to install.</summary>
    private void ChooseFile()
    {
        Error shown = DisplayServer.FileDialogShow(Session.Text.Get("mods_choose"), "", "", false, DisplayServer.FileDialogMode.OpenFile,
            ["*.zip", "*.png", "*.slang", "*.glsl", "*.pcm"], Callable.From<bool, string[], int>(FileChosen));
        if (shown != Error.Ok)
            Tell(new(Session.Text.Get("menu_chooser_failed", ("error", $"{shown}")), (_pieces ?? throw NotShown()).Lit));
    }

    /// <summary>
    /// Installs the file the player chose, apart from play: an archive with a manifest as it is, where it is made for the
    /// running game; one without, as the music pack or the shader pack it holds; one track of a music pack, with the rest of
    /// its folder; a single shader with its preset; a sprite sheet as the sprite set it makes.
    /// </summary>
    private void FileChosen(bool chose, string[] files, int filter)
    {
        if (!chose || files.Length == 0)
            return;

        string address = files[0], file = NameOfChosen(address), name = Path.GetFileNameWithoutExtension(file);
        Stream chosen;
        try
        {
            chosen = ChosenFile.Open(address);
        }
        catch (IOException unreadable)
        {
            GD.PushError($"The file {address} could not be read: {unreadable}");
            Tell(new(Session.Text.Get("mods_file_unreadable"), (_pieces ?? throw NotShown()).Lit));
            return;
        }

        NuGetVersion? running = _running;
        Begin(Then(Task.Run(() =>
        {
            using (chosen)
                return Mods.Install(folder => MakeOf(chosen, address, file, name, running, folder));
        }), Took));
    }

    /// <summary>Makes the mod of what <paramref name="chosen"/> holds, the file <paramref name="file"/> at <paramref name="address"/>, in <paramref name="folder"/>.</summary>
    /// <exception cref="InvalidDataException">It holds nothing a mod is made of, or is not made for the running game.</exception>
    private static void MakeOf(Stream chosen, string address, string file, string name, NuGetVersion? running, string folder)
    {
        byte[] Whole()
        {
            using var bytes = new MemoryStream();
            chosen.CopyTo(bytes);
            return bytes.ToArray();
        }

        if (ShaderImport.IsShader(file))
        {
            ShaderImport.MakeOfShader(Whole(), file, folder);
            return;
        }

        if (file.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
        {
            SamusSpriteImport.MakeMod(Whole(), name, ContentLibrary.ForProject(), folder);
            return;
        }

        if (MusicPackImport.IsTrack(file))
        {
            // Android gives the game the file chosen alone, not the folder it lies in.
            if (!File.Exists(address))
                throw new InvalidDataException("This system gives the game one file alone, not the rest of its folder: choose the music pack's zip.");
            MusicPackImport.MakeOfFolder(Path.GetDirectoryName(Path.GetFullPath(address))!, folder);
            return;
        }

        using var archive = new ZipArchive(chosen, ZipArchiveMode.Read);
        if (InstalledMods.HoldsManifest(archive))
        {
            InstalledMods.Unpack(archive, folder);
            MadeFor(InstalledMods.ManifestOf(File.ReadAllText(Path.Combine(folder, InstalledMods.ManifestFile))), running);
        }
        else if (MusicPackImport.IsPack(archive))
        {
            MusicPackImport.MakeOfArchive(archive, name, folder);
        }
        else
        {
            ShaderImport.MakeOfPack(archive, name, folder);
        }
    }

    /// <summary>
    /// Checks that the mod <paramref name="manifest"/> describes gives its version as NuGet writes one, and is made for a
    /// game of version <paramref name="running"/>.
    /// </summary>
    /// <exception cref="InvalidDataException">Its version is not a version, its game versions are not a range, or they do not take that version in.</exception>
    private static void MadeFor(Rebirth.Values.ModManifestData manifest, NuGetVersion? running)
    {
        VersionRange range;
        try
        {
            NuGetVersion.Parse(manifest.Version);
            range = VersionRange.Parse(manifest.GameVersions);
        }
        catch (FormatException wrong)
        {
            throw new InvalidDataException($"The mod's {InstalledMods.ManifestFile} is wrong: {wrong.Message}", wrong);
        }

        if (!range.Takes(running))
            throw new InvalidDataException($"{manifest.Name} is made for game versions {range}, not {running}.");
    }

    /// <summary>
    /// The name of the file the chooser named <paramref name="file"/>: a path, or an address whose last part may hide its
    /// folders behind escapes, as Android's does.
    /// </summary>
    private static string NameOfChosen(string file) =>
        Path.GetFileName(Uri.UnescapeDataString(file[(file.LastIndexOfAny(['/', '\\']) + 1)..]));

    /// <summary>
    /// Asks for words in the row the cursor is on, <paramref name="typed"/> already there: as they are typed they show in
    /// the row and go to <paramref name="changed"/>; entered, they go to <paramref name="entered"/>; cancel puts the
    /// asking away and does <paramref name="cancelled"/>.
    /// </summary>
    private void Ask(string name, string typed, Action<string> changed, Action<string> entered, Action cancelled)
    {
        ScreenLayer layer = _layer ?? throw NotShown();
        LineEdit entry = _entry = OptionsMenuLook.Entry(name, 0, 0, 0);
        (entry.Modulate, entry.MouseFilter) = (Colors.Transparent, Control.MouseFilterEnum.Ignore);
        entry.Text = typed.ToUpperInvariant();
        entry.CaretColumn = entry.Text.Length;
        entry.TextChanged += _ => changed(entry.Text);
        entry.TextSubmitted += words =>
        {
            PutEntryAway();
            entered(words);
        };
        _cancelTyping = () =>
        {
            PutEntryAway();
            cancelled();
        };
        // A controller's cancel is taken with the game's input, as a key's is not.
        entry.GuiInput += pressed =>
        {
            if (pressed is InputEventKey && pressed.IsActionPressed("ui_cancel"))
                _cancelTyping?.Invoke();
        };
        layer.AddChild(entry);
        entry.GrabFocus();
        ShowLines();
    }

    private void PutEntryAway()
    {
        _entry?.QueueFree();
        (_entry, _cancelTyping) = (null, null);
    }

    /// <summary>The repository <paramref name="typed"/> names: <c>owner/repository</c>, or GitHub's address of one.</summary>
    private static string RepositoryOf(string typed)
    {
        string repository = typed.Trim();
        foreach (string start in (string[])["https://github.com/", "http://github.com/", "github.com/"])
        {
            if (repository.StartsWith(start, StringComparison.OrdinalIgnoreCase))
                repository = repository[start.Length..];
        }

        return repository.TrimEnd('/');
    }

    /// <summary>What is said of a mod installed.</summary>
    private string Installed(InstalledMod mod) => Session.Text.Get("mods_installed", ("name", NameOf(mod.Manifest)), ("version", mod.Manifest.Version.ToUpperInvariant()));

    /// <summary>Begins <paramref name="work"/>, saying so until it ends; going back stops it by <paramref name="stop"/>, where it is given, and waits for it where not.</summary>
    private void Begin(Task<Action> work, CancellationTokenSource? stop = null)
    {
        (_work, _stop) = (work, stop);
        Tell(Done(Session.Text.Get("mods_working")));
    }

    /// <summary>Begins the work <paramref name="stoppable"/> makes of what stops it, which waits on GitHub alone: going back stops it, and leaves nothing of it.</summary>
    private void BeginStoppable(Func<CancellationToken, Task<Action>> stoppable)
    {
        var stop = new CancellationTokenSource();
        Begin(stoppable(stop.Token), stop);
    }

    /// <summary>
    /// Downloads <paramref name="mod"/>, with the bar beneath what is said that shows how far it has come (#4926), going back
    /// stopping it; then installs it, which going back waits for, as its files are written.
    /// </summary>
    private void Install(RepositoryMod mod)
    {
        _measure.Value = 0;
        _measure.Visible = true;
        var progress = new Progress<double>(done => Measure(_measure, done));
        BeginStoppable(stop => Then(ModRepository.Download(mod, GetTree(), progress, stop),
            files => Begin(Then(Task.Run(() => ModRepository.Install(Mods, mod, files)), Took))));
    }

    /// <summary>Stops <paramref name="work"/> by <paramref name="stop"/>, letting go of what it ends with, and goes back.</summary>
    private ModsMode Stop(Task<Action> work, CancellationTokenSource stop)
    {
        stop.Cancel();
        _ = work.ContinueWith(ended =>
        {
            _ = ended.Exception;
            stop.Dispose();
        }, TaskScheduler.Default);
        (_work, _stop) = (null, null);
        _measure.Visible = false;
        return GoBack();
    }

    /// <summary>
    /// Shows on <paramref name="bar"/> that the work has come <paramref name="done"/> of the way; progress told after the
    /// page has closed, as the work goes on without it, has no bar to show on and is let go.
    /// </summary>
    internal static void Measure(ProgressBar bar, double done)
    {
        if (IsInstanceValid(bar))
            bar.Value = done;
    }

    /// <summary>Does with what came of the work that ended what it asks; a failure is said and written to the log in full.</summary>
    private void Finish(Task<Action> work)
    {
        _stop?.Dispose();
        (_work, _stop) = (null, null);
        _measure.Visible = false;
        if (work.Exception is { } failed)
        {
            Exception why = failed.InnerException ?? failed;
            GD.PushError($"The mods could not be worked on: {why}");
            Changed(Failed(why));
            return;
        }

        work.Result();

        // The corner's buttons come back as the work ends, but where it begins more.
        if (_work is null)
            ShowCorner();
    }

    /// <summary>What the page shown is of.</summary>
    private string KeyShown() => _key ?? throw new InvalidOperationException($"The page {_page} is of nothing.");

    /// <summary>The mod <paramref name="id"/> as the mod shown needs it, with how it stands.</summary>
    private ModNeed NeedShown(string id) => NeedsOf(ManifestShown() ?? throw new InvalidOperationException("A NEEDS row is of no mod.")).First(need => need.Id == id);

    /// <summary>The mod offered whose details are shown.</summary>
    private RepositoryMod OfferedShown() => OfferedOf(KeyShown());

    /// <summary>The mod offered that <paramref name="key"/> names.</summary>
    private RepositoryMod OfferedOf(string key) =>
        (_offered ?? throw new InvalidOperationException("No mods offered have been read.")).FirstOrDefault(mod => KeyOf(mod) == key)
        ?? throw new KeyNotFoundException($"No mod offered is {key}.");

    /// <summary>What names a mod offered: its repository and its id, as one repository's mod is not another's.</summary>
    private static string KeyOf(RepositoryMod mod) => $"{mod.Repository}|{mod.Id}";

    /// <summary>The mod installed under <paramref name="id"/>; none where none is.</summary>
    private InstalledMod? InstalledAs(string id) => Mods.All.FirstOrDefault(mod => mod.Id == id);

    /// <summary>
    /// The rows of <paramref name="page"/>, of <paramref name="key"/>; a list with nothing in it has a row that says so,
    /// which does nothing.
    /// </summary>
    private Row[] RowsOf(Page page, string? key) => page switch
    {
        Page.Top => [new(Act.Installed), new(Act.Browse), new(Act.Repositories)],
        Page.Installed => Mods.All.Count == 0 ? [new(Act.Nothing)]
            : [.. Mods.All.OrderBy(mod => mod.Manifest.Name, StringComparer.OrdinalIgnoreCase).ThenBy(mod => mod.Id, StringComparer.Ordinal).Select(mod => new Row(Act.OpenInstalled, mod.Id))],
        Page.InstalledMod => key is { } id && Mods.Find(id) is var mod
            ? mod.Unread is not null ? [new(Act.Switch)]
            : [new(Act.Switch), .. mod.Options.Select(option => new Row(Act.SwitchOption, option.Id)), .. PagesOf(mod).Select(page => new Row(Act.OpenPage, page)), .. NeedsRows(mod.Manifest), .. AboutRows(mod.Manifest)]
            : throw new InvalidOperationException("A mod's page is of no mod."),
        Page.Browse => [new(Act.Tag), new(Act.Search), .. Found().Any() ? Found().Select(mod => new Row(Act.OpenOffered, KeyOf(mod))) : [new Row(Act.Nothing)]],
        Page.Details or Page.Preview => [new(Act.Nothing)],
        Page.Ask => [new(Act.Yes), new(Act.No)],
        Page.Offered => OfferedOf(key ?? throw new InvalidOperationException("A mod's page is of no mod.")).Manifest is var offered
            ? [.. (offered.Options ?? []).Select(option => new Row(Act.OfferedOption, option.Id)), .. NeedsRows(offered), .. AboutRows(offered)]
            : [],
        _ => [.. Repositories().Select(repository => new Row(Act.Repository, repository)), new(Act.AddRepository)],
    };

    /// <summary>A row NEEDS for each mod the mod <paramref name="manifest"/> describes needs, by its id.</summary>
    private static Row[] NeedsRows(Rebirth.Values.ModManifestData manifest) => [.. (manifest.Requires ?? []).Keys.Select(id => new Row(Act.Needs, id))];

    /// <summary>What the mod <paramref name="manifest"/> describes needs, each with how it stands by the mods installed (<see cref="ModRules.NeedsOf"/>); one held off for another game is off.</summary>
    private IReadOnlyList<ModNeed> NeedsOf(Rebirth.Values.ModManifestData manifest) =>
        ModRules.NeedsOf(manifest.Requires, id => InstalledAs(id) is { } installed ? (installed.Manifest.Version, installed.On && Mods.IsMadeForGame(installed)) : null);

    /// <summary>
    /// Whether <paramref name="mod"/> is held at OFF, as it is made for another game or something it needs could not be met
    /// by switching it on (<see cref="ModRules.HeldOff"/>).
    /// </summary>
    private bool IsHeldOff(InstalledMod mod) => mod.Unread is null && ModRules.HeldOff(mod.On, Mods.IsMadeForGame(mod), SwitchingOn(mod.Id).Mods);

    /// <summary>What switching the mod installed as <paramref name="id"/> on does: the mods it switches on, or what it needs that keeps it off (<see cref="ModRules.SwitchingOn"/>).</summary>
    private (IReadOnlyList<string>? Mods, ModNeed? Blocking) SwitchingOn(string id) => ModRules.SwitchingOn(id, Mods.All.DistinctBy(each => each.Id).ToDictionary(each => each.Id, each =>
        new ModStanding(each.Manifest.Version, each.On, each.Unread is null && Mods.IsMadeForGame(each), each.Manifest.Requires,
            each.Manifest.Api is not { } written || written == Engine.Mods.ModThings.Api, each.Manifest.Conflicts)));

    /// <summary>
    /// Switches <paramref name="mod"/> off, or on with each mod it needs that is off (<see cref="ModRules.SwitchingOn"/>);
    /// one whose manifest cannot be read, on its own, to be told of as it is laid.
    /// </summary>
    private void Switch(InstalledMod mod)
    {
        foreach (string id in mod.On || mod.Unread is not null ? [mod.Id] : SwitchingOn(mod.Id).Mods ?? [])
            Mods.Switch(id, !mod.On);
        Changed(null);
    }

    /// <summary>Whether <paramref name="mod"/> shows ON: switched on, and not held off for another game.</summary>
    private bool IsShownOn(InstalledMod mod) => mod.On && Mods.IsMadeForGame(mod);

    /// <summary>The versions <paramref name="range"/> takes, in words, as 1.1.0 OR LATER.</summary>
    private string InWords(VersionRange range) => ModRules.InWords(range, (words, given) => Session.Text.Get(words, given));

    /// <summary>The game versions the mod <paramref name="manifest"/> describes is made for, in words; as written where they are not a range.</summary>
    private string GameVersionsOf(Rebirth.Values.ModManifestData manifest)
    {
        try
        {
            return InWords(VersionRange.Parse(manifest.GameVersions));
        }
        catch (FormatException)
        {
            return manifest.GameVersions.ToUpperInvariant();
        }
    }

    /// <summary>A mod needed, with the versions of it that serve, as NEEDS LIT LAB 1.1.0 OR LATER.</summary>
    private string NeedWords(ModNeed need) => Session.Text.Get("mods_needs", ("name", NameById(need.Id)), ("versions", InWords(need.Versions)));

    /// <summary>Why <paramref name="need"/> is not met: the mod is not installed, another version of it is, or it is switched off.</summary>
    private string WhyNotMet(ModNeed need) => need.State switch
    {
        NeedState.NotInstalled => Session.Text.Get("mods_need_not_installed"),
        NeedState.OtherVersion => Session.Text.Get("mods_need_other_version", ("version", (need.Installed ?? "").ToUpperInvariant())),
        NeedState.CannotBeOn => Session.Text.Get("mods_need_cannot_be_on"),
        NeedState.CannotBeBeside => Session.Text.Get("mods_need_not_beside", ("name", NameById(need.Beside ?? ""))),
        _ => Session.Text.Get("mods_need_off"),
    };

    /// <summary>
    /// The lit lines of what is wrong with the mod <paramref name="manifest"/> describes, as the page says them beside its
    /// picture: each NEEDS not met and why, and the game versions it is made for where they do not take this one.
    /// </summary>
    private IEnumerable<string> WrongOf(Rebirth.Values.ModManifestData manifest, bool forGame) =>
    [
        .. NeedsOf(manifest).Where(need => need.State != NeedState.Met).SelectMany(need => new[] { NeedWords(need), WhyNotMet(need) }),
        .. forGame ? [] : new[]
        {
            Session.Text.Get("mods_made_for", ("versions", GameVersionsOf(manifest))),
            Session.Text.Get("mods_this_is", ("version", (_running?.Text ?? "").ToUpperInvariant())),
        },
    ];

    /// <summary>A mod's name by its id: the one installed, else the one offered, else the id.</summary>
    private string NameById(string id) => InstalledAs(id) is { } installed ? NameOf(installed.Manifest)
        : (_offered ?? []).FirstOrDefault(mod => mod.Id == id) is { } offered ? NameOf(offered.Manifest) : id.ToUpperInvariant();

    /// <summary>
    /// The corner's buttons on the page shown, each with what it does, and B BACK on every one: on the first, A OPEN and
    /// SEL IMPORT; on INSTALLED, SEL IMPORT, and A OPEN and X SWITCH on a mod; on BROWSE, A OPEN on a mod and ◀▶ CHANGE on TAG; on REPOSITORIES, A REMOVE on one the
    /// player added (which asks YES or NO first) and A ADD on ADD; on a mod installed's page, X UPDATE, lit, for a mod from a repository where a newer version is offered, or X READ AGAIN for
    /// one from a file, and Y UNINSTALL; on a mod offered's, X INSTALL where none of its id is installed or the one
    /// installed cannot be read (#5113), X UPDATE, lit, where it is newer than the one installed, and Y UNINSTALL where one is
    /// installed. UNINSTALL's and REMOVE's are A CONFIRM and B CANCEL. The pictures' page has B BACK, and L and R with which of how
    /// many is shown where there is more than one.
    /// </summary>
    private IReadOnlyList<(CornerButtons.Button Button, Act Act)> CornerOf()
    {
        var buttons = new List<(CornerButtons.Button, Act)>();
        void Add(string control, string words, Act act) => buttons.Add((new CornerButtons.Button(control, words), act));
        void AddLit(string control, string words, Act act) => buttons.Add((new CornerButtons.Button(control, words, Colour: (_pieces ?? throw NotShown()).Lit), act));
        if (_page == Page.Preview)
        {
            Add(Data.Controls.B, "menu_back", Act.Back);
            if (_previews.Count > 1)
                buttons.Add((new CornerButtons.Button(Data.Controls.L, "mods_preview_count", Data.Controls.R,
                    Said: Session.Text.Get("mods_preview_count", ("at", $"{_previewAt + 1}"), ("count", $"{_previews.Count}"))), Act.Nothing));
            return buttons;
        }

        // While work is under way the page waits for it, but for going back where that stops it.
        if (_work is not null)
        {
            if (_stop is not null)
                Add(Data.Controls.B, "menu_back", Act.Back);
            return buttons;
        }

        Add(Data.Controls.B, _page == Page.Ask ? "mods_cancel" : "menu_back", Act.Back);
        Row row = _shown.Length > 0 ? _shown[Math.Clamp(_row, 0, _shown.Length - 1)] : new(Act.Nothing);
        switch (_page)
        {
            case Page.Top:
                Add(Data.Controls.Select, "mods_import", Act.Import);
                Add(Data.Controls.A, "mods_open", Act.Open);
                break;
            case Page.Installed:
                Add(Data.Controls.Select, "mods_import", Act.Import);
                if (row.Act != Act.OpenInstalled)
                    break;
                if (!IsHeldOff(Mods.Find(Key(row))))
                    Add(Data.Controls.X, "mods_on_off", Act.SwitchListed);
                Add(Data.Controls.A, "mods_open", Act.Open);
                break;
            case Page.Browse when row.Act == Act.OpenOffered:
                Add(Data.Controls.A, "mods_open", Act.Open);
                break;
            case Page.Browse when row.Act == Act.Tag:
                buttons.Add((new CornerButtons.Button(GameAction.Left.Name, "menu_hint_change", GameAction.Right.Name), Act.Tag));
                break;
            case Page.Repositories when row.Act == Act.AddRepository || !IsProject(row.Key):
                Add(Data.Controls.A, row.Act == Act.AddRepository ? "mods_add" : "mods_remove", Act.Open);
                break;
            case Page.Ask:
                Add(Data.Controls.A, "mods_confirm", Act.Open);
                break;
            case Page.InstalledMod:
                InstalledMod mod = Mods.Find(KeyShown());
                Add(Data.Controls.Y, "mods_uninstall", Act.Uninstall);
                if (mod.Unread is not null || mod.Manifest.Source is null)
                    Add(Data.Controls.X, "mods_reload", Act.Reload);
                else if (NewerOf(mod) is not null)
                    AddLit(Data.Controls.X, "mods_update", Act.Update);
                break;
            case Page.Offered:
                RepositoryMod offered = OfferedShown();
                InstalledMod? installed = InstalledAs(offered.Id);
                if (installed is not null)
                    Add(Data.Controls.Y, "mods_uninstall", Act.Uninstall);
                if (installed is null || installed.Unread is not null)
                {
                    if (offered.IsForGame)
                        Add(Data.Controls.X, "mods_install", Act.Install);
                }
                else if (NewerThan(offered, installed))
                    AddLit(Data.Controls.X, "mods_update", Act.Update);
                break;
        }

        return buttons;
    }

    /// <summary>The id of the mod UNINSTALL asks of.</summary>
    private string UninstallingId() => _askFrom == Page.InstalledMod ? KeyShown() : OfferedShown().Id;

    /// <summary>The pages of its own <paramref name="mod"/> gives, while it is on, by their data files (#4979).</summary>
    private IEnumerable<string> PagesOf(InstalledMod mod) => Session.Content.FilesWithin(ScriptedPage.Folder).Select(file => $"{ScriptedPage.Folder}/{file}")
        .Where(page => Path.GetFullPath(Session.Content.FileOf(page)).StartsWith(mod.Folder + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase));

    /// <summary>DETAILS, and PREVIEWS where the mod <paramref name="manifest"/> describes gives previews.</summary>
    private static Row[] AboutRows(Rebirth.Values.ModManifestData manifest) =>
        [new(Act.Details), .. manifest.Previews is { Count: > 0 } ? [new Row(Act.Previews)] : Array.Empty<Row>()];

    /// <summary>The tags of the mods offered, each once, in order.</summary>
    private IReadOnlyList<string> TagsOffered() => [.. (_offered ?? []).SelectMany(mod => mod.Manifest.Tags ?? [])
        .Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.OrdinalIgnoreCase)];

    /// <summary>
    /// Whether <paramref name="offered"/> is newer than <paramref name="installed"/>, the mod of its id: never where that
    /// one came from another repository, or from none, or where the one offered is not made for this game.
    /// </summary>
    private static bool NewerThan(RepositoryMod offered, InstalledMod installed) =>
        string.Equals(installed.Manifest.Source, offered.Repository, StringComparison.OrdinalIgnoreCase) && offered.IsForGame && offered.IsNewerThan(installed);

    /// <summary>
    /// The mods offered that BROWSE lists under its TAG and FIND: all of them until a tag is chosen or something found;
    /// then those with the tag whose name, maker, id, description or a tag holds what was found. A to Z by name, as
    /// INSTALLED lists them.
    /// </summary>
    private IEnumerable<RepositoryMod> Found() => (_offered ?? []).Where(mod =>
        (_tag is null || (mod.Manifest.Tags ?? []).Contains(_tag, StringComparer.OrdinalIgnoreCase))
        && (_search.Length == 0 || new[] { mod.Manifest.Name, mod.Manifest.Author, mod.Id, mod.Manifest.Description }.Concat(mod.Manifest.Tags ?? [])
            .Any(words => words?.Contains(_search, StringComparison.OrdinalIgnoreCase) == true)))
        .OrderBy(mod => mod.Manifest.Name, StringComparer.OrdinalIgnoreCase).ThenBy(mod => mod.Id, StringComparer.Ordinal).ThenBy(mod => mod.Repository, StringComparer.OrdinalIgnoreCase);

    private static bool IsProject(string? repository) => string.Equals(repository, GitHub.Project, StringComparison.OrdinalIgnoreCase);

    /// <summary>The page of the mod the page shown is of: the one DETAILS, PICTURES or UNINSTALL was opened from, and REPOSITORIES for REMOVE; the page itself for any other.</summary>
    private Page PageOfMod() => _page switch
    {
        Page.Details or Page.Preview => _from,
        Page.Ask => _askFrom,
        _ => _page,
    };

    /// <summary>The manifest of the mod the page shown is of; none on a page of no mod.</summary>
    private Rebirth.Values.ModManifestData? ManifestShown() => PageOfMod() switch
    {
        Page.InstalledMod => Mods.Find(KeyShown()).Manifest,
        Page.Offered => OfferedShown().Manifest,
        _ => null,
    };

    /// <summary>A row as a page in the frame draws it: its name, its value at the right and the colour of it, a second value before that, whether it is held (dim), the group it heads or stands in, and whether a rule stands before it.</summary>
    private readonly record struct RowLook(string Name, string? Value = null, Color? ValueColour = null, string? Second = null, bool SecondLit = false,
        bool Held = false, string? Group = null, bool Ruled = false);

    /// <summary>
    /// What a page shows of a mod beside its rows: what its manifest says, the picture L and R turned to, which of how many
    /// pictures it is, the version an update would bring, what is wrong with it, whether it changes play, and each NEEDS met.
    /// </summary>
    private sealed record ModLook(Rebirth.Values.ModManifestData Manifest, Texture2D? Picture, int At, int Pictures, string? Update, IReadOnlyList<string> Wrong, bool ChangesPlay, IReadOnlyList<string> Met);

    /// <summary>Lays the page shown, the cursor on <paramref name="row"/>: the first under its heading in the menus' look; the pictures over the whole screen; any other in the frame.</summary>
    private void ShowRows(int row)
    {
        ScreenLayer layer = _layer ?? throw NotShown();
        _shown = RowsOf(_page, _key);
        _row = Math.Clamp(row, 0, _shown.Length - 1);
        _picture?.QueueFree();
        _picture = null;
        _heading?.QueueFree();
        _heading = null;
        _rows?.QueueFree();
        _rows = null;
        _framed?.QueueFree();
        _framed = null;
        _places.Clear();
        foreach (Control line in _lines)
            line.QueueFree();
        _lines.Clear();
        (_cursor ?? throw NotShown()).Visible = _page == Page.Top;
        if (_page != Page.Top)
        {
            if (_page == Page.Preview)
                ShowPreview();
            else
                ShowFramed();
            return;
        }

        ShowCorner();
        _heading = OptionsMenuLook.Heading(Session, _data ?? throw NotShown(), HeadingOf(Page.Top), 0, OptionsMenuLook.ScreenWidth);
        layer.AddChild(_heading);
        _rows = new MenuRows([.. _shown.Select(each => new MenuRows.Row(RowWords(each)))], OptionsMenuLook.NameX, null);
        layer.AddChild(_rows);
        PlaceCursor();
    }

    /// <summary>
    /// Draws the page shown in the pause screen's options frame (<see cref="OptionsPieces"/>), as wide as the display lets
    /// it be, from its top down to the corner's words: the path to the page at its top, over a rule; on a mod's page its
    /// name large; a mod's first picture and what its manifest says, at the right of the rows where the frame is wide, and
    /// under the name where it is not, a list showing the mod the cursor is on; the rows in the small lettering, the row
    /// chosen on a band, values at the right; and under a rule, what was said or what the row chosen does, and the entry
    /// while words are asked for and the bar while a download runs. Rows the frame has no room for scroll, marked above
    /// and below; on DETAILS, its description scrolls.
    /// </summary>
    private void ShowFramed()
    {
        ScreenLayer layer = _layer ?? throw NotShown();
        OptionsPieces pieces = _pieces ?? throw NotShown();
        _framed?.QueueFree();
        _places.Clear();
        var root = _framed = new Control { Name = "Framed", MouseFilter = Control.MouseFilterEnum.Ignore };
        layer.AddChild(root);
        layer.MoveChild(root, _measure.GetIndex());
        ShowCorner();

        const int Cell = OptionsPieces.Cell;
        Rect2 display = ScreenLayer.WholeDisplayAround(root);
        int reach = Math.Max(Middle, (int)((Middle - display.Position.X) / Cell) * Cell);
        int left = Middle - reach, width = 2 * reach, top = (int)Math.Floor(Math.Min(0, display.Position.Y));
        int height = (CornerButtons.FootWordsY(display) - FootRoom - top) / Cell * Cell, bottom = top + height - Cell - 2;
        root.AddChild(OptionsPieces.Rect("Ground", new Rect2I(left + 4, top + 4, width - 8, height - 8), Ground));
        // Its edges only: the grid the pause frame's middle holds would show through behind every row.
        NinePatchRect frame = pieces.Frame(new Rect2I(left, top, width, height));
        frame.DrawCenter = false;
        root.AddChild(frame);

        // The path, losing its start where it is too long; a mod's own pages have their name large under it instead.
        bool modPage = PageOfMod() is Page.InstalledMod or Page.Offered;
        List<string> path = [.. PathOf(_page)];
        if (modPage)
            path.RemoveAt(path.Count - 1);
        const string Between = "  >  ";
        int pathRoom = width - 2 * PathX - 2 * RowsX - 8;
        while (path.Count > 1 && OptionsPieces.WidthOf(pieces.Headings, string.Join(Between, path)) > pathRoom)
            path.RemoveAt(0);
        root.AddChild(pieces.Written("Path", Squeezed(pieces.Headings, string.Join(Between, path), pathRoom), pieces.Headings, pieces.White, left + PathX, top + PathY));
        root.AddChild(OptionsPieces.Rect("PathRule", new Rect2I(left + 8, top + RuleY, width - 16, 1), OptionsPieces.GroupWords));

        int x0 = left + RowsX, x1 = left + width - RowsEnd, y = top + RowsY;
        // The mod's picture and facts only where they are drawn: a mod offered's pictures are downloaded to be shown.
        string? heading = modPage ? HeadingOf(_page) : null;
        bool wide = width >= WideFrom && PageOfMod() != Page.Repositories;
        ModLook? mod = wide || heading is not null ? ModShown() : null;
        if (wide && (mod is not null || modPage))
        {
            int px = x1 - PictureWidth;
            AddPicture(root, mod, px, y, PictureWidth, PictureHeight);
            if (mod is not null && _page != Page.Details)
                AddFacts(root, mod, px, y + PictureHeight + 8, PictureWidth, bottom, described: modPage);
            x1 = px - RowsX;
            if (heading is not null)
            {
                AddHeading(root, heading, x0 + 4, y, x1);
                y += 24;
            }
        }
        else if (heading is not null)
        {
            AddHeading(root, heading, x0 + 4, y, x1);
            y += 20;
            int px = x0 + 4, fx = px + SmallPictureWidth + 8;
            AddPicture(root, mod, px, y, SmallPictureWidth, SmallPictureHeight);
            int factsEnd = mod is null ? y : AddFacts(root, mod, fx, y, x1 - fx, bottom, described: false);
            y = Math.Max(y + SmallPictureHeight, factsEnd) + 8;
        }

        // The rows that fit above the words under them, the one chosen as near their middle as the rows let it be.
        bool details = _page == Page.Details;
        IReadOnlyList<RowLook> looks = details ? DetailLooks() : [.. _shown.Select((each, at) => LookOf(each, at))];
        int chosen = details ? -1 : _row;
        string words = details ? (ManifestShown()?.Description ?? "").ToUpperInvariant() : _said ?? RowAbout(_shown[_row]) ?? "";
        IReadOnlyList<string> lines = OptionsPieces.Wrapped(pieces.Rows, words, x1 - x0 - 12);
        int asked = _measure.Visible ? 1 : 0;
        int wordsRoom = details ? 2 * WordsStep + 10 : lines.Count + asked > 0 ? (lines.Count + asked) * WordsStep + 10 : 0;
        int fit = looks.Count, first;
        while (true)
        {
            first = Math.Clamp(chosen - fit / 2, 0, looks.Count - fit);
            if (fit <= 1 || HeightOf(looks, first, fit) <= bottom - y - wordsRoom)
                break;
            fit--;
        }

        int at = y;
        for (int j = 0; j < fit; j++)
        {
            int i = first + j;
            RowLook look = looks[i];
            if (look.Ruled && j > 0)
            {
                at += RuleRoom;
                root.AddChild(OptionsPieces.Rect($"Rule{i}", new Rect2I(x0 - 2, at - 4, x1 - x0 + 6, 1), OptionsPieces.Rule));
            }

            if (look.Group is { } group && (j == 0 || looks[i - 1].Group != group))
            {
                at += j > 0 ? GroupGap : 0;
                pieces.AddGroupHeading(root, group, x0 + 4, at, x1 + 2);
                at += GroupRoom;
            }

            var place = new Rect2I(x0 - 2, at - 2, x1 - x0 + 6, RowStep);
            if (!details)
                _places[i] = place;
            if (i == chosen)
                root.AddChild(OptionsPieces.Rect("Band", place, OptionsPieces.Band));
            AddRow(root, look, i == chosen, x0, x1, at, i);
            at += RowStep;
        }

        // Under a rule, the words; DETAILS shows as much of its description as fits, from where it was scrolled to.
        bool above = first > 0, below = first + fit < looks.Count;
        if (details)
        {
            int room = Math.Max(1, (bottom - at - 8) / WordsStep);
            _detailsAt = Math.Clamp(_detailsAt, 0, Math.Max(0, lines.Count - room));
            (above, below) = (_detailsAt > 0, _detailsAt + room < lines.Count);
            lines = [.. lines.Skip(_detailsAt).Take(room)];
        }

        if (lines.Count + asked > 0)
            root.AddChild(OptionsPieces.Rect("WordsRule", new Rect2I(x0 - 2, at + 1, x1 - x0 + 6, 1), OptionsPieces.Rule));
        for (int k = 0; k < lines.Count; k++)
            root.AddChild(pieces.Written($"Line{k}", lines[k], pieces.Rows, pieces.Dim, x0 + 4, at + 8 + k * WordsStep));
        int after = at + 8 + lines.Count * WordsStep;
        if (_entry is { } entry && _places.TryGetValue(_row, out Rect2 asking))
            (entry.Position, entry.Size) = (asking.Position, asking.Size);

        (_measure.Position, _measure.Size) = (new Vector2(x0 + 4, after), new Vector2(x1 - x0 - 8, MeasureHeight));
        int middle = (x0 + x1) / 2;
        if (above)
            AddMark(root, OptionsPieces.ScrollUp, middle, details ? at + 1 : y - 8);
        if (below)
            AddMark(root, OptionsPieces.ScrollDown, middle, details ? after - 4 : at + 1);
    }

    /// <summary>How tall <paramref name="count"/> rows of <paramref name="looks"/> from <paramref name="first"/> stand, with the rules and the groups' headings among them.</summary>
    private static int HeightOf(IReadOnlyList<RowLook> looks, int first, int count)
    {
        int height = 0;
        for (int j = 0; j < count; j++)
        {
            RowLook look = looks[first + j];
            height += RowStep + (look.Ruled && j > 0 ? RuleRoom : 0);
            if (look.Group is not null && (j == 0 || looks[first + j - 1].Group != look.Group))
                height += (j > 0 ? GroupGap : 0) + GroupRoom;
        }

        return height;
    }

    /// <summary>
    /// Writes <paramref name="look"/>, row <paramref name="at"/>, its top at <paramref name="y"/> between
    /// <paramref name="x0"/> and <paramref name="x1"/>: its name lit where it is chosen and dim where it is held; its value
    /// at the right, ON green, lit where the row is chosen; a second value before it, lit where it is an update.
    /// </summary>
    private void AddRow(Control root, RowLook look, bool chosen, int x0, int x1, int y, int at)
    {
        OptionsPieces pieces = _pieces ?? throw NotShown();
        int end = x1;
        if (look.Value is { } value)
        {
            int room = Math.Max((x1 - x0) / 2, x1 - x0 - 16 - OptionsPieces.WidthOf(pieces.Rows, look.Name));
            value = Squeezed(pieces.Rows, value, room);
            Color colour = look.Held ? pieces.Dim : look.ValueColour == OptionsPieces.On ? OptionsPieces.On : chosen ? pieces.Lit : look.ValueColour ?? pieces.White;
            end = x1 - OptionsPieces.WidthOf(pieces.Rows, value);
            root.AddChild(pieces.Written($"Value{at}", value, pieces.Rows, colour, end, y));
        }

        if (look.Second is { } second)
        {
            end = x1 - 28 - OptionsPieces.WidthOf(pieces.Rows, second);
            root.AddChild(pieces.Written($"Second{at}", second, pieces.Rows, look.SecondLit ? pieces.Lit : pieces.Dim, end, y));
        }

        Color named = look.Held ? pieces.Dim : chosen ? pieces.Lit : pieces.White;
        root.AddChild(pieces.Written($"Name{at}", Squeezed(pieces.Rows, look.Name, end - x0 - 12), pieces.Rows, named, x0 + 4, y));
    }

    /// <summary>A scroll mark of <paramref name="rows"/>, its middle at <paramref name="x"/>, on black that cuts the line at <paramref name="y"/> under it.</summary>
    private void AddMark(Control root, string[] rows, int x, int y)
    {
        OptionsPieces pieces = _pieces ?? throw NotShown();
        int markX = x - rows[0].Length / 2;
        root.AddChild(OptionsPieces.Rect("Cut", new Rect2I(markX - 2, y - 1, rows[0].Length + 4, rows.Length), Colors.Black));
        root.AddChild(pieces.Dots("Mark", rows, markX, y - 1));
    }

    /// <summary>A mod's page's heading, its name, in the large lettering at (<paramref name="x"/>, <paramref name="y"/>), shortened to end by <paramref name="end"/>.</summary>
    private static void AddHeading(Control root, string heading, int x, int y, int end) =>
        root.AddChild(OptionsMenuLook.Words("Heading", Shortened(heading, (end - x) / OptionsMenuLook.CellWidth), OptionsMenuLook.Lettering.Large, x, y));

    /// <summary>
    /// A mod's picture L and R turned to, filling <paramref name="width"/> by <paramref name="height"/> at
    /// (<paramref name="x"/>, <paramref name="y"/>) inside a rule, NO PICTURE where it has none, or none yet; over its foot,
    /// where the mod has more than one, a strip with L at its left, which of how many it is in its middle and R at its right.
    /// </summary>
    private void AddPicture(Control root, ModLook? mod, int x, int y, int width, int height)
    {
        OptionsPieces pieces = _pieces ?? throw NotShown();
        root.AddChild(OptionsPieces.Rect("PictureEdge", new Rect2I(x - 1, y - 1, width + 2, height + 2), OptionsPieces.Rule));
        root.AddChild(OptionsPieces.Rect("PictureGround", new Rect2I(x, y, width, height), Colors.Black));
        if (mod?.Picture is { } picture)
        {
            root.AddChild(new TextureRect
            {
                Name = "Picture", Texture = picture, TextureFilter = CanvasItem.TextureFilterEnum.Linear, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered, Position = new Vector2(x, y), Size = new Vector2(width, height),
                MouseFilter = Control.MouseFilterEnum.Ignore,
            });
        }
        else
        {
            string none = Session.Text.Get("mods_no_picture");
            root.AddChild(pieces.Written("NoPicture", none, pieces.Headings, pieces.Dim, x + (width - OptionsPieces.WidthOf(pieces.Headings, none)) / 2, y + height / 2 - 4));
        }

        if (mod is not { Pictures: > 1 })
            return;
        int strip = y + height - StripHeight;
        root.AddChild(OptionsPieces.Rect("Strip", new Rect2I(x, strip, width, StripHeight), new Color(0, 0, 0, 0.8f)));
        string count = Session.Text.Get("mods_preview_count", ("at", $"{mod.At + 1}"), ("count", $"{mod.Pictures}"));
        root.AddChild(pieces.Written("Count", count, pieces.Headings, pieces.White, x + (width - OptionsPieces.WidthOf(pieces.Headings, count)) / 2, strip + 1));
        TitleMark mark = CornerButtons.MarkNow();
        foreach ((string control, bool left) in new[] { (Data.Controls.L, true), (Data.Controls.R, false) })
        {
            (Node2D cap, Rect2 area, _) = CornerButtons.Lay(Session, _lettering, null, control, "", mark, 0, strip + 1);
            cap.Position = new Vector2(left ? x + 2 - area.Position.X : x + width - 2 - area.End.X + CornerButtons.MarkGap, 0);
            root.AddChild(cap);
        }
    }

    /// <summary>
    /// Writes what <paramref name="mod"/>'s manifest says from (<paramref name="x"/>, <paramref name="y"/>), wrapped to
    /// <paramref name="width"/> and down to <paramref name="bottom"/>: where <paramref name="described"/>, what it does in
    /// three lines at most; its version and maker; the version an update brings, lit; what is wrong with it, lit; and that
    /// it changes play. Gives where the words end down.
    /// </summary>
    private int AddFacts(Control root, ModLook mod, int x, int y, int width, int bottom, bool described)
    {
        const int Most = 3;
        OptionsPieces pieces = _pieces ?? throw NotShown();
        var facts = new List<(string Words, Color Colour)>();
        if (described && mod.Manifest.Description is { Length: > 0 } description)
        {
            IReadOnlyList<string> said = OptionsPieces.Wrapped(pieces.Rows, description.ToUpperInvariant(), width);
            for (int at = 0; at < Math.Min(said.Count, Most); at++)
                facts.Add((at == Most - 1 && said.Count > Most ? Squeezed(pieces.Rows, $"{said[at]} {said[at + 1]}", width) : said[at], pieces.White));
            facts.Add(("", pieces.White));
        }

        string version = mod.Manifest.Version.ToUpperInvariant();
        facts.Add((mod.Manifest.Author is { Length: > 0 } author ? $"{version}  {Session.Text.Get("mods_author", ("author", author.ToUpperInvariant()))}" : version, pieces.Dim));
        if (mod.Update is { } update)
            facts.Add((Session.Text.Get("mods_update_offered", ("name", update.ToUpperInvariant())), pieces.Lit));
        facts.AddRange(mod.Wrong.Select(wrong => (wrong, pieces.Lit)));
        if (mod.ChangesPlay)
            facts.Add((Session.Text.Get("mods_changes_play"), pieces.White));
        facts.AddRange(mod.Met.Select(met => (met, pieces.White)));
        foreach ((string words, Color colour) in facts)
        {
            if (words.Length == 0)
            {
                y += 4;
                continue;
            }

            foreach (string line in OptionsPieces.Wrapped(pieces.Rows, words, width))
            {
                if (y + OptionsPieces.Cell > bottom)
                    return y;
                root.AddChild(pieces.Written("Fact", line, pieces.Rows, colour, x, y));
                y += WordsStep;
            }
        }

        return y;
    }

    /// <summary>The mod the page shown is of, or on INSTALLED and BROWSE the one the cursor is on, BROWSE's first while it is on TAG or FIND; none on REPOSITORIES, or a list with none.</summary>
    private ModLook? ModShown()
    {
        Row row = _shown[_row];
        return PageOfMod() switch
        {
            Page.Installed => row.Act == Act.OpenInstalled ? LookOf(Mods.Find(Key(row))) : null,
            Page.Browse => row.Act == Act.OpenOffered ? LookOf(OfferedOf(Key(row))) : Found().FirstOrDefault() is { } found ? LookOf(found) : null,
            Page.Repositories => null,
            _ => PageOfMod() == Page.InstalledMod ? LookOf(Mods.Find(KeyShown())) : LookOf(OfferedShown()),
        };
    }

    /// <summary>
    /// What a page shows of <paramref name="mod"/>, installed: that it is set aside, as it is wrong, each mod it needs that
    /// is not there and why, the game versions it is made for where they do not take this game, and each NEEDS that is met.
    /// </summary>
    private ModLook LookOf(InstalledMod mod)
    {
        bool aside = IsSetAside(mod);
        bool forGame = Mods.IsMadeForGame(mod);
        (Texture2D? picture, int at, int count) = PictureOf(mod);
        return new ModLook(mod.Manifest, picture, at, count, NewerOf(mod)?.Manifest.Version,
            [.. aside ? [Session.Text.Get("mods_failed", ("why", WhyAside(mod)))] : Array.Empty<string>(), .. WrongOf(mod.Manifest, forGame)], mod.ChangesPlay, MetOf(mod.Manifest));
    }

    /// <summary>
    /// What a page shows of <paramref name="offered"/>: the version it brings where it is newer than the one installed, each
    /// mod it needs that is not there, the game versions it is made for where it is not for this game, and each NEEDS met.
    /// </summary>
    private ModLook LookOf(RepositoryMod offered)
    {
        (Texture2D? picture, int at, int count) = PictureOf(offered);
        return new(offered.Manifest, picture, at, count, InstalledAs(offered.Id) is { } installed && NewerThan(offered, installed) ? offered.Manifest.Version : null,
            [.. WrongOf(offered.Manifest, offered.IsForGame)], false, MetOf(offered.Manifest));
    }

    /// <summary>Each NEEDS of the mod <paramref name="manifest"/> describes that is met, with the versions it takes.</summary>
    private IReadOnlyList<string> MetOf(Rebirth.Values.ModManifestData manifest) => [.. NeedsOf(manifest).Where(need => need.State == NeedState.Met).Select(NeedWords)];

    /// <summary>The mod offered that is a newer version of <paramref name="mod"/>, of the mods offered read so far; none where none is.</summary>
    private RepositoryMod? NewerOf(InstalledMod mod) => (_offered ?? []).FirstOrDefault(offered => offered.Id == mod.Id && NewerThan(offered, mod));

    /// <summary>Which picture of how many the mod of <paramref name="key"/>, with <paramref name="count"/>, shows: the one L and R turned to, its first where it was not the mod they turned.</summary>
    private int PictureAt(string key, int count)
    {
        if (_pictureOf != key)
            (_pictureOf, _pictureAt) = (key, 0);
        return count == 0 ? 0 : (_pictureAt % count + count) % count;
    }

    /// <summary>The picture of <paramref name="mod"/>, installed, L and R turned to, read once, which it is and of how many; none where it has none or it cannot be read.</summary>
    private (Texture2D? Picture, int At, int Count) PictureOf(InstalledMod mod)
    {
        IReadOnlyList<string> paths = mod.Unread is null ? mod.Manifest.Previews ?? [] : [];
        int at = PictureAt(mod.Id, paths.Count);
        if (paths.Count == 0)
            return (null, 0, 0);
        if (!_pictures.TryGetValue((mod.Id, at), out Texture2D? picture))
        {
            try
            {
                picture = ImageTexture.CreateFromImage(PreviewOf(mod, paths[at]));
            }
            catch (ContentException)
            {
                picture = null;
            }

            _pictures[(mod.Id, at)] = picture;
        }

        return (picture, at, paths.Count);
    }

    /// <summary>
    /// The picture of <paramref name="offered"/> L and R turned to, once its pictures are brought, which this begins; which
    /// it is and of how many, as its manifest counts them until they are brought; none until then, or where it has none.
    /// </summary>
    private (Texture2D? Picture, int At, int Count) PictureOf(RepositoryMod offered)
    {
        string key = KeyOf(offered);
        if (offered.Manifest.Previews is not { Count: > 0 } paths)
            return (null, PictureAt(key, 0), 0);
        if (!_offeredPreviews.TryGetValue(key, out IReadOnlyList<Image>? brought))
        {
            Bring(offered);
            return (null, PictureAt(key, paths.Count), paths.Count);
        }

        int at = PictureAt(key, brought.Count);
        if (brought.Count == 0)
            return (null, 0, 0);
        if (!_pictures.TryGetValue((key, at), out Texture2D? picture))
            picture = _pictures[(key, at)] = ImageTexture.CreateFromImage(brought[at]);
        return (picture, at, brought.Count);
    }

    /// <summary>Begins bringing the pictures of <paramref name="offered"/> quietly, unless they are being brought already.</summary>
    private void Bring(RepositoryMod offered) =>
        _bringing.TryAdd(KeyOf(offered), ModRepository.Previews(offered, GetTree()));

    /// <summary>Takes the pictures brought for the mod of <paramref name="key"/>, none where they could not be, and draws the page again.</summary>
    private void Brought(string key, Task<IReadOnlyList<Image>> bringing)
    {
        _bringing.Remove(key);
        _offeredPreviews[key] = bringing.IsCompletedSuccessfully ? bringing.Result : [];
        if (_page is not (Page.Top or Page.Preview) && _work is null && _entry is null)
            ShowFramed();
    }

    /// <summary>
    /// The path to <paramref name="page"/> from the first page: MODS, then each page on the way, its own heading last,
    /// as a mod's page is MODS &gt; INSTALLED &gt; its name.
    /// </summary>
    private IEnumerable<string> PathOf(Page page) => page switch
    {
        Page.Top => [HeadingOf(page)],
        Page.Installed or Page.Browse or Page.Repositories => [.. PathOf(Page.Top), HeadingOf(page)],
        Page.InstalledMod => [.. PathOf(Page.Installed), HeadingOf(page)],
        Page.Offered => [.. PathOf(Page.Browse), HeadingOf(page)],
        Page.Ask => [.. PathOf(_askFrom), HeadingOf(page)],
        _ => [.. PathOf(_from), HeadingOf(page)],
    };

    /// <summary>The heading of <paramref name="page"/>: a mod's page's is the mod's name.</summary>
    private string HeadingOf(Page page) => page switch
    {
        Page.Top => Session.Text.Get("mods_heading"),
        Page.Installed => Session.Text.Get("mods_installed_list"),
        Page.Browse => Session.Text.Get("mods_browse"),
        Page.Repositories => Session.Text.Get("mods_repositories"),
        Page.InstalledMod => NameOf(Mods.Find(KeyShown()).Manifest),
        Page.Offered => NameOf(OfferedShown().Manifest),
        Page.Details => Session.Text.Get("mods_details"),
        Page.Ask => Session.Text.Get(_askFrom == Page.Repositories ? "mods_remove_heading" : "mods_uninstall_heading"),
        _ => Session.Text.Get("mods_previews"),
    };

    /// <summary>The words a row of the first page is named by.</summary>
    private string RowWords(Row row) => Session.Text.Get(row.Act switch
    {
        Act.Installed => "mods_installed_list",
        Act.Browse => "mods_browse",
        _ => "mods_repositories",
    });

    /// <summary>
    /// How a row of a page in the frame is drawn: a mod installed with ON or OFF, and its version before it, or the
    /// version an update brings, lit; a mod offered with its version, INSTALLED, or the version an update brings, lit,
    /// a rule before the first; a repository with how many mods it offers; the mod's settings, and its own pages, what
    /// it needs, DETAILS and PICTURES, under their groups' headings; a list's row that says it has nothing, dim.
    /// </summary>
    private RowLook LookOf(Row row, int at)
    {
        OptionsPieces pieces = _pieces ?? throw NotShown();
        string Words(string key) => Session.Text.Get(key);
        string group = Words("mods_group_mod");
        bool afterFind = at > 0 && _shown[at - 1].Act == Act.Search;
        switch (row.Act)
        {
            case Act.OpenInstalled:
                InstalledMod mod = Mods.Find(Key(row));
                RepositoryMod? newer = NewerOf(mod);
                if (IsSetAside(mod))
                    return new(NameOf(mod.Manifest), Words("mods_set_aside"), pieces.Lit);
                return new(NameOf(mod.Manifest), OnOff(IsShownOn(mod)), OnColour(IsShownOn(mod)),
                    newer is null ? mod.Manifest.Version.ToUpperInvariant() : Session.Text.Get("mods_update_offered", ("name", newer.Manifest.Version.ToUpperInvariant())), newer is not null);
            case Act.OpenOffered:
                RepositoryMod offered = OfferedOf(Key(row));
                InstalledMod? installed = InstalledAs(offered.Id);
                return installed is null && !offered.IsForGame ? new(NameOf(offered.Manifest), Session.Text.Get("mods_not_for", ("version", (_running?.Text ?? "").ToUpperInvariant())), pieces.Lit, Ruled: afterFind)
                    : installed is null ? new(NameOf(offered.Manifest), offered.Manifest.Version.ToUpperInvariant(), pieces.Dim, Ruled: afterFind)
                    : NewerThan(offered, installed) ? new(NameOf(offered.Manifest), Session.Text.Get("mods_update_offered", ("name", offered.Manifest.Version.ToUpperInvariant())), pieces.Lit, Ruled: afterFind)
                    : new(NameOf(offered.Manifest), Words("mods_installed_list"), Ruled: afterFind);
            case Act.Switch:
                InstalledMod switched = Mods.Find(KeyShown());
                return IsSetAside(switched) ? new(Words("mods_switched_on"), Words("mods_set_aside"), pieces.Lit)
                    : new(Words("mods_switched_on"), OnOff(IsShownOn(switched)), OnColour(IsShownOn(switched)), Held: IsHeldOff(switched));
            case Act.SwitchOption:
                InstalledOption option = OptionOf(row);
                return new(option.Name.ToUpperInvariant(), OnOff(option.On), OnColour(option.On), Held: !IsLive(Mods.Find(KeyShown())), Group: Words("menu_options"));
            case Act.OfferedOption:
                Rebirth.Values.ModOptionData offeredOption = OfferedOptionOf(row);
                return new(offeredOption.Name.ToUpperInvariant(), OnOff(offeredOption.On), Held: true, Group: Words("menu_options"));
            case Act.OpenPage:
                return new(ScriptedScreen.Read(Session.Content, Key(row)).Name.ToUpperInvariant(), Group: group);
            case Act.Needs:
                ModNeed need = NeedShown(Key(row));
                return new(NeedWords(need), Held: need.State == NeedState.Met, Group: group);
            case Act.Details:
                return new(Words("mods_details"), Group: group);
            case Act.Previews:
                return new(Words("mods_previews"), Group: group);
            case Act.Tag:
                return new(Words("mods_tag"), (_tag ?? Words("mods_all")).ToUpperInvariant());
            case Act.Search:
                return new(Words("mods_find"), $"{(_entry is { } searching ? searching.Text : _search.ToUpperInvariant())}_");
            case Act.Repository:
                int offers = (_offered ?? []).Count(each => string.Equals(each.Repository, Key(row), StringComparison.OrdinalIgnoreCase));
                if (_offered is not null && _notFound.Contains(Key(row)))
                    return new(Key(row).ToUpperInvariant(), Words("mods_not_found"), pieces.Lit);
                return new(Key(row).ToUpperInvariant(), _offered is null ? null
                    : offers == 1 ? Words("mods_repository_mod") : Session.Text.Get("mods_repository_mods", ("count", $"{offers}")), pieces.Dim);
            case Act.AddRepository:
                return _entry is { } typing ? new(Words("mods_add"), $"{typing.Text}_", Ruled: true)
                    : new(Words("mods_add"), Words("mods_owner_name"), pieces.Dim, Ruled: true);
            case Act.Yes:
                return new(Words("title_menu_yes"));
            case Act.No:
                return new(Words("title_menu_no"));
            default:
                return new(Words(_page == Page.Installed ? "mods_none" : _reading is not null ? "mods_working" : "mods_found_none"), Held: true, Ruled: afterFind);
        }
    }

    /// <summary>The colour of ON or OFF: ON green.</summary>
    private Color OnColour(bool on) => on ? OptionsPieces.On : (_pieces ?? throw NotShown()).White;

    /// <summary>What a row of a page in the frame does, said under the rows while the cursor is on it; none where nothing need be said.</summary>
    private string? RowAbout(Row row) => row.Act switch
    {
        Act.OpenInstalled => Mods.Find(Key(row)) is var mod && IsSetAside(mod)
            ? $"{Session.Text.Get("mods_failed", ("why", WhyAside(mod)))}." : mod.Manifest.Description?.ToUpperInvariant(),
        Act.OpenOffered => OfferedOf(Key(row)).Manifest.Description?.ToUpperInvariant(),
        Act.Switch when IsSetAside(Mods.Find(KeyShown())) => Session.Text.Get("mods_failed_held", ("why", WhyAside(Mods.Find(KeyShown())))),
        Act.Switch when !Mods.IsMadeForGame(Mods.Find(KeyShown())) => Session.Text.Get("mods_held_game",
            ("versions", GameVersionsOf(Mods.Find(KeyShown()).Manifest)), ("version", (_running?.Text ?? "").ToUpperInvariant())),
        Act.Switch => SwitchingOn(KeyShown()).Blocking is { } unmet && IsHeldOff(Mods.Find(KeyShown()))
            ? Session.Text.Get("mods_held_needs", ("name", NameById(unmet.Id)), ("versions", InWords(unmet.Versions)), ("why", WhyNotMet(unmet)))
            : Session.Text.Get("mods_about_switch"),
        Act.SwitchOption => IsLive(Mods.Find(KeyShown())) ? OptionOf(row).Description?.ToUpperInvariant()
            : Session.Text.Get(IsSetAside(Mods.Find(KeyShown())) ? "mods_option_locked_aside" : "mods_option_locked_off"),
        Act.OfferedOption => InstalledAs(OfferedShown().Id) is not null ? Session.Text.Get("mods_option_on_its_page")
            : string.Join(" ", new[] { OfferedOptionOf(row).Description?.ToUpperInvariant(), Session.Text.Get("mods_option_once_installed") }.Where(words => !string.IsNullOrEmpty(words))),
        Act.Needs => NeedShown(Key(row)) is { State: not NeedState.Met } unmet ? $"{WhyNotMet(unmet)}." : null,
        Act.Details => Session.Text.Get("mods_about_details"),
        Act.Previews => Session.Text.Get("mods_about_pictures"),
        Act.Tag => Session.Text.Get("mods_about_tag"),
        Act.Search => Session.Text.Get("mods_about_find"),
        Act.Repository when _offered is not null && _notFound.Contains(Key(row)) => Session.Text.Get("mods_nothing_at", ("repository", Key(row).ToUpperInvariant())),
        Act.Repository => Session.Text.Get(IsProject(row.Key) ? "mods_about_project" : "mods_about_repository"),
        Act.AddRepository => Session.Text.Get("mods_about_add"),
        Act.Yes when _askFrom == Page.Repositories => Session.Text.Get("mods_about_remove_yes", ("repository", KeyShown().ToUpperInvariant())),
        Act.Yes => Session.Text.Get("mods_about_yes", ("name", NameOf(Mods.Find(UninstallingId()).Manifest))),
        Act.No => Session.Text.Get("mods_about_keep"),
        Act.Nothing when _page == Page.Installed => Session.Text.Get("mods_about_none"),
        Act.Nothing when _page == Page.Browse => _offered is null ? _readFailed : Session.Text.Get("mods_about_found_none"),
        _ => null,
    };

    private static string Key(Row row) => row.Key ?? throw new InvalidOperationException($"A row {row.Act} names nothing.");

    /// <summary>
    /// The rows of DETAILS, a table with no row to choose: the mod's version, its maker, the game versions it is made
    /// for, the repository it is from, its tags, the mods it needs (lit where one is missing) and those it cannot be
    /// beside, each where it names any; and that it changes play (which TAS SYNC sets aside) where it is installed and does.
    /// </summary>
    private IReadOnlyList<RowLook> DetailLooks()
    {
        OptionsPieces pieces = _pieces ?? throw NotShown();
        Rebirth.Values.ModManifestData manifest = ManifestShown() ?? throw new InvalidOperationException("A mod's details are of no mod.");
        var looks = new List<RowLook>();
        void Add(string key, string? value, bool wrong = false)
        {
            if (value is { Length: > 0 })
                looks.Add(new(Session.Text.Get(key), value.ToUpperInvariant(), wrong ? pieces.Lit : pieces.Dim));
        }

        IReadOnlyList<ModNeed> needs = NeedsOf(manifest);
        bool forGame = _from == Page.InstalledMod ? Mods.IsMadeForGame(Mods.Find(KeyShown())) : OfferedShown().IsForGame;
        Add("mods_detail_version", manifest.Version);
        Add("mods_detail_by", manifest.Author);
        Add("mods_detail_game", GameVersionsOf(manifest), wrong: !forGame);
        Add("mods_detail_from", manifest.Source);
        Add("mods_detail_tags", string.Join(", ", manifest.Tags ?? []));
        Add("mods_detail_needs", string.Join(", ", needs.Select(need => $"{NameById(need.Id)} {InWords(need.Versions)}")), wrong: needs.Any(need => need.State != NeedState.Met));
        Add("mods_detail_not_with", string.Join(", ", (manifest.Conflicts ?? []).Select(NameById)));
        if (_from == Page.InstalledMod && Mods.Find(KeyShown()).ChangesPlay)
            looks.Add(new(Session.Text.Get("mods_changes_play")));
        return looks;
    }

    /// <summary>The preview picture at <paramref name="path"/> in <paramref name="mod"/>, installed.</summary>
    /// <exception cref="ContentException">It is not there, or is no PNG.</exception>
    private static Image PreviewOf(InstalledMod mod, string path)
    {
        try
        {
            return ModRepository.PictureOf(File.ReadAllBytes(Path.Combine(mod.Folder, path)), path);
        }
        catch (Exception wrong) when (wrong is IOException or InvalidDataException)
        {
            throw new ContentException(path, wrong.Message, wrong) { InMod = new ModPlace(mod.Folder, path, 0) };
        }
    }

    /// <summary>Shows <paramref name="pictures"/>, the previews of the mod shown, from the one L and R turned to; with none, says so and stays.</summary>
    private void OpenPreviews(IReadOnlyList<Image> pictures)
    {
        // Pictures that could not be brought leave the page as it is, saying so.
        if (pictures.Count == 0)
        {
            Say(Session.Text.Get("mods_no_picture"));
            return;
        }

        (_from, _previews, _previewAt) = (_page, pictures, Math.Clamp(ModShown()?.At ?? 0, 0, pictures.Count - 1));
        Open(Page.Preview, _key, 0);
    }

    /// <summary>
    /// On the page of a mod's previews, goes back by the corner's BACK; shows the one before by L, a tap on the corner's L,
    /// or a swipe or press the other way, and the next by R, a press, any other tap or a swipe; the mod's page then shows
    /// the one shown last.
    /// </summary>
    private ModsMode StepPreview(GameInput input)
    {
        CornerButtons corner = _corner ?? throw NotShown();
        if (corner.Pressed(input, Data.Controls.B))
            return GoBack();
        int by = corner.TapsMark(input, Data.Controls.L) ? -1
            : input.WasPressed(Data.Actions.MenuPageRight) || input.WasAsked(GameAction.MenuRight) || input.WasAsked(GameAction.MenuDown)
            || input.WasPressed(GameAction.Confirm) || input.Pointer.Tapped || input.Pointer.Swiped == Swipe.Left ? 1
            : input.WasPressed(Data.Actions.MenuPageLeft) || input.WasAsked(GameAction.MenuLeft) || input.WasAsked(GameAction.MenuUp)
            || input.Pointer.Swiped == Swipe.Right ? -1 : 0;
        if (by == 0 || _previews.Count < 2)
            return this;
        Sound(menu => menu.MoveSound);
        _pictureAt = _previewAt = (_previewAt + by + _previews.Count) % _previews.Count;
        ShowPreview();
        return this;
    }

    /// <summary>
    /// Shows the preview picture reached over the whole screen, as it is or enlarged the most whole number of times that
    /// fits, one larger than the screen by its middle; the corner says which of how many it is.
    /// </summary>
    private void ShowPreview()
    {
        ScreenLayer layer = _layer ?? throw NotShown();
        ShowCorner();
        Image image = _previews[_previewAt];
        int times = Math.Max(1, Math.Min(OptionsMenuLook.ScreenWidth / image.GetWidth(), OptionsMenuLook.ScreenHeight / image.GetHeight()));
        Vector2I size = image.GetSize() * times;
        // Turning to another picture shows it in the place of the one before.
        if (_picture is null)
        {
            _picture = new TextureRect
            {
                Name = "Preview", TextureFilter = CanvasItem.TextureFilterEnum.Nearest, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.Scale,
            };
            layer.AddChild(_picture);
        }

        (_picture.Texture, _picture.Size) = (ImageTexture.CreateFromImage(image), size);
        _picture.Position = new Vector2((OptionsMenuLook.ScreenWidth - size.X) / 2, (OptionsMenuLook.ScreenHeight - size.Y) / 2);
    }

    /// <summary>The option of the mod offered shown that <paramref name="row"/> names.</summary>
    private Rebirth.Values.ModOptionData OfferedOptionOf(Row row) => (OfferedShown().Manifest.Options ?? []).FirstOrDefault(option => option.Id == Key(row))
        ?? throw new KeyNotFoundException($"The mod offered \"{OfferedShown().Id}\" has no option \"{Key(row)}\".");

    /// <summary>
    /// What is wrong with <paramref name="mod"/>, set aside, in a line without its last full stop: in the game's words
    /// where its failure names them, else the first line of the failure's own; none where it has no failure.
    /// </summary>
    private string WhyAside(InstalledMod mod) =>
        ((mod.Unread ?? Mods.AllSetAside.FirstOrDefault(wrong => wrong.Mod == mod.Id)) is not { } failure ? ""
        : failure.Words is { } words ? Session.Text.Get(words.Name, [.. words.Given.Select(given => (given.Item1, given.Item2.ToUpperInvariant()))])
        : (failure.Problem ?? "").Split('\n')[0].ToUpperInvariant()).TrimEnd('.');

    /// <summary>Whether <paramref name="mod"/> is set aside: it cannot be read, or something in it is wrong.</summary>
    private bool IsSetAside(InstalledMod mod) => mod.Unread is not null || Mods.AllSetAside.Any(wrong => wrong.Mod == mod.Id);

    /// <summary>Whether <paramref name="mod"/> is played with, so its settings may change: switched on and not set aside.</summary>
    private bool IsLive(InstalledMod mod) => IsShownOn(mod) && !IsSetAside(mod);

    /// <summary>The option of the mod shown that <paramref name="row"/> names.</summary>
    private InstalledOption OptionOf(Row row) => Mods.Find(KeyShown()).Options.FirstOrDefault(option => option.Id == Key(row))
        ?? throw new KeyNotFoundException($"The mod \"{KeyShown()}\" has no option \"{Key(row)}\".");

    private string OnOff(bool on) => Session.Text.Get(on ? "menu_on" : "menu_off");

    /// <summary>A mod's name as the page shows it, in capitals, as the lettering draws them.</summary>
    private static string NameOf(Rebirth.Values.ModManifestData manifest) => manifest.Name.ToUpperInvariant();

    /// <summary>
    /// A name in <paramref name="letters"/> characters: whole where it fits, else as many of its whole words as fit with
    /// "..." after them, so that no word is cut into another; a first word longer than the room is cut, with "...".
    /// </summary>
    private static string Shortened(string name, int letters)
    {
        if (name.Length <= letters)
            return name;
        const string Cut = "...";
        int room = letters - Cut.Length;
        int space = name.LastIndexOf(' ', Math.Min(room, name.Length - 1));
        return (space > 0 ? name[..space] : name[..room]).TrimEnd() + Cut;
    }

    /// <summary>
    /// <paramref name="words"/> as wide as <paramref name="width"/> holds in <paramref name="font"/>: whole where they
    /// fit, else cut after the last whole word that fits with "..." after it, or within a first word too long.
    /// </summary>
    private static string Squeezed(Font font, string words, int width)
    {
        const string Cut = "...";
        if (OptionsPieces.WidthOf(font, words) <= width)
            return words;
        int room = words.Length;
        while (room > 0 && OptionsPieces.WidthOf(font, words[..room].TrimEnd() + Cut) > width)
            room--;
        string kept = words[..room];
        if (words[room] != ' ' && kept.LastIndexOf(' ') is > 0 and int space)
            kept = kept[..space];
        return kept.TrimEnd(' ', ',', '.') + Cut;
    }

    /// <summary>The row the pointer is on, of those shown; none where it is on none.</summary>
    private int? RowAt(Pointer pointer)
    {
        if (_page == Page.Top)
            return (_rows ?? throw NotShown()).RowAt(pointer);
        if (_framed is not { } framed || !framed.IsVisibleInTree() || pointer.On(framed) is not { } at)
            return null;
        foreach ((int row, Rect2 place) in _places)
        {
            if (place.HasPoint(at))
                return row;
        }

        return null;
    }

    /// <summary>Flashes <paramref name="row"/>, taken by a tap, over its place (#4838).</summary>
    private void Flash(int row)
    {
        if (_page == Page.Top)
            (_rows ?? throw NotShown()).Flash(row);
        else if (_framed is { } framed && _places.TryGetValue(row, out Rect2 place))
            TapFlash.Over(framed, place);
    }

    /// <summary>Moves the cursor onto <paramref name="row"/>, with the sound of it moving; what was said goes.</summary>
    private void MoveTo(int row)
    {
        _row = row;
        _said = null;
        Sound(menu => menu.MoveSound);
        PlaceCursor();
    }

    /// <summary>Places the cursor on the row chosen: on the first page, Samus's helmet beside it; on a page in the frame, the band behind it, as the page is drawn again.</summary>
    private void PlaceCursor()
    {
        if (_page != Page.Top)
        {
            ShowFramed();
            return;
        }

        CinematicSprite cursor = _cursor ?? throw NotShown();
        cursor.Place = (_rows ?? throw NotShown()).Choose(_row);
        cursor.ShowPlace();
        ShowLines();
    }

    /// <summary>Says <paramref name="said"/> beneath the rows; null for what the cursor's row is.</summary>
    private void Say(string? said)
    {
        _said = said;
        ShowLines();
    }

    /// <summary>
    /// Writes what was last said, or else what the row the cursor is on is: on the first page, under its rows with how
    /// many each holds; on a page in the frame, under its
    /// rows, as it is drawn again.
    /// </summary>
    private void ShowLines()
    {
        ScreenLayer layer = _layer ?? throw NotShown();
        foreach (Control line in _lines)
            line.QueueFree();
        _lines.Clear();
        if (_page == Page.Top)
        {
            ShowCounts(layer);
            return;
        }

        if (_page != Page.Preview)
            ShowFramed();
    }

    /// <summary>Where the first page's rows' block ends across: past its longest name by <see cref="CountRoom"/>, within the screen.</summary>
    private const int CountRoom = 56, BlockMargin = 8;

    /// <summary>How far down a row's count stands from its slot's top, and the room between the last row's slot and the rule under the rows.</summary>
    private const int CountDown = 6, RuleDown = 2, AboutDown = 8;

    /// <summary>
    /// Lays on the first page, at its rows' block's right, how many each row holds in the small lettering, lit on the row
    /// the cursor is on and where an update waits, and dim on the rest; INSTALLED's with an up arrow and how many of the
    /// mods installed have a newer version offered. Under the rows, a rule as wide as the block, and under it, wrapped to
    /// its width and dim, what was last said, or else what the row the cursor is on holds.
    /// </summary>
    private void ShowCounts(ScreenLayer layer)
    {
        OptionsPieces pieces = _pieces ?? throw NotShown();
        Font small = pieces.Rows;
        int right = Math.Min(OptionsMenuLook.ScreenWidth - BlockMargin,
            OptionsMenuLook.NameX + _shown.Max(each => RowWords(each).Length) * OptionsMenuLook.CellWidth + CountRoom);
        int updates = Mods.All.Count(installed => (_offered ?? []).Any(offered => offered.Id == installed.Id && NewerThan(offered, installed)));
        for (int at = 0; at < _shown.Length; at++)
        {
            string? count = _shown[at].Act switch
            {
                Act.Installed => updates > 0 ? $"{Mods.All.Count}  {Session.Text.Get("mods_update_offered", ("name", $"{updates}"))}" : $"{Mods.All.Count}",
                Act.Browse => _offered?.Count.ToString(System.Globalization.CultureInfo.InvariantCulture),
                _ => $"{Repositories().Count()}",
            };
            if (count is null)
                continue;
            bool lit = at == _row || (_shown[at].Act == Act.Installed && updates > 0);
            Add(pieces.Written($"Count{at}", count, small, lit ? pieces.Lit : pieces.Dim, right - OptionsPieces.WidthOf(small, count), MenuRows.PageFirstRowY + at * MenuRows.RowStep + CountDown));
        }

        int ruleY = MenuRows.PageFirstRowY + _shown.Length * MenuRows.RowStep + RuleDown;
        Add(new ColorRect
        {
            Name = "Rule", Color = OptionsPieces.Rule, MouseFilter = Control.MouseFilterEnum.Ignore,
            Position = new Vector2(OptionsMenuLook.NameX, ruleY), Size = new Vector2(right - OptionsMenuLook.NameX, 1),
        });
        IReadOnlyList<string> lines = OptionsPieces.Wrapped(small, _said ?? AboutOf(_shown[_row].Act, updates), right - OptionsMenuLook.NameX);
        for (int at = 0; at < lines.Count; at++)
            Add(pieces.Written($"Line{at}", lines[at], small, pieces.Dim, OptionsMenuLook.NameX, ruleY + AboutDown + at * LineStep));

        void Add(Control part)
        {
            layer.AddChild(part);
            _lines.Add(part);
        }
    }

    /// <summary>What a row of the first page holds, with how many updates wait on INSTALLED where any do.</summary>
    private string AboutOf(Act act, int updates) => act switch
    {
        Act.Installed => updates switch
        {
            0 => Session.Text.Get("mods_about_installed"),
            1 => $"{Session.Text.Get("mods_about_installed")} {Session.Text.Get("mods_about_update")}",
            _ => $"{Session.Text.Get("mods_about_installed")} {Session.Text.Get("mods_about_updates", ("count", $"{updates}"))}",
        },
        Act.Browse => Session.Text.Get("mods_about_browse"),
        _ => Session.Text.Get("mods_about_repositories"),
    };

    private void Sound(Func<OptionsMenuData, string> sound) => Session.Sounds.Request(sound(_data ?? throw NotShown()), channel: "menu");

    private static InvalidOperationException NotShown() => new("The page of mods has not been shown.");
}
