using Engine.Shared;

namespace Game;

/// <summary>
/// The numbers of the grapple beam's swing, as the cartridge has them. Speeds of turning are in 256ths of an angle
/// step an update, a step being a 256th of a turn; lengths are in pixels.
/// </summary>
/// <remarks>
/// Read from the group "swing" of the grapple's values in Samus's data file:
/// <code>
/// "swing": {
///   "gravity": 24, "push": 12, "correction": 5, "most_turning": 1152, "jump_kick": 768, "kick_decay": 6,
///   "still_kick": 256, "resting_turning": 256,
///   "submerged_share": 2, "submerged_turn_share": 5, "submerged_turn_parts": 8, "upper_share": 4,
///   "bounce_updates": 16, "length_step": 2, "shortest": 8, "longest_let_out": 63, "length_cap": 64,
///   "shortening_probe": 8, "lengthening_probe": 56, "body_point_spacing": 8, "body_points": 6, "stopping_points": 2,
///   "anchor_toward_positive": 8, "anchor_toward_negative": 7,
///   "release_lead": 64, "release_lead_per_step": 3, "retraction": -8, "long_line": 64, "long_line_shortening": 24,
///   "fast_turning": 64, "wall_jump_window": 30, "wall_jump_probe": 16,
///   "stops": [ { "angle": 54912, "kind": "held", "facing": "right", "x": -30, "y": -24 } ],
///   "body_left": [ { "x": 0, "y": -15 } ], "body_right": [ { "x": 0, "y": -14 } ]
/// }
/// </code>
/// "body_left" and "body_right" give, for each of the ways the line can run from her counted round from straight
/// up, where her place lies from the end of the line she holds, facing left and facing right. "stops" lists the
/// exact angles, in 65536ths of a turn, at which a swing stopped by her hand on the shortest line leaves her in a
/// pose of its own: held crouched ("held") or against a wall ("wall"), facing as it says, at the place given from
/// what holds the line.
/// </remarks>
public sealed class GrappleSwingRules
{
    private GrappleSwingRules(GrappleSwingData data)
    {
        Numbers = data;
        Stops =
        [
            .. data.Stops.Select(stop => new Stop(
                stop.Angle,
                stop.Kind switch
                {
                    "held" => false,
                    "wall" => true,
                    string kind => throw new InvalidDataException($"The grapple's swing gives a stop the kind \"{kind}\", which is neither held nor wall."),
                },
                stop.Facing == "left",
                PixelOffset.FromWhole(stop.X, stop.Y))),
        ];
        BodyLeft = [.. data.BodyLeft.Select(place => PixelOffset.FromWhole(place.X, place.Y))];
        BodyRight = [.. data.BodyRight.Select(place => PixelOffset.FromWhole(place.X, place.Y))];
        if (BodyLeft.Count == 0 || BodyLeft.Count != BodyRight.Count || Turns.PerTurn % BodyLeft.Count != 0)
            throw new InvalidDataException("The grapple's swing gives its body places for a number of ways that does not divide the turn, or not the same number facing each way.");
    }

    /// <summary>The swing <paramref name="data"/> writes.</summary>
    /// <exception cref="InvalidDataException">A stop is of no kind there is, or the body places do not divide the turn.</exception>
    public static GrappleSwingRules From(GrappleSwingData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        return new GrappleSwingRules(data);
    }

    /// <summary>The swing's numbers.</summary>
    public GrappleSwingData Numbers { get; }

    /// <summary>The angles at which a swing stopped by her hand leaves her in a pose of its own.</summary>
    public IReadOnlyList<Stop> Stops { get; }

    /// <summary>One such angle: the line's angle in parts of a step, whether she is left against a wall or held crouched, the way she faces, and her place from what holds the line.</summary>
    public sealed record Stop(int Angle, bool GrabsWall, bool FacesLeft, PixelOffset Place);

    /// <summary>Where her place lies from the end of the line she holds, facing left, for each way the line can run.</summary>
    public IReadOnlyList<PixelOffset> BodyLeft { get; }

    /// <summary>Where her place lies from the end of the line she holds, facing right, for each way the line can run.</summary>
    public IReadOnlyList<PixelOffset> BodyRight { get; }
}
