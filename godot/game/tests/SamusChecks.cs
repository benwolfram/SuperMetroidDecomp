using Engine.Actors.Components;
using Engine.World;
using Godot;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Tests.Glitches;

namespace Game.Tests;

/// <summary>Checks of Samus as her scene and her data file set her up on the engine's player controller.</summary>
public sealed class SamusChecks
{
    [Check]
    public void TheMorphBallSwitchesOnTheLowFormAndTheSpringBallItsJump()
    {
        using GlitchPlay play = InPlay();
        Samus samus = play.Samus;
        Expect.False(samus.MayCrawl);
        Expect.False(samus.MayJumpWhileCrawling);

        samus.Inventory.Grant(Equipment.MorphBall);
        Expect.True(samus.MayCrawl);
        Expect.False(samus.MayJumpWhileCrawling);

        samus.Inventory.Grant(Equipment.SpringBall);
        Expect.True(samus.MayJumpWhileCrawling);

        samus.Inventory.Switch(Equipment.MorphBall, false);
        Expect.False(samus.MayCrawl);
    }

    [Check]
    public void TheEquipmentHerDataNamesIsEquipmentTheGameHas()
    {
        using GlitchPlay play = InPlay();
        foreach (string needed in new[] { play.Samus.Values.CrawlNeeds, play.Samus.Values.JumpWhileCrawlingNeeds })
            Expect.True(needed.Length == 0 || Equipment.All.Contains(needed), needed);
    }

    /// <summary>
    /// Her visor's beam, thrown out ahead of her, lights what she faces and not her own body, while the glint on her glass
    /// and her glow facing the screen light her: every picture of hers takes the light thrown behind what is in front but
    /// her beam's, and her beam alone does not reach what throws it.
    /// </summary>
    [Check]
    public void HerVisorBeamLightsWhatSheFacesNotHerOwnBody()
    {
        using GlitchPlay play = InPlay();
        play.Step();
        List<ActorVisual> pictures = [];
        void Collect(Node node)
        {
            foreach (Node child in node.GetChildren(true))
            {
                if (child is ActorVisual picture)
                    pictures.Add(picture);
                Collect(child);
            }
        }

        Collect(play.Samus.GetNode("Visual"));
        Expect.True(pictures.Count > 1, $"her pictures are found: {pictures.Count}");
        foreach (ActorVisual picture in pictures)
        {
            picture._Process(0);
            Expect.True(picture.ThrowsLight, $"{picture.Name} throws her visor's light");
            Expect.Equal(0, picture.LightMask & BehindFront.Mask, $"{picture.Name} is not lit by her beam");
            Expect.Equal(BehindFront.Thrower, picture.LightMask & BehindFront.Thrower, $"{picture.Name} is lit by her glint and glow");
        }

        Node visor = play.Samus.GetChildren(true).OfType<VisorLight>().Single();
        Expect.Equal(0, visor.GetNode<PointLight2D>("Beam").RangeItemCullMask & BehindFront.Thrower, "her beam does not reach her");
        Expect.Equal(BehindFront.Mask, visor.GetNode<PointLight2D>("Beam").RangeItemCullMask & BehindFront.Mask, "her beam lights what she faces");
        foreach (string glow in new[] { "Glint", "Front" })
            Expect.Equal(BehindFront.Thrower, visor.GetNode<PointLight2D>(glow).RangeItemCullMask & BehindFront.Thrower, $"her {glow} reaches her");
    }

    /// <summary>Samus in play with nothing, her data file read as she entered the room.</summary>
    private static GlitchPlay InPlay() =>
        new(GlitchRoom.Open("samus", 16, 16, (_, row) => row == 14), PixelPosition.FromWhole(128, 203), Facing.Right);
}
