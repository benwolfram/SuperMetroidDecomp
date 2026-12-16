using Godot;

namespace Engine.Actors.Components;

/// <summary>
/// A limb of a picture turned about its joint (<see cref="ActorVisual.Bend"/>): the strip <see cref="HalfWidth"/> to each
/// side of the line from <see cref="Joint"/> along <see cref="Along"/>, from <see cref="From"/> out past the picture's
/// edge, is drawn turned by <see cref="Angle"/> radians, clockwise on the screen, about the joint. Places are the
/// visual's own, where the picture shows, in pixels, and are measured to pixels' edges: a pixel's middle is half a pixel in.
/// </summary>
public readonly record struct PictureBend(Vector2 Joint, Vector2 Along, float From, float HalfWidth, float Angle);
