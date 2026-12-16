using Engine.Input;
using Engine.Mods;
using Engine.Shared;

namespace Engine.Actors;

/// <content>What mods' code is offered of the player that is no member as it stands.</content>
public abstract partial class Player
{
    /// <summary>Whether the equipment the player has on lets them do <paramref name="ability"/>.</summary>
    [ForMods]
    private bool Can(string ability) => Inventory.Can(ability);

    /// <summary>Whether the player owns <paramref name="equipment"/>.</summary>
    [ForMods]
    private bool Owns(string equipment) => Inventory.Owns(equipment);

    /// <summary>Gives the player <paramref name="equipment"/>, switched on.</summary>
    [ForMods]
    private void Grant(string equipment) => Inventory.Grant(equipment);

    /// <summary>How much of <paramref name="what"/> the player has: "energy", "missiles" and the others their data names.</summary>
    [ForMods]
    private int Amount(string what) => Inventory.Amount(what);

    /// <summary>The most of <paramref name="what"/> the player can hold.</summary>
    [ForMods]
    private int Capacity(string what) => Inventory.Capacity(what);

    /// <summary>Gives the player <paramref name="quantity"/> of <paramref name="what"/>, up to the most they can hold.</summary>
    [ForMods]
    private void Add(string what, int quantity) => Inventory.Add(what, quantity);

    /// <summary>Makes the most of <paramref name="what"/> the player can hold <paramref name="by"/> more, and gives them as much.</summary>
    [ForMods]
    private void Expand(string what, int by)
    {
        Inventory.Expand(what, by);
        Inventory.Add(what, by);
    }

    /// <summary>Takes <paramref name="quantity"/> of <paramref name="what"/> from the player, and says whether they had it: where they had not, none is taken.</summary>
    [ForMods]
    private bool Spend(string what, int quantity) => Inventory.Spend(what, quantity);

    /// <summary>Whether the player holds <paramref name="action"/>: "left", "jump", "attack" and the others their bindings name.</summary>
    [ForMods]
    private bool Holds(string action) => Input.IsHeld(new GameAction(action));

    /// <summary>Whether the player began to hold <paramref name="action"/> on this update.</summary>
    [ForMods]
    private bool Pressed(string action) => Input.WasPressed(new GameAction(action));

    /// <summary>The player's speed across and down, an update.</summary>
    [ForMods]
    private PixelVelocity Speed => Velocity;

    /// <summary>Moves the player across by <paramref name="distance"/> as far as the room lets them, and says whether it stopped them: for a state of code's.</summary>
    [ForMods("move_across")]
    private Collision.MoveResult MoveAcrossFor(Pixels distance) => MoveBodyAcross(distance, BodyMoves);

    /// <summary>Moves the player down by <paramref name="distance"/>, or up where that is less than nothing, as far as the room lets them, and says whether it stopped them: for a state of code's.</summary>
    [ForMods("move_down")]
    private Collision.MoveResult MoveDownFor(Pixels distance) => MoveBodyDown(distance, BodyMoves);

    /// <summary>Puts the player in the state that is the code <paramref name="file"/>, a path in the mod, until it finishes.</summary>
    [ForMods]
    private void EnterState(string file) => ChangeState(new ScriptedState(file));
}
