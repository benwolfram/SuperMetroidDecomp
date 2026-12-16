using Engine.World;

namespace Engine.Actors;

/// <summary>The decisions of how a player moves (<see cref="Decision"/>).</summary>
[Engine.Mods.ModNames("Decisions")]
public static class PlayerDecisions
{
    /// <summary>A landing with speed across holds the player still while they settle: they neither move nor slow, keeping their speed for whatever they do next.</summary>
    public static Decision LandingHoldsStill { get; } = new("landing_holds_still");

    /// <summary>One who walks or rolls off a floor keeps the speed up or down they had, in place of falling from rest.</summary>
    public static Decision FallKeepsSpeedOffFloor { get; } = new("fall_keeps_speed_off_floor");

    /// <summary>The low form, where it may jump, rolling on the ground with the dash action held builds the dash as a run does.</summary>
    public static Decision RollingBuildsDash { get; } = new("rolling_builds_dash");

    /// <summary>The low form, where it may jump, falls as it moves in a jump of its own.</summary>
    public static Decision LowFormFallsAsJump { get; } = new("low_form_falls_as_jump");

    /// <summary>A jump gathering itself listens to nothing before its last update.</summary>
    public static Decision JumpGathersUnheard { get; } = new("jump_gathers_unheard");

    /// <summary>A wall jump is steered as any jump is, with no push of its own away from the wall.</summary>
    public static Decision WallJumpSteered { get; } = new("wall_jump_steered");

    /// <summary>The safety a hurt left the player outlasts an attack of their body on what it touches.</summary>
    public static Decision SafetyOutlastsAttack { get; } = new("safety_outlasts_attack");

    /// <summary>Every one of them.</summary>
    public static IReadOnlyList<Decision> All { get; } =
        [LandingHoldsStill, FallKeepsSpeedOffFloor, RollingBuildsDash, LowFormFallsAsJump, JumpGathersUnheard, WallJumpSteered, SafetyOutlastsAttack];
}
