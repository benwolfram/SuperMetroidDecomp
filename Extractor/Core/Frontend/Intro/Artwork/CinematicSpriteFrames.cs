namespace SuperMetroid.Core.Frontend.Intro.Artwork;

/// <summary>The names of the cinematic families' frames on their screens' sprite sheets (#1392).</summary>
internal static partial class CinematicSpriteFrames
{
    /// <summary>The sheet's frame for <paramref name="family"/>'s composition of <paramref name="pose"/>.</summary>
    internal static string FrameName(CinematicSpriteFamily family, CinematicSpritePose pose) =>
        $"{CinematicSpriteFamilyKeys.Written.Of(family)}.{CinematicSpritePoseKeys.Written.Of(pose)}";
}
