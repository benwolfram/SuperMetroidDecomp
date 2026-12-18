namespace SuperMetroid.Core.Assets;

/// <summary>
/// A colour effect a draw publishes as a shader parameter (#1512): a function of each colour its picture shows, after its
/// shades, such as a fade or a flash. An effect that moves colours between a picture's inks, such as a cycle, cannot be
/// one: it is a <see cref="PictureShade"/> the extractor pre-colours. A fade names how far it has come (<see cref="FadeLevel"/>).
/// </summary>
public abstract partial record ColourEffect
{
}
