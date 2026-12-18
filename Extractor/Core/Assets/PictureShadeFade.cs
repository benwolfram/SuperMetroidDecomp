namespace SuperMetroid.Core.Assets;

/// <summary>
/// A fade between two shadings of a picture (#2215), a colour effect a draw publishes as a shader parameter: each of the
/// picture's colours shows partway from what <paramref name="From"/> shows over the colours shaded so far to what
/// <paramref name="To"/> shows over them, <paramref name="Progress"/> of the way, as the backend blends a fade (#2294, #2563).
/// A fade started while another runs starts from that fade: its <paramref name="From"/> holds it.
/// </summary>
/// <param name="From">The shading the fade starts from, laid over the colours shaded so far.</param>
/// <param name="To">The shading the fade ends on, laid over the colours shaded so far.</param>
/// <param name="Progress">How far the fade has come, from showing <paramref name="From"/> to showing <paramref name="To"/>.</param>
public sealed partial record PictureShadeFade(PictureShading From, PictureShading To, FadeLevel Progress)
{
}
