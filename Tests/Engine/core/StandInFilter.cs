using Engine.Core;
using Godot;

namespace Engine.Tests.Core;

/// <summary>A filter for the picture's checks, which draws nothing.</summary>
public sealed partial class StandInFilter : PictureFilter
{
    public override void Show(Texture2D picture, Vector2I size, int scale)
    {
    }
}
