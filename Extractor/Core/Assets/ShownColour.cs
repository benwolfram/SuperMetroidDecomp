namespace SuperMetroid.Core.Assets;

/// <summary>
/// A colour a frame shows that the backend works out (#2563): a plain colour; a picture's backdrop colour under the shading
/// its pictures show, as a room's backdrop shows under the room's fades; or a colour at a level of a fade between black and
/// itself, as the opening's backdrop shows under its crossfade and a white wash as it fades. The simulation names it; the
/// backend shows it, blending any fade (<c>ShownWith</c>).
/// </summary>
public abstract partial record ShownColour
{
}
