namespace SuperMetroid.Core.Frontend.Intro.Artwork;

/// <summary>
/// The written key of each <see cref="CinematicSpriteFamily"/> (#2520), written out so renaming a member never
/// changes a name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class CinematicSpriteFamilyKeys
{
    /// <summary>Each CinematicSpriteFamily member's written key.</summary>
    internal static WrittenKeys<CinematicSpriteFamily> Written { get; } = new(new Dictionary<CinematicSpriteFamily, string>
    {
        [CinematicSpriteFamily.IntroDiscoveryActor] = "IntroDiscoveryActor",
        [CinematicSpriteFamily.IntroEggEffect] = "IntroEggEffect",
        [CinematicSpriteFamily.IntroRinka] = "IntroRinka",
        [CinematicSpriteFamily.IntroScientist] = "IntroScientist",
        [CinematicSpriteFamily.IntroMotherBrain] = "IntroMotherBrain",
        [CinematicSpriteFamily.IntroMotherBrainExplosion] = "IntroMotherBrainExplosion",
        [CinematicSpriteFamily.IntroCaret] = "IntroCaret",
        [CinematicSpriteFamily.IntroNextPageArrow] = "IntroNextPageArrow",
        [CinematicSpriteFamily.CeresFlight] = "CeresFlight",
        [CinematicSpriteFamily.CeresDestruction] = "CeresDestruction",
        [CinematicSpriteFamily.EndingCloud] = "EndingCloud",
        [CinematicSpriteFamily.EndingExplosion] = "EndingExplosion",
        [CinematicSpriteFamily.EndingCompletionText] = "EndingCompletionText",
        [CinematicSpriteFamily.EndingReward] = "EndingReward",
        [CinematicSpriteFamily.EndingLogo] = "EndingLogo",
        [CinematicSpriteFamily.EndingAnimalEscape] = "EndingAnimalEscape",
    });
}
