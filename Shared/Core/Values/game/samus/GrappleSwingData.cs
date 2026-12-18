namespace Rebirth.Values;

/// <summary>
/// The numbers of the grapple beam's swing, as the cartridge has them. Speeds of turning are in 256ths of an angle step
/// an update, a step being a 256th of a turn; lengths are in pixels.
/// </summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class GrappleSwingData
{
    /// <summary>What swings her back toward hanging straight down each update, in the lower half of the turn.</summary>
    public int Gravity { get; set; }

    /// <summary>What a held direction adds to the swing each update.</summary>
    public int Push { get; set; }

    /// <summary>What is added besides when the swing turns against the side she hangs on.</summary>
    public int Correction { get; set; }

    /// <summary>The fastest the swing turns, either way.</summary>
    public int MostTurning { get; set; }

    /// <summary>The kick a fresh press of the jump gives the swing while a bounce off the ground lasts.</summary>
    public int JumpKick { get; set; }

    /// <summary>How much of that kick each update that meets nothing takes away.</summary>
    public int KickDecay { get; set; }

    /// <summary>The turning a held direction kicks a still swing hanging straight down to.</summary>
    public int StillKick { get; set; }

    /// <summary>A swing hanging straight down that turns slower than this stops.</summary>
    public int RestingTurning { get; set; }

    /// <summary>
    /// The share of gravity, of the push and of the jump's kick a swing under a liquid takes: one part in so many.
    /// </summary>
    public int SubmergedShare { get; set; }

    /// <summary>
    /// The parts of its turning, out of <see cref="SubmergedTurnParts"/>, a swing under a liquid turns through each
    /// update.
    /// </summary>
    public int SubmergedTurnShare { get; set; }

    /// <summary>The parts a swing's turning under a liquid divides into.</summary>
    public int SubmergedTurnParts { get; set; }

    /// <summary>
    /// The share of gravity and of the correction the swing takes above the level of what holds it: one part in so
    /// many.
    /// </summary>
    public int UpperShare { get; set; }

    /// <summary>The updates after a bounce off the ground in which the jump adds its kick.</summary>
    public int BounceUpdates { get; set; }

    /// <summary>How far a press of up or down draws the line in or lets it out each update.</summary>
    public int LengthStep { get; set; }

    /// <summary>The shortest the line is drawn in to.</summary>
    public int Shortest { get; set; }

    /// <summary>The longest down lets the line out to.</summary>
    public int LongestLetOut { get; set; }

    /// <summary>Down cuts a line this long or longer to this length instead of letting it out.</summary>
    public int LengthCap { get; set; }

    /// <summary>How far beyond the line's end the point a shortening line tests lies: her hand's end.</summary>
    public int ShorteningProbe { get; set; }

    /// <summary>How far beyond the line's end the point a lengthening line tests lies: her feet's end.</summary>
    public int LengtheningProbe { get; set; }

    /// <summary>
    /// How far apart the points along her body a swing tests are, the first this far beyond her hand.
    /// </summary>
    public int BodyPointSpacing { get; set; }

    /// <summary>How many points along her body a swing tests, from her hand toward her feet.</summary>
    public int BodyPoints { get; set; }

    /// <summary>
    /// The points nearest her hand whose strike, on the shortest line, stops the swing instead of bouncing it.
    /// </summary>
    public int StoppingPoints { get; set; }

    /// <summary>How far into its block what holds the line sits on an axis the line does not run back along.</summary>
    public int AnchorTowardPositive { get; set; }

    /// <summary>How far into its block what holds the line sits on an axis the line runs back along.</summary>
    public int AnchorTowardNegative { get; set; }

    /// <summary>The angle steps a still release's speed across leads the line by.</summary>
    public int ReleaseLead { get; set; }

    /// <summary>The angle steps that lead loses for each whole step of the swing's turning.</summary>
    public int ReleaseLeadPerStep { get; set; }

    /// <summary>How the line's length changes each update from the moment it takes hold: it draws itself in.</summary>
    public int Retraction { get; set; }

    /// <summary>A line this long or longer as it takes hold is shortened by <see cref="LongLineShortening"/>.</summary>
    public int LongLine { get; set; }

    /// <summary>How much a long line is shortened as it takes hold.</summary>
    public int LongLineShortening { get; set; }

    /// <summary>While the swing turns this fast or faster, either way, the view follows her slowly.</summary>
    public int FastTurning { get; set; }

    /// <summary>The updates after a wall held by the line is let go in which the jump still jumps off it.</summary>
    public int WallJumpWindow { get; set; }

    /// <summary>How far, in pixels, a wall is felt for on the side she faces in that window.</summary>
    public int WallJumpProbe { get; set; }

    /// <summary>
    /// The exact angles at which a swing stopped by her hand on the shortest line leaves her in a pose of its own.
    /// </summary>
    public List<GrappleStopData> Stops { get; set; } = [];

    /// <summary>
    /// Where her place lies from the end of the line she holds, facing left, for each way the line can run counted
    /// round from straight up.
    /// </summary>
    public List<Point> BodyLeft { get; set; } = [];

    /// <summary>
    /// Where her place lies from the end of the line she holds, facing right, for each way the line can run counted
    /// round from straight up.
    /// </summary>
    public List<Point> BodyRight { get; set; } = [];
}
