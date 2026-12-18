namespace SuperMetroid.Core.Frontend.Intro;

/// <summary>
/// The written key of each <see cref="IntroScenePage"/> (#2520), written out so renaming a member never changes a
/// name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class IntroScenePageKeys
{
    /// <summary>Each IntroScenePage member's written key.</summary>
    internal static WrittenKeys<IntroScenePage> Written { get; } = new(new Dictionary<IntroScenePage, string>
    {
        [IntroScenePage.MotherBrainRoom] = "MotherBrainRoom",
        [IntroScenePage.BabyDiscoveryRoom] = "BabyDiscoveryRoom",
        [IntroScenePage.ScientistDelivery] = "ScientistDelivery",
        [IntroScenePage.ScientistExamination] = "ScientistExamination",
    });
}
