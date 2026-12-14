using Engine.Core;
using Engine.Input;
using Game.Menus;
using Godot;
using Rebirth.Values;

namespace Game.Tests.MenuWalk;

/// <summary>
/// A stand-in for the pause screen, whose CONFIGURATION page the options are (<see cref="IPageRing"/>): it opens them
/// as its page on its first update, and turns to no other page, so that a check walks the options as that page alone.
/// </summary>
public partial class PauseStandIn : GameMode, IPageRing
{
    private bool _opened;

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        if (_opened)
            return this;
        _opened = true;
        return OptionsMenuMode.Over(this, "");
    }

    /// <inheritdoc/>
    public PageFade PageFade => new(Levels: 15, Wait: 0, OutWait: 0);

    /// <inheritdoc/>
    public bool? TurnsFromOptions(GameInput input) => null;

    /// <inheritdoc/>
    public bool LeavesFromOptions(GameInput input) => false;

    /// <inheritdoc/>
    public GameMode TurnedFromOptions(bool? forward) => this;

    /// <inheritdoc/>
    public GameMode ResumesPlayFromOptions() => this;

    /// <inheritdoc/>
    public bool HoldsForSlide(bool forward) => false;

    /// <inheritdoc/>
    public bool Slides => false;

    /// <inheritdoc/>
    public void ShowLeaving(float covered)
    {
    }

    /// <inheritdoc/>
    /// <remarks>At the screen's foot, as the pause screen's bar lies over its frame's last row.</remarks>
    public Node2D OptionsBar() => new() { Name = "Bar", Position = new Vector2(0, 208) };

    /// <inheritdoc/>
    public OptionsPageData OptionsPictures => StandInMenuAssets.PausePage;

    /// <inheritdoc/>
    public (string Rows, string Headings) OptionsLettering => (StandInMenuAssets.Lettering, StandInMenuAssets.Lettering);

    /// <inheritdoc/>
    public Color Backdrop => Colors.Black;
}
