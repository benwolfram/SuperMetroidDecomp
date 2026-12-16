using Engine.Actors;
using Engine.Content;
using Game.Data;
using Godot;

namespace Game;

/// <summary>
/// What play needs to know of how far a spin's or a wall jump's pictures have got: the cartridge times her spin's
/// sound and her screw attack's glow by them. She counts it herself, once an update as her update ends. A spin jump's
/// own pictures are counted by its state (<see cref="SpinJumpingState.CountedPicture"/>), which her visual shows.
/// </summary>
public partial class Samus
{
    /// <summary>Which spin a wall jump goes into once its launch has been shown.</summary>
    private enum WallJumpSpin
    {
        /// <summary>None yet: it is still launching.</summary>
        None,

        /// <summary>The plain spin.</summary>
        Plain,

        /// <summary>The space jump's.</summary>
        Space,

        /// <summary>The screw attack's.</summary>
        Screw,
    }

    /// <summary>The spin or wall jump state last counted, to tell a new one from the one going on.</summary>
    private PlayerState? _spinSeen;

    /// <summary>How many updates she has been in that state: none on the update it began.</summary>
    private int _spinUpdates;

    /// <summary>How many updates since her wall jump began, through the spin it goes into; below nothing with none under way.</summary>
    private int _wallJumpUpdates = -1;

    private WallJumpSpin _wallJumpSpin;

    /// <summary>
    /// The look of the wall jump she is in, the spin it has gone into once its launch has been shown; null with no
    /// wall jump under way.
    /// </summary>
    public string? WallJumpLook => _wallJumpUpdates < 0 ? null : _wallJumpSpin switch
    {
        WallJumpSpin.Screw => "wall_jump_screw",
        WallJumpSpin.Space => "wall_jump_space",
        WallJumpSpin.Plain => "wall_jump_spinning",
        _ => "wall_jumping",
    };

    /// <summary>
    /// The sound of the spin she is in, as the cartridge picks it to ask for again; null when she is in none. A spin
    /// jump's is its look's. A wall jump's is the plain spin's through its launch, and from then on that of the spin
    /// it went into.
    /// </summary>
    public string? SpinSound => State switch
    {
        WallJumpingState or SpinJumpingState { IsOfWallJump: true } when _wallJumpUpdates >= 0 => _wallJumpSpin switch
        {
            WallJumpSpin.Screw => Sounds.ScrewAttack,
            WallJumpSpin.Space => Sounds.SpaceJump,
            _ => Sounds.SpinJump,
        },
        SpinJumpingState spin => spin.ShownSound,
        _ => null,
    };

    /// <summary>
    /// A wall jump's body is an attack once its spin is shown, from the update after its launch has run out: the
    /// screw attack's where it went into that spin, else the charged spin's where her charge has reached it, whether
    /// it went into the plain spin or the space jump's. Its launch is harmless, charged or not. The cartridge's wall
    /// jump says so as its movement begins, by how far its pictures have got (Classic: <c>StepWallJump</c>).
    /// </summary>
    private void StrikeInWallJump()
    {
        // With the rule the wall jump strikes from its first update, by what is switched on and the charge ($90:A734).
        if (State is WallJumpingState && Decides(Decisions.WallJumpStrikesAtOnce))
        {
            if (Inventory.Can(Abilities.ScrewAttack) && Power(HitKinds.ScrewAttack) is { } screwing)
                screwing.IsActive = true;
            else if (!Inventory.Can(Abilities.ScrewAttack) && ChargeReaches(Values.ChargedSpinUpdates) && Power(HitKinds.ChargedSpin) is { } spinning)
                spinning.IsActive = true;
            return;
        }

        if (State is not WallJumpingState || _wallJumpSpin == WallJumpSpin.None)
            return;
        if (_wallJumpSpin == WallJumpSpin.Screw && Power(HitKinds.ScrewAttack) is { } screw)
            screw.IsActive = true;
        else if (_wallJumpSpin != WallJumpSpin.Screw && ChargeReaches(Values.ChargedSpinUpdates) && Power(HitKinds.ChargedSpin) is { } charged)
            charged.IsActive = true;
    }

    /// <summary>
    /// Counts her spin on by one update, as her update ends. A wall jump's count runs on through the spin it lets go
    /// into. As its launch runs out the spin it goes into is chosen, once: the plain one with her head under a liquid
    /// and no gravity suit, else the screw attack's, else the space jump's, by what is switched on.
    /// </summary>
    private void CountSpin()
    {
        if (State is not (SpinJumpingState or WallJumpingState))
        {
            (_spinSeen, _spinUpdates, _wallJumpUpdates, _wallJumpSpin) = (null, 0, -1, WallJumpSpin.None);
            return;
        }

        if (ReferenceEquals(State, _spinSeen))
        {
            _spinUpdates++;
            if (_wallJumpUpdates >= 0)
                _wallJumpUpdates++;
        }
        else
        {
            bool goesOn = State is SpinJumpingState { IsOfWallJump: true } && _wallJumpUpdates >= 0;
            (_spinSeen, _spinUpdates) = (State, 0);
            if (State is WallJumpingState)
                (_wallJumpUpdates, _wallJumpSpin) = (0, WallJumpSpin.None);
            else if (goesOn)
                _wallJumpUpdates++;
            else
                (_wallJumpUpdates, _wallJumpSpin) = (-1, WallJumpSpin.None);
        }

        if (_wallJumpUpdates >= Values.WallJumpLaunchUpdates && _wallJumpSpin == WallJumpSpin.None)
        {
            _wallJumpSpin = !Inventory.Can(Abilities.FreeInLiquid) && IsWhollyInLiquid ? WallJumpSpin.Plain
                : Inventory.Can(Abilities.ScrewAttack) ? WallJumpSpin.Screw
                : Inventory.Can(Abilities.SpaceJump) ? WallJumpSpin.Space
                : WallJumpSpin.Plain;
        }
    }

    /// <summary>
    /// VARIA's speedkeep (#3029): out of a plain jump, a fall or a spin, a landing with speed across runs on at it, as
    /// the patch lands her in the running pose when she has momentum.
    /// </summary>
    public override bool KeepsSpeedLanding(PlayerState from) =>
        from is JumpingState or FallingState or WallJumpingState or SpinJumpingState &&
        Game.Settings.CartridgePlay.Allows(Room.Session, Game.Settings.PlayerSettings.Speedkeep);
}
