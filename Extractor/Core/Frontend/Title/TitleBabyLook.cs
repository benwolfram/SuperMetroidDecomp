namespace SuperMetroid.Core.Frontend.Title;

/// <summary>What the title's Baby Metroid shows at one moment of its animation: its pose, and whether it glows in that pose's cry colours.</summary>
/// <param name="Pose">The pose.</param>
/// <param name="Crying">Whether it shows the pose in the colours it has as it cries, not its own.</param>
internal readonly partial record struct TitleBabyLook(TitleBabyPose Pose, bool Crying);
