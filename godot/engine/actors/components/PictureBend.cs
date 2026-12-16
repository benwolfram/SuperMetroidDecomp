using Godot;

namespace Engine.Actors.Components;

/// <summary>
/// A limb of a picture turned about its joint (<see cref="ActorVisual.Bend"/>): the part of the picture inside
/// <see cref="Limb"/>, a shape given by its corners from <see cref="Joint"/>, is drawn turned by <see cref="Angle"/>
/// radians, clockwise on the screen, about the joint. Places are the visual's own, where the picture shows, in pixels,
/// and are measured to pixels' edges: a pixel's middle is half a pixel in. Bends are told apart by their shape's array,
/// not its corners, so a limb's shape is best kept in one array and given again each time.
/// </summary>
public readonly record struct PictureBend(Vector2 Joint, Vector2[] Limb, float Angle);
