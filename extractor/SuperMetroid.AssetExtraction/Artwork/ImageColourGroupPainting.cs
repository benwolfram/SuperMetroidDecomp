using System.Collections.Immutable;
using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// How the extractor records the colour groups it composes a sheet with (#1464): the group each palette index was
/// coloured from and the groups a frame's pixels use.
/// </summary>
internal static partial class ImageColourGroupPainting
{
    /// <summary>Every group, in the order the image keeps their colours.</summary>
    private static readonly ImmutableArray<ImageColourGroup> EveryGroup =
        [.. Enumerable.Range(0, ImageColourGroup.Count).Select(number => new ImageColourGroup(number))];

    /// <summary>The groups an image is coloured in, and the group an ink belongs to.</summary>
    extension(ImageColourGroup)
    {
        /// <summary>Every group, in the order the image keeps their colours.</summary>
        internal static ImmutableArray<ImageColourGroup> Every => EveryGroup;

        /// <summary>The group whose colours the image keeps at place <paramref name="number"/>.</summary>
        /// <exception cref="ArgumentOutOfRangeException">The place is not one of the image's groups.</exception>
        internal static ImageColourGroup Numbered(int number) => EveryGroup[Ensure.BetweenInclusive(0, ImageColourGroup.Count - 1, number)];
    }

    /// <summary>Reading which groups a set holds.</summary>
    extension(ImageColourGroups groups)
    {
        /// <summary>Whether the set holds <paramref name="group"/>.</summary>
        internal bool Contains(ImageColourGroup group) => (groups.Members & (1 << group.Number)) != 0;
    }

    /// <summary>Building the set of groups a frame's pixels use.</summary>
    extension(ImageColourGroups)
    {
        /// <summary>No group.</summary>
        internal static ImageColourGroups None => default;
    }

    /// <summary>Adding groups to a set.</summary>
    extension(ImageColourGroups groups)
    {
        /// <summary>This set with <paramref name="group"/> added.</summary>
        internal ImageColourGroups With(ImageColourGroup group) => new(groups.Members | (1 << group.Number));

        /// <summary>The groups either this set or <paramref name="other"/> holds.</summary>
        internal ImageColourGroups Union(ImageColourGroups other) => new(groups.Members | other.Members);
    }
}
