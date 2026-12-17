using Godot;

namespace Engine.Actors.Components;

/// <summary>
/// A limb of a picture turned about its joint (<see cref="ActorVisual.Bend"/>): the part of the picture inside
/// <see cref="Limb"/>, a shape given by its corners from <see cref="Joint"/>, is drawn turned by <see cref="Angle"/>
/// radians, clockwise on the screen, about the joint. Places are the visual's own, where the picture shows, in pixels,
/// and are measured to pixels' edges: a pixel's middle is half a pixel in. Bends are told apart by their shape's array,
/// not its corners, so a limb's shape is best kept in one array and given again each time. The limb drawn may be
/// another picture's (<see cref="From"/>) in place of the one cut out, and may be drawn <see cref="Behind"/> the rest
/// of the picture, showing only where that is clear, as a limb on the body's far side does.
/// A limb that <see cref="Leans"/> is not turned: each of its rows is slid across by whole pixels, as far as the turn
/// would take it, so a small lean keeps every pixel of it.
/// </summary>
public readonly record struct PictureBend(Vector2 Joint, Vector2[] Limb, float Angle, PictureLimb? From = null, bool Behind = false, bool Leans = false);

/// <summary>
/// A limb taken from another picture to be drawn turned in a bent one (<see cref="PictureBend.From"/>): the part of
/// <see cref="Picture"/> inside <see cref="Limb"/>, about <see cref="Joint"/>, both in that picture's own pixels from
/// its top left corner, measured to pixels' edges; <see cref="Mirrored"/> left to right about the joint before it is
/// turned. The picture is as large a pixel as the one it is drawn in.
/// </summary>
public sealed record PictureLimb(string Picture, Vector2 Joint, Vector2[] Limb, bool Mirrored);
