using Engine.Tests;
using Godot;

namespace Game.Tests;

/// <summary>Checks of what of the screen the water on the visor's glass reads afresh (<see cref="GlassDropsView"/>).</summary>
public sealed class GlassReadChecks
{
    [Check]
    public void ABeadReadsAsFarAboutItsMiddleAsItsLensBendsInTheRenderTargetsWholePixels()
    {
        // Drawn 2.6 across at a scale of one: 4.7 of that and fifteen pixels of three, each way, then doubled and moved.
        var toTarget = new Transform2D(new Vector2(2, 0), new Vector2(0, 2), new Vector2(10, -4));
        GlassDrops.Bead[] beads = [new GlassDrops.Bead { At = new Vector2(100, 50), Radius = 2 }];
        Expect.Equal(new Rect2(95, -19, 230, 230), GlassDropsView.ReadArea(toTarget, beads, [], 1, 3));
    }

    [Check]
    public void ATrailReadsAlongItsPointsAndThePixelBesideIt()
    {
        var trail = new GlassDrops.Trail { Width = 2 };
        trail.Points.AddRange([new Vector2(10, 10), new Vector2(10, 30)]);
        Expect.Equal(new Rect2(1, 1, 18, 38), GlassDropsView.ReadArea(Transform2D.Identity, [], [trail], 1, 3));
    }

    [Check]
    public void BeadsAndTrailsReadAllOfWhatEachReads()
    {
        var trail = new GlassDrops.Trail { Width = 2 };
        trail.Points.AddRange([new Vector2(10, 10), new Vector2(10, 30)]);
        GlassDrops.Bead[] beads = [new GlassDrops.Bead { At = new Vector2(100, 50), Radius = 2 }];
        Expect.Equal(new Rect2(1, -8, 157, 116), GlassDropsView.ReadArea(Transform2D.Identity, beads, [trail], 1, 3));
    }
}
