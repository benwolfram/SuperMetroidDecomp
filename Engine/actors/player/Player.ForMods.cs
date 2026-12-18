using Engine.Input;
using Engine.Mods;
using Engine.Shared;

namespace Engine.Actors;

/// <content>What mods' code is offered of the player that is no member as it stands.</content>
public abstract partial class Player
{
    /// <summary>Whether the equipment the player has on lets them do <paramref name="ability"/>.</summary>
    /// <param name="ability">The ability, by its name, as "high_jump".</param>
    /// <returns>Whether they can.</returns>
    [ForMods]
    private bool Can(string ability) => Inventory.Can(ability);

    /// <summary>Whether the player owns <paramref name="equipment"/>.</summary>
    /// <param name="equipment">The equipment, by its name, as "morph_ball".</param>
    /// <returns>Whether they own it, switched on or not.</returns>
    [ForMods]
    private bool Owns(string equipment) => Inventory.Owns(equipment);

    /// <summary>Gives the player <paramref name="equipment"/>, switched on.</summary>
    /// <param name="equipment">The equipment, by its name, as "morph_ball".</param>
    [ForMods]
    private void Grant(string equipment) => Inventory.Grant(equipment);

    /// <summary>How much of <paramref name="what"/> the player has: "energy", "missiles" and the others their data names.</summary>
    /// <param name="what">The amount, by its name, as "missiles".</param>
    /// <returns>How much of it they have now.</returns>
    [ForMods]
    private int Amount(string what) => Inventory.Amount(what);

    /// <summary>The most of <paramref name="what"/> the player can hold.</summary>
    /// <param name="what">The amount, by its name, as "missiles".</param>
    /// <returns>The most of it they can hold.</returns>
    [ForMods]
    private int Capacity(string what) => Inventory.Capacity(what);

    /// <summary>Gives the player <paramref name="quantity"/> of <paramref name="what"/>, up to the most they can hold.</summary>
    /// <param name="what">The amount, by its name, as "missiles".</param>
    /// <param name="quantity">How much is given.</param>
    [ForMods]
    private void Add(string what, int quantity) => Inventory.Add(what, quantity);

    /// <summary>Makes the most of <paramref name="what"/> the player can hold <paramref name="by"/> more, and gives them as much.</summary>
    /// <param name="what">The amount, by its name, as "missiles".</param>
    /// <param name="by">How many more can be held, and are given.</param>
    [ForMods]
    private void Expand(string what, int by)
    {
        Inventory.Expand(what, by);
        Inventory.Add(what, by);
    }

    /// <summary>Takes <paramref name="quantity"/> of <paramref name="what"/> from the player, and says whether they had it: where they had not, none is taken.</summary>
    /// <param name="what">The amount, by its name, as "missiles".</param>
    /// <param name="quantity">How much is taken.</param>
    /// <returns>Whether they had it, and it was taken.</returns>
    [ForMods]
    private bool Spend(string what, int quantity) => Inventory.Spend(what, quantity);

    /// <summary>Whether the player holds <paramref name="action"/>: "left", "jump", "attack" and the others their bindings name.</summary>
    /// <param name="action">The action, by its name, as "jump".</param>
    /// <returns>Whether it is held on this update.</returns>
    [ForMods]
    private bool Holds(string action) => Input.IsHeld(new GameAction(action));

    /// <summary>Whether the player began to hold <paramref name="action"/> on this update.</summary>
    /// <param name="action">The action, by its name, as "jump".</param>
    /// <returns>Whether it was pressed on this update and not before.</returns>
    [ForMods]
    private bool Pressed(string action) => Input.WasPressed(new GameAction(action));

    /// <summary>The player's speed across and down, an update.</summary>
    [ForMods]
    private PixelVelocity Speed => Velocity;

    /// <summary>Moves the player across by <paramref name="distance"/> as far as the room lets them, and says whether it stopped them: for a state of code's.</summary>
    /// <param name="distance">How far, in pixels; less than nothing for leftward.</param>
    /// <returns>Whether something stopped them short.</returns>
    [ForMods("move_across")]
    private Collision.MoveResult MoveAcrossFor(Pixels distance) => MoveBodyAcross(distance, BodyMoves);

    /// <summary>Moves the player down by <paramref name="distance"/>, or up where that is less than nothing, as far as the room lets them, and says whether it stopped them: for a state of code's.</summary>
    /// <param name="distance">How far, in pixels; less than nothing for upward.</param>
    /// <returns>Whether something stopped them short.</returns>
    [ForMods("move_down")]
    private Collision.MoveResult MoveDownFor(Pixels distance) => MoveBodyDown(distance, BodyMoves);

    /// <summary>Puts the player in the state that is the code <paramref name="file"/>, a path in the mod, until it finishes.</summary>
    /// <param name="file">The file of code, by its path in the mod, as "code/lifted.luau".</param>
    [ForMods]
    private void EnterState(string file) => ChangeState(new ScriptedState(file));
}
