using Engine.Content;
using Engine.Core;
using Engine.Input;
using Godot;

namespace Game.Menus;

/// <summary>
/// A screen whose pages turn in a ring with the options menu as one of them (the pause screen, #4438): the menu, laid
/// over it, hands it each update's input, and it says which of its own pages that input turns to, by its own buttons.
/// </summary>
public interface IPageRing
{
    /// <summary>How this screen's pages fade as they turn, which the options page turns by too.</summary>
    PageFade PageFade { get; }

    /// <summary>
    /// Which way <paramref name="input"/> turns from the options by this screen's own buttons: forward, back, or none
    /// (null). A turn is heard as it begins.
    /// </summary>
    bool? TurnsFromOptions(GameInput input);

    /// <summary>Whether <paramref name="input"/> leaves the screen from the options as Start does, by the pointer pressed on its bar's way out (#4848).</summary>
    bool LeavesFromOptions(GameInput input);

    /// <summary>
    /// The mode that takes over once the options page, turned from, has darkened as a page does: this screen, turning
    /// on to the page <paramref name="forward"/> or back of the options, or with neither (null) to the page they were
    /// turned to from.
    /// </summary>
    GameMode TurnedFromOptions(bool? forward);

    /// <summary>
    /// The mode that takes over when Start leaves the options menu, which has faded the screen out: play, restored
    /// under the dark and brightening, not this screen's pages first (#4571).
    /// </summary>
    GameMode ResumesPlayFromOptions();

    /// <summary>
    /// Holds the options as they show, to slide away to the side they are turned toward (<paramref name="forward"/>) as
    /// the page turned to is put in place, and says whether it does: where it fades from page to page it does not, and they darken as the screen's pages do.
    /// </summary>
    bool HoldsForSlide(bool forward);

    /// <summary>Whether a page is sliding away over the options, which then show at once rather than brightening.</summary>
    bool Slides { get; }

    /// <summary>Shows the screen as covered as the options are as they fade out for play: none to all (1).</summary>
    void ShowLeaving(float covered);

    /// <summary>
    /// The bar of buttons the options page shows at the foot of the screen, as this screen's pages show theirs (#4464):
    /// the way out, and beside each of the buttons that turn the pages, the page it turns to. Its corner is at the bar's
    /// top left, above which the options' rows stay.
    /// </summary>
    Node2D OptionsBar();

    /// <summary>
    /// The pieces the options page is drawn with as a page of this screen (<see cref="PauseOptionsLook"/>, #4692), cut from
    /// this screen's own pictures: its frame and the gap of the frame's name, the colour of its words, a box and the field
    /// of a box's heading, a label lit and dim, each its bullet and the colours of its field and letters (the lit one's
    /// field joins a row to its sub-items, and its bullet starts any other row), the brackets about a setting, a slider's
    /// knob, and the selector.
    /// </summary>
    OptionsPageData OptionsPictures { get; }

    /// <summary>
    /// The letterings the options page writes in, this screen's own, as fonts' data files: its rows', the equipment page's
    /// labels', and its headings', the equipment page's boxes'.
    /// </summary>
    (string Rows, string Headings) OptionsLettering { get; }

    /// <summary>The colour behind this screen's pages.</summary>
    Color Backdrop { get; }
}
