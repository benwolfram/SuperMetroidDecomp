namespace SuperMetroid.Core.Frontend.Title;

/// <summary>
/// The written key of each <see cref="TitleBabyPose"/> (#2520), written out so renaming a member never changes a name
/// the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class TitleBabyPoseKeys
{
    /// <summary>Each TitleBabyPose member's written key.</summary>
    internal static WrittenKeys<TitleBabyPose> Written { get; } = new(new Dictionary<TitleBabyPose, string>
    {
        [TitleBabyPose.Closed] = "Closed",
        [TitleBabyPose.Middle] = "Middle",
        [TitleBabyPose.Open] = "Open",
    });
}
