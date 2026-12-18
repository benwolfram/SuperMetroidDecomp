using Engine.Actors;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A pipe from above Mother Brain's tank, let go as her seeming death brings the tank down: one of her shots, as the
/// cartridge's is. It falls itself through everything, faster each update, and ends in its smoke at the floor it
/// falls to. Its touch knocks Samus back for no damage, and it goes on.
/// </summary>
public partial class MotherBrainCeilingPipe : Projectile
{
    private MotherBrainCeilingPipeValues? _values;

    /// <summary>The values its data file gives it.</summary>
    public MotherBrainCeilingPipeValues Values => _values ?? throw new InvalidOperationException($"{Name} has not read its data file.");

    /// <inheritdoc/>
    [Export(PropertyHint.File)]
    public string DataFile { get; set; } = "";

    private Pixels _fall;

    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        LoadValues(room.Content);

        // It moves itself, faster each update, from rest.
        Velocity = PixelVelocity.Zero;
        _fall = Pixels.Zero;
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        _fall += Pixels.FromNumber(Values.Gravity);
        Position += new PixelOffset(Pixels.Zero, _fall);
        if (Position.Y.Whole >= Values.Floor)
            End(room);
    }

    /// <summary>Reads its values from its data file.</summary>
    private void LoadValues(ContentLibrary content)
    {
        var values = new MotherBrainCeilingPipeValues();
        content.ReadData(DataFile, values.Deserialize);
        _values = values;
    }
}
