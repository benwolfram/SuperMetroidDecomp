using SuperMetroid.Core.Samus.Grapple;

namespace SuperMetroid.Core.Samus.Artwork;

/// <summary>Displayed swing-picture selection only, as extracted (#1596); where Samus's body stands is the game's, not the pictures'.</summary>
public sealed partial class GrappleSwingFrames
{
    /// <summary>The extracted picture each swing direction shows.</summary>
    private readonly Dictionary<GrappleSwingDirection, GrappleSwingPicture> pictures;

    /// <summary>Copies the picture of every swing direction the extractor validated.</summary>
    /// <param name="pictures">The picture each <see cref="GrappleSwingDirection"/> shows.</param>
    /// <exception cref="ArgumentException">A swing direction shows no picture.</exception>
    internal GrappleSwingFrames(IReadOnlyDictionary<GrappleSwingDirection, GrappleSwingPicture> pictures)
    {
        Ensure.NotNull(pictures);
        if (pictures.Count != GrappleSwingDirection.Count || GrappleSwingDirection.All.Any(direction => !pictures.ContainsKey(direction)))
            throw new ArgumentException($"Grapple swing frames need a picture for each of {GrappleSwingDirection.Count} swing directions.", nameof(pictures));
        this.pictures = pictures.ToDictionary();
    }
}
