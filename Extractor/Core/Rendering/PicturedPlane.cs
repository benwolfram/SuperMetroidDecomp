using System.Collections.Immutable;

namespace SuperMetroid.Core.Rendering;

/// <summary>
/// A frontend background drawn from placed pictures (#1467, #1555): extracted pictures, each at its plane pixel, in drawing
/// order, a later picture covering an earlier one where it is opaque. The plane has no edges and does not repeat: a
/// picture shows only at its own place, and where no picture lies the plane shows nothing.
/// </summary>
public sealed partial class PicturedPlane : IEquatable<PicturedPlane>
{
    /// <summary>The placed pictures, earliest first.</summary>
    public ImmutableArray<PlacedPlanePicture> Pictures { get; }

    /// <inheritdoc />
    public bool Equals(PicturedPlane? other) =>
        other is not null && Pictures.AsSpan().SequenceEqual(other.Pictures.AsSpan());

    /// <inheritdoc />
    public override int GetHashCode() => Pictures.Length;
}
