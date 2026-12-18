using SuperMetroid.Core;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Samus.Death;
using SuperMetroid.Core.Samus.Drawing;
using SuperMetroid.Core.Samus.Poses;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// What the game binds of Samus's extracted body (#1616, #1638): each pose's art origin, every body frame the body sheet
/// pictures with where that frame places the body, the frames her body can show with the picture each draws, her death
/// steps and the arm cannon's layout. The extracted <c>samus-body.json</c> holds the art origins, frames and shown frames,
/// each frame by its name in the pose's animation (#2048); the tables, compositions and sprite parts the extractor composed the
/// body sheet from are cartridge data (<see cref="SamusBodySources"/>), and the body sheet's frames are named from this.
/// </summary>
public sealed partial class SamusBodyBinding
{
    /// <summary>The animation frames a pose's body pictures are covered for: the animation frame is a byte.</summary>
    internal const int AnimationFrames = SamusBodySheetDefinitions.AnimationFrames;

    /// <summary>Each pose's art origin.</summary>
    internal readonly Dictionary<SamusPoseId, int> artOrigins;
    /// <summary>Each pose's pictured body frames, in animation order: where each animation frame places the body.</summary>
    internal readonly Dictionary<SamusPoseId, SortedDictionary<SamusAnimationFrame, int>> frames;

    /// <summary>Validates and holds the body the game binds.</summary>
    /// <param name="artOrigins">Each pose with a record's art origin.</param>
    /// <param name="frames">
    /// Each pose with a record's pictured body frames, by frame of the pose's animation: how many pixels above Samus's drawn
    /// point the frame's body origin sits. A pose the body sheet pictures no frame of has none.
    /// </param>
    /// <param name="shownFrames">The frames her body can show in each pose and the picture frame each draws.</param>
    /// <param name="deathSteps">The order her death sequence steps through and the room's whiteout colours.</param>
    /// <param name="armCannon">Each pose's arm-cannon placement.</param>
    /// <exception cref="InvalidDataException">The art origins or the frames do not cover exactly the poses with records.</exception>
    internal SamusBodyBinding(IReadOnlyDictionary<SamusPoseId, int> artOrigins,
        IReadOnlyDictionary<SamusPoseId, IReadOnlyDictionary<SamusAnimationFrame, int>> frames, SamusShownFrames shownFrames,
        SamusDeathSteps deathSteps, SamusArmCannonLayout armCannon)
    {
        Ensure.NotNull(artOrigins);
        Ensure.NotNull(frames);
        ShownFrames = Ensure.NotNull(shownFrames);
        DeathSteps = Ensure.NotNull(deathSteps);
        ArmCannon = Ensure.NotNull(armCannon);
        if (!SamusPoseNumbers.CoversRecordedPoses(artOrigins) || !SamusPoseNumbers.CoversRecordedPoses(frames) ||
            !SamusPoseNumbers.CoversRecordedPoses(shownFrames.PictureFrames) || frames.Values.Any(pose => pose is null))
            throw new InvalidDataException("Samus body art origins, frames and shown frames do not cover exactly the poses with records.");
        this.artOrigins = artOrigins.ToDictionary();
        this.frames = frames.ToDictionary(pose => pose.Key, pose => new SortedDictionary<SamusAnimationFrame, int>(pose.Value.ToDictionary(),
            SamusAnimationDelays.AnimationForPose(pose.Key).FrameOrder));
        Frames = [.. SamusPoseIdKeys.ListedOrder.Where(this.frames.ContainsKey)
            .SelectMany(pose => this.frames[pose].Keys.Select(frame => new SamusBodyFrame(pose, frame)))];
        Gameplay = new SamusBodyArtwork(new SamusBodyArtworkContent
        {
            OriginRises = this.frames.ToDictionary(pose => pose.Key, pose => (IReadOnlyDictionary<SamusAnimationFrame, int>)pose.Value),
            ArtOrigins = this.artOrigins,
            DeathSteps = deathSteps,
            ArmCannon = armCannon.Gameplay,
        });
    }

    /// <summary>What the game reads of the body.</summary>
    public SamusBodyArtwork Gameplay { get; }

    /// <summary>The frames her body can show in each pose and the picture frame each draws, which the game draws by.</summary>
    public SamusShownFrames ShownFrames { get; }

    /// <summary>
    /// Every body frame the body sheet pictures, in the assets' listed pose order (#2556) and each pose's frame order:
    /// the frames the game can
    /// draw, which name the sheet's frames.
    /// </summary>
    public IReadOnlyList<SamusBodyFrame> Frames { get; }

    /// <summary>The order her death sequence steps through and the room's whiteout colours (#1512).</summary>
    public SamusDeathSteps DeathSteps { get; }

    /// <summary>Each pose's arm-cannon placement.</summary>
    public SamusArmCannonLayout ArmCannon { get; }
}
