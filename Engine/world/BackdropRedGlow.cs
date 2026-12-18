using Engine.Shared;
using Engine.Ui;
using Godot;

namespace Engine.World;

/// <summary>
/// A backdrop's picture drawn again over it glowing red as its colour effects show it (<see cref="RedAsShown"/>): what
/// lies behind the escape's rooms, which flashes red, shines red in a flash through the world's dark and not between
/// (#4283). It adds back what the world's dark takes from each such pixel (<see cref="RedAsShown.Plain"/>), so a pixel
/// in a flash shows in the flash's own colour, as plainly as the cartridge shows it. Its backdrop makes it as it is set up when it glows so, draws it as
/// the picture is drawn, and hands it the colours each of its effects shows. Shown while the experiment's glows are.
/// Presentation alone: nothing of play reads it.
/// </summary>
public partial class BackdropRedGlow : Node2D
{
    private readonly ShaderMaterial _look = RedAsShown.Made();

    /// <summary>The colours each effect shows now, by the name it shows them under.</summary>
    private readonly Dictionary<string, IReadOnlyList<ColourSwap>> _shown = [];

    /// <summary>The backdrop whose picture it draws.</summary>
    internal Backdrop? Of { get; set; }

    public BackdropRedGlow() => Material = _look;

    /// <summary>Shows the colours <paramref name="source"/> shows now, in place of those it showed; none takes them back.</summary>
    internal void Show(string source, IReadOnlyList<ColourSwap> swaps)
    {
        if (swaps.Count == 0)
            _shown.Remove(source);
        else
            _shown[source] = swaps;
        RedAsShown.Show(_look, [.. _shown.Values.SelectMany(shown => shown)]);
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        for (Node? node = GetParent(); node is not null; node = node.GetParent())
        {
            if (node is Room room)
            {
                Visible = room.Session.Light.Shows(Look.Lighting);
                SelfModulate = RedAsShown.Plain(room.Session.Light);
                return;
            }
        }
    }

    /// <inheritdoc/>
    public override void _Draw() => Of?.DrawRedGlow(this);
}
