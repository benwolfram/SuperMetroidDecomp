using Engine.Ui;
using Engine.World;
using Godot;

namespace Game.Rooms.Ceres;

/// <summary>
/// The colours Ceres's doors take once Ridley has gone. A door is given them as its room is set up, or, as a door that
/// opens when the player is near stands open and unseen until it first looks about it, the moment it first shows a
/// picture of its own: either way before it is ever seen. A door that was there while he left keeps the colours it had
/// until the room is entered again. The colours are changed where the doors' pictures are drawn; no picture is kept
/// twice.
/// </summary>
public partial class CeresDoorColours : RoomSequence
{
    /// <summary>The data file of the change of colours, place by place.</summary>
    [Export(PropertyHint.File)]
    public string ColoursFile { get; set; } = "";

    /// <summary>The doors of the room.</summary>
    [Export]
    public Godot.Collections.Array<NodePath> Doors { get; set; } = [];

    private ColourChange? _colours;

    /// <summary>The doors' visuals not yet given the colours: those that show no picture of theirs yet.</summary>
    private readonly List<IRecoloured> _waiting = [];

    /// <inheritdoc/>
    protected override void OnStarted()
    {
        var colours = new DoorColoursData();
        Room.Content.ReadData(ColoursFile, colours.Deserialize);
        _colours = ColourChange.From(colours.Colours);
        _waiting.Clear();
        foreach (NodePath path in Doors)
        {
            Node door = GetNodeOrNull(path)
                ?? throw new InvalidOperationException($"The door colours \"{Name}\" are for \"{path}\", which is not in the room.");
            IRecoloured[] visuals = [.. door.FindChildren("*", owned: false).Prepend(door).OfType<IRecoloured>()];
            if (visuals.Length == 0)
                throw new InvalidOperationException($"The door colours \"{Name}\" are for \"{path}\", which has nothing that can be recoloured.");
            _waiting.AddRange(visuals);
        }

        ShowWhereShown();
    }

    /// <summary>Gives the colours to each door's visual that now shows a picture they change.</summary>
    private void ShowWhereShown()
    {
        ColourChange colours = _colours ?? throw new InvalidOperationException($"The door colours \"{Name}\" have not started.");
        for (int i = _waiting.Count - 1; i >= 0; i--)
        {
            if (colours.On(_waiting[i]).Count == 0)
                continue;
            colours.ShowOn(_waiting[i], Name);
            _waiting.RemoveAt(i);
        }
    }

    /// <summary>It plays until every door has its colours.</summary>
    protected override bool Play(Room room, int elapsed)
    {
        ShowWhereShown();
        return _waiting.Count == 0;
    }
}
