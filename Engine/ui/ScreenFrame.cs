using Engine.Core;
using Godot;

namespace Engine.Ui;

/// <summary>
/// Black over the whole display but the standard screen, above the layers of a screen laid out for the standard
/// screen alone: what such a screen places just past the standard screen's edges, to come in later, is not seen there
/// on a wider display, as on the cartridge it never was. This game's opening frames its flashbacks so.
/// </summary>
public partial class ScreenFrame : ScreenLayer
{
    /// <summary>The layer it is drawn on: over every layer of the screen it frames, under the screen's darkness.</summary>
    public const int FrameLayer = 50;

    private readonly Bars _bars = new() { Name = "Bars" };

    /// <summary>A frame over the layers beneath <see cref="FrameLayer"/>.</summary>
    public ScreenFrame()
    {
        Layer = FrameLayer;
        AddChild(_bars);
    }

    /// <summary>What draws the frame: the display, less the standard screen.</summary>
    private sealed partial class Bars : Node2D
    {
        private Rect2 _whole;

        public override void _EnterTree() => _Process(0);

        public override void _Process(double delta)
        {
            Rect2 whole = WholeDisplayAround(this);
            if (whole == _whole)
                return;
            _whole = whole;
            QueueRedraw();
        }

        public override void _Draw()
        {
            Vector2 standard = GameSession.StandardScreen;
            float left = _whole.Position.X, top = _whole.Position.Y, right = _whole.End.X, bottom = _whole.End.Y;
            if (left < 0)
                DrawRect(new Rect2(left, top, -left, bottom - top), Colors.Black);
            if (right > standard.X)
                DrawRect(new Rect2(standard.X, top, right - standard.X, bottom - top), Colors.Black);
            if (top < 0)
                DrawRect(new Rect2(0, top, standard.X, -top), Colors.Black);
            if (bottom > standard.Y)
                DrawRect(new Rect2(0, standard.Y, standard.X, bottom - standard.Y), Colors.Black);
        }
    }
}
