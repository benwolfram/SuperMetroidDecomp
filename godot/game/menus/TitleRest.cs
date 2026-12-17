namespace Game.Menus;

/// <summary>Where the title at rest goes on to from a press.</summary>
public enum TitleTake
{
    /// <summary>Nowhere: it stays at rest.</summary>
    None,

    /// <summary>The choice of saved game.</summary>
    SavedGames,

    /// <summary>The page of mods (#4860).</summary>
    Mods,

    /// <summary>The settings.</summary>
    Settings,

    /// <summary>The page of a full release newer than the game, opened in the web browser (#4586).</summary>
    Update,

    /// <summary>Out of the game.</summary>
    Quit,
}

/// <summary>The sound a press at the title's rest makes.</summary>
public enum TitleSound
{
    /// <summary>None.</summary>
    None,

    /// <summary>The menus' sound of the cursor moving.</summary>
    Move,

    /// <summary>The menus' sound of a choice taken.</summary>
    Select,
}

/// <summary>A place on the title at rest that the pointer can take.</summary>
public enum TitleSpot
{
    /// <summary>Anywhere but the others: as Start, while the title offers to begin.</summary>
    Elsewhere,

    /// <summary>The corner's MODS.</summary>
    Mods,

    /// <summary>The corner's SETTINGS.</summary>
    Settings,

    /// <summary>The corner's QUIT.</summary>
    Quit,

    /// <summary>UPDATE, in the top right corner once a newer full release is known.</summary>
    Update,

    /// <summary>YES, in the box that asks whether to quit.</summary>
    Yes,

    /// <summary>NO, in the box that asks whether to quit.</summary>
    No,
}

/// <summary>How the corner's buttons are marked.</summary>
public enum TitleMark
{
    /// <summary>By the glyph of the game's own button, as the game's messages mark a button, on a controller or the keys.</summary>
    Glyph,

    /// <summary>Not at all: played by touch, the words alone are what is tapped.</summary>
    None,
}

/// <summary>
/// One update of input at the title's rest, as <see cref="TitleRest"/> reads it.
/// </summary>
/// <param name="Start">Confirm or Start pressed.</param>
/// <param name="Back">Asked to go back: the cancel button, or the pointer's.</param>
/// <param name="Mods">The game's own Y pressed, the button MODS is marked with.</param>
/// <param name="Settings">The game's own X pressed, the button the settings are marked with.</param>
/// <param name="Quit">The game's own Select pressed, the button QUIT is marked with.</param>
/// <param name="Update">The game's own R pressed, the button UPDATE is marked with.</param>
/// <param name="Across">Left or right asked.</param>
/// <param name="Taken">The spot the pointer took, if it took one.</param>
/// <param name="Marked">The spot the pointer moved onto or pressed, if any.</param>
public readonly record struct TitlePress(
    bool Start = false, bool Back = false, bool Mods = false, bool Settings = false, bool Quit = false, bool Update = false, bool Across = false,
    TitleSpot? Taken = null, TitleSpot? Marked = null);

/// <summary>
/// The title at rest, but in a movie: it offers to begin (Start, confirm, or the pointer
/// anywhere), with MODS, SETTINGS and QUIT in its corner, each marked with a button of the game's own, and UPDATE in the
/// top right once a newer full release is known. QUIT, or going back, asks first whether to quit, NO chosen, so that a stray press does not leave the game: left and right choose, confirm or Start takes the choice, and going back, or QUIT again, closes
/// the box.
/// </summary>
/// <param name="Asking">Whether it is asking whether to quit.</param>
/// <param name="YesChosen">Whether YES is chosen in the box that asks.</param>
public readonly record struct TitleRest(bool Asking = false, bool YesChosen = false)
{
    /// <summary>
    /// What the title does with one update's press: where it stands after it, where it goes on to and the sound it
    /// makes. The settings' button wins over going back, as the two share a key on the keys.
    /// </summary>
    public (TitleRest Next, TitleTake Take, TitleSound Sound) After(TitlePress press, bool updateOffered)
    {
        if (!Asking)
        {
            if (press.Settings || press.Taken == TitleSpot.Settings)
                return (this, TitleTake.Settings, TitleSound.Select);
            if (press.Mods || press.Taken == TitleSpot.Mods)
                return (this, TitleTake.Mods, TitleSound.Select);
            if (updateOffered && (press.Update || press.Taken == TitleSpot.Update))
                return (this, TitleTake.Update, TitleSound.Select);
            if (press.Quit || press.Back || press.Taken == TitleSpot.Quit)
                return (new TitleRest(Asking: true), TitleTake.None, TitleSound.Select);
            if (press.Start || press.Taken == TitleSpot.Elsewhere)
                return (this, TitleTake.SavedGames, TitleSound.Select);
            return (this, TitleTake.None, TitleSound.None);
        }

        if (press.Taken is TitleSpot.Yes)
            return (this with { YesChosen = true }, TitleTake.Quit, TitleSound.Select);
        if (press.Taken is TitleSpot.No || press.Back || press.Quit)
            return (default, TitleTake.None, TitleSound.Select);
        if (press.Start)
            return YesChosen ? (this, TitleTake.Quit, TitleSound.Select) : (default, TitleTake.None, TitleSound.Select);
        bool yes = press.Marked switch
        {
            TitleSpot.Yes => true,
            TitleSpot.No => false,
            _ => press.Across ? !YesChosen : YesChosen,
        };
        return yes == YesChosen ? (this, TitleTake.None, TitleSound.None) : (this with { YesChosen = yes }, TitleTake.None, TitleSound.Move);
    }

    /// <summary>
    /// How the corner's buttons are marked: with the game's own buttons' glyphs, as play marks them, except on a phone
    /// or tablet played by touch, with no controller connected (a handheld's own controls are one).
    /// </summary>
    public static TitleMark MarkOf(bool controllerConnected, bool mobile) =>
        controllerConnected || !mobile ? TitleMark.Glyph : TitleMark.None;
}
