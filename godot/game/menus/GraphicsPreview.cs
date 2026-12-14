using Engine.Actors;
using Engine.Core;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Godot;

namespace Game.Menus;

/// <summary>
/// The picture of the game the options menu's Graphics page shows beneath its rows at home, over the whole display
/// (#4293, #4453): the Landing Site, Samus standing on her gunship, kept beneath the menu from when it is come to. It
/// plays from its first update, which gives everything in it its picture, until she has come down onto the ship; after
/// that it plays an update for each of the menu's while the page shows it, with nothing pressed, so the rain falls and
/// she stands. It is drawn as the looks are now set, so each row of the page changes it as the row is changed, and the
/// darkness moves in it as the slider moves. While 3D EFFECTS is chosen, a missile's blast and an enemy's explosion go
/// off in turn in the air either side of her, drawn in depth or as the cartridge's sprites as the row has it (#4452).
/// Nothing it asks to be heard is heard, its room's music among them, as for a demonstration: the menu's music plays
/// on. The HUD is not shown: the picture is of the room. As the display changes size the room is shown again over the
/// whole of it, once the game's picture has been fitted to the window.
/// </summary>
public partial class GraphicsPreview : PlayingMode, IGraphicsPreview
{
    /// <summary>
    /// The room shown, where Samus is set down above her gunship, and the view's top-left corner: the gunship in the
    /// middle of what a wide display shows right of the shade the page's rows stand on.
    /// </summary>
    private const string Scene = "res://game/rooms/crateria/landing_site.tscn";
    private const int SamusX = 1152, SamusY = 1088, ViewX = 884, ViewY = 1024;

    /// <summary>
    /// The blasts that go off while 3D EFFECTS is chosen: a missile's, left of Samus, and an enemy's usual death, right
    /// of her, each in the air above the ship's wing; one every so many updates, the missile's first.
    /// </summary>
    private const string MissileBlast = "samus/shots/missile_burst.json", EnemyExplosion = "effects/enemy_death_normal.json";
    private const int BlastAcross = 44, BlastAbove = 28, BlastEvery = 50;

    /// <summary>The updates until the next blast goes off, none when the next is to go off at once.</summary>
    private int _untilBlast;

    /// <summary>Whether the next blast is the missile's.</summary>
    private bool _missileNext = true;

    /// <summary>The preview, Samus on her gunship facing the menu's rows.</summary>
    public GraphicsPreview() : base(Scene, new RoomEntry("", PixelVelocity.Zero, Facing.Left)
    {
        At = PixelPosition.FromWhole(SamusX, SamusY),
        ViewAt = (ViewX, ViewY),
    })
    {
    }

    /// <summary>
    /// Sets the room up and plays it until Samus has come down onto the ship, with every sound it asks for turned
    /// away, the HUD hidden and the screen lit.
    /// </summary>
    protected override void Enter()
    {
        CartridgeSounds sounds = CartridgeSounds.Of(Session);
        sounds.DemoPlaying = true;
        try
        {
            base.Enter();
        }
        finally
        {
            sounds.DemoPlaying = false;
        }

        do
            PlayUnheard();
        while (Session.Player.State is FallingState);

        if (Hud is { } hud)
            hud.Visible = false;
        Session.Darkness.Show(0);
    }

    /// <inheritdoc/>
    public GameMode Mode => this;

    /// <summary>
    /// Plays one update, with nothing pressed and every sound turned away, as the menu plays one with the Graphics page
    /// showing; while <paramref name="blasts"/>, the next blast goes off when its time comes, the first at once.
    /// </summary>
    /// <exception cref="InvalidOperationException">The update led to another mode: the picture is to stay one of play.</exception>
    public void Play(bool blasts)
    {
        if (!blasts)
        {
            _untilBlast = 0;
            _missileNext = true;
        }
        else if (_untilBlast-- <= 0)
        {
            _untilBlast = BlastEvery - 1;
            int across = _missileNext ? -BlastAcross : BlastAcross;
            Room.Spawn(Effect.Of(
                FrameTimeline.Read(Session.Content, _missileNext ? MissileBlast : EnemyExplosion),
                PixelPosition.FromWhole(SamusX + across, SamusY - BlastAbove)));
            _missileNext = !_missileNext;
        }

        PlayUnheard();
    }

    /// <summary>Plays one update with every sound it asks for turned away, which must leave it the mode it is.</summary>
    private void PlayUnheard()
    {
        CartridgeSounds sounds = CartridgeSounds.Of(Session);
        sounds.DemoPlaying = true;
        try
        {
            GameMode after = base.Step(Engine.Input.GameInput.None);
            if (!ReferenceEquals(after, this))
                throw new InvalidOperationException($"The Graphics page's preview led to {after.GetType().Name}, and is to stay a picture of play.");
        }
        finally
        {
            sounds.DemoPlaying = false;
        }
    }

    /// <summary>In the game, it follows its window's changes of size, and is shown again once its picture is fitted to it.</summary>
    public override void _EnterTree()
    {
        base._EnterTree();
        _window = GetWindow();
        _window.SizeChanged += ShowAgainOnceFitted;
        ShowAgainOnceFitted();
    }

    /// <summary>The window it is shown in, whose changes of size it follows while it is in the game.</summary>
    private Window? _window;

    /// <summary>Shows the room again once this frame's work, the fitting of the game's picture to the window among it, is done.</summary>
    private void ShowAgainOnceFitted() => Callable.From(ShowAgain).CallDeferred();

    private void ShowAgain()
    {
        if (IsInsideTree() && HasTakenControl)
            Room.ShowNow();
    }

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        if (_window is { } window)
            window.SizeChanged -= ShowAgainOnceFitted;
        _window = null;
        base._ExitTree();
    }

    /// <summary>It is never in control: the menu it lies beneath is, from first to last, and plays it (<see cref="Play"/>).</summary>
    public override GameMode Step(Engine.Input.GameInput input) =>
        throw new InvalidOperationException("The Graphics page's preview is a picture beneath the options menu and is never played.");
}
