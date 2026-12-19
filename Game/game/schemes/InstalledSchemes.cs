using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Game.Settings;
using Rebirth.Shared;

namespace Game.Schemes;

/// <summary>
/// The control schemes there are to choose from (#5088): the game's own CLASSIC and MODERN, for the player's buttons and for a
/// touch screen, and beside them each the mods laid over the assets give (<see cref="ControlScheme.Folder"/>). It keeps the
/// one of a mod's in use, with the state its code has, until another is chosen or other mods are laid.
/// </summary>
public sealed class InstalledSchemes : ISessionService
{
    private readonly ModernTouchScheme _modernTouch = new();

    /// <summary>The mods' schemes, by what each is for and its name, as the assets were laid when they were read.</summary>
    private List<(SchemeFor For, string Name, string Words)> _ofMods = [];
    private int? _readAt;

    /// <summary>The mods' schemes in use, the player's buttons' and the touch screen's, each none while one of the game's own is.</summary>
    private ScriptedScheme? _play;
    private ClassicScheme? _classic;
    private ModernScheme? _modern;
    private ScriptedTouchScheme? _touch;

    /// <summary>The service of <paramref name="session"/>.</summary>
    public static InstalledSchemes Of(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return session.Service<InstalledSchemes>();
    }

    /// <summary>
    /// The scheme the player's buttons go by now: the one chosen, or CLASSIC where the chosen one's mod is not on, and while
    /// play is held to the cartridge's (<see cref="CartridgePlay.Holds"/>).
    /// </summary>
    public SamusScheme Play(GameSession session)
    {
        string chosen = CartridgePlay.Holds(session) ? ClassicScheme.Called : Chosen(session, SchemeFor.Physical);
        if (chosen is not (ClassicScheme.Called or ModernScheme.Called))
            return _play?.Name == chosen ? _play : _play = new ScriptedScheme(session.Content, chosen, session.Configuration, session.Schemes.Mapping);
        _play?.LetGo();
        _play = null;
        return chosen == ModernScheme.Called ? _modern ??= new ModernScheme(session.Configuration, session.Schemes.Mapping) : Classic(session);
    }

    /// <summary>CLASSIC, the game's own scheme on its own controls, made for <paramref name="session"/> with the player's configuration.</summary>
    public ClassicScheme Classic(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return _classic ??= new ClassicScheme(session.Configuration, session.Schemes.Mapping);
    }

    /// <summary>The scheme the touch screen goes by now: the one chosen, or MODERN where the chosen one's mod is not on, or is held back as play is held to the cartridge's.</summary>
    public TouchScheme Touch(GameSession session)
    {
        string chosen = Chosen(session, SchemeFor.Touch);
        if (chosen is not (ClassicScheme.Called or ModernScheme.Called) && !CartridgePlay.Holds(session))
            return _touch?.Name == chosen ? _touch : _touch = new ScriptedTouchScheme(session.Content, chosen, session.Configuration);
        _touch?.LetGo();
        _touch = null;
        return chosen == ClassicScheme.Called ? ClassicTouchScheme.Instance : _modernTouch;
    }

    /// <summary>The schemes for <paramref name="what"/>, in the order they are stepped through, each with what the player knows it by.</summary>
    public IReadOnlyList<(string Name, string Words)> For(GameSession session, SchemeFor what)
    {
        Read(session);
        (string classic, string modern) = what == SchemeFor.Physical ? ("menu_control_style_classic", "menu_control_style_modern") : ("menu_touch_scheme_classic", "menu_touch_scheme_modern");
        return [(ClassicScheme.Called, session.Text.Get(classic)), (ModernScheme.Called, session.Text.Get(modern)),
            .. _ofMods.Where(scheme => scheme.For == what).Select(scheme => (scheme.Name, session.Text.Find(scheme.Words) ?? scheme.Words))];
    }

    /// <summary>The name of the scheme for <paramref name="what"/> the player has chosen and can play with: the first of the game's own where the one chosen is not there.</summary>
    public string Chosen(GameSession session, SchemeFor what)
    {
        Read(session);
        ControlSettings controls = session.Configuration.Get<ControlSettings>();
        string written = what == SchemeFor.Physical ? controls.ControlStyle : controls.TouchScheme;
        if (written is ClassicScheme.Called or ModernScheme.Called)
            return written;
        return _ofMods.Any(scheme => scheme.For == what && scheme.Name == written) ? written
            : what == SchemeFor.Physical ? ClassicScheme.Called : ModernScheme.Called;
    }

    /// <summary>Chooses the scheme <paramref name="by"/> steps on from the one chosen, round again past either end.</summary>
    public void Step(GameSession session, SchemeFor what, int by)
    {
        ArgumentNullException.ThrowIfNull(session);
        string[] names = [.. For(session, what).Select(scheme => scheme.Name)];
        int at = Array.IndexOf(names, Chosen(session, what));
        string chosen = names[(((at + by) % names.Length) + names.Length) % names.Length];
        session.Configuration.Update<ControlSettings>(controls => what == SchemeFor.Physical ? controls with { ControlStyle = chosen } : controls with { TouchScheme = chosen });
    }

    /// <summary>Reads which schemes the mods give, where others have been laid since it last did, and lets go of those in use, whose code is gone.</summary>
    private void Read(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        if (_readAt == session.Content.Layings)
            return;
        _readAt = session.Content.Layings;
        _play?.LetGo();
        _touch?.LetGo();
        (_play, _touch) = (null, null);
        _ofMods = [.. ScriptedScheme.NamesIn(session.Content).Select(name => (ScriptedScheme.Read(session.Content, name), name)).Select(scheme => (scheme.Item1.For, scheme.name, scheme.Item1.Name))];
    }

    /// <inheritdoc/>
    public void BeginAgain()
    {
    }

    /// <summary>It has nothing to do in an update of play: the schemes are read before it.</summary>
    public void Step(GameSession session)
    {
    }

    /// <inheritdoc/>
    public bool WantsToTakeOver => false;

    /// <inheritdoc/>
    public GameMode? TakesOver(PlayingMode playing) => null;
}
