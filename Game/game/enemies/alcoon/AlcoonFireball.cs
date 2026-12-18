using Engine.Actors;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// One of an Alcoon's fireballs: it leaves fast and slows, across only, to a steady speed, keeping whatever rise or
/// fall it was breathed with. Its settings do the rest.
/// </summary>
public partial class AlcoonFireball : Projectile
{
    private AlcoonFireballValues? _values;

    /// <summary>The values its data file gives it.</summary>
    public AlcoonFireballValues Values => _values ?? throw new InvalidOperationException($"{Name} has not read its data file.");

    /// <inheritdoc/>
    [Export(PropertyHint.File)]
    public string DataFile { get; set; } = "";

    /// <inheritdoc/>
    protected override void OnLaunched(Room room) => LoadValues(room.Content);

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        if (Age == 1)
            return;
        Pixels steady = Pixels.FromNumber(Values.SteadySpeed), slowing = Pixels.FromNumber(Values.Slowing);
        Pixels across = Velocity.X.Abs() - slowing;
        if (across < steady)
            across = steady;
        Velocity = Velocity.WithX(Velocity.X.IsNegative ? -across : across);
    }

    /// <summary>Reads its values from its data file.</summary>
    private void LoadValues(ContentLibrary content)
    {
        var values = new AlcoonFireballValues();
        content.ReadData(DataFile, values.Deserialize);
        _values = values;
    }
}
