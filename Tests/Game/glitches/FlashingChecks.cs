using Engine.Configuration;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Shared;
using Engine.Tests;
using Game.Settings;

namespace Game.Tests.Glitches;

/// <summary>FLASHING (#5082): Samus is drawn on every other update after a hit and on an elevator with it on, and on them all with it off.</summary>
public sealed class FlashingChecks
{
    /// <summary>While she cannot be hurt again she is gone from every other update; with FLASHING off she is there on them all, half seen through, and whole once it is over.</summary>
    [Check]
    public void SamusFlickersAfterAHitOnlyWithFlashingOn()
    {
        foreach (bool flashing in new[] { true, false })
        {
            GlitchRoom room = GlitchRoom.Open("flashing", 16, 16, (_, row) => row == 12);
            using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
            play.Session.Configuration.Update<DisplaySettings>(group => group with { Flashing = flashing });
            play.Steps(4);
            play.Samus.BeInvincibleFor(20);
            ActorVisual picture = PictureOf(play);
            var shown = new List<bool>();
            for (int update = 0; update < 16; update++)
            {
                play.Step();
                shown.Add(picture.Visible);
                Expect.Equal(flashing ? 1f : 0.5f, picture.SelfModulate.A, $"flashing {flashing}, update {update}: how much of her is drawn");
            }

            for (int update = 1; update < shown.Count; update++)
                Expect.Equal(!flashing || !shown[update - 1], shown[update], $"flashing {flashing}, update {update}: she is shown");
            play.Steps(10);
            Expect.False(play.Samus.IsInvincible, $"flashing {flashing}: she can be hurt again");
            Expect.True(picture.Visible && picture.SelfModulate.A == 1, $"flashing {flashing}: she is whole again");
        }
    }

    /// <summary>Riding an elevator she is drawn on every other update, or with FLASHING off on them all; its pad goes from unlit to lit either way.</summary>
    [Check]
    public void AnElevatorsRideFlashesOnlyWithFlashingOn()
    {
        foreach (bool flashing in new[] { true, false })
        {
            using var play = new GlitchPlay("rooms/brinstar/morph_ball.room", PixelPosition.FromWhole(64, 64), Facing.Right);
            play.Session.Configuration.Update<DisplaySettings>(group => group with { Flashing = flashing });
            var journey = ElevatorJourney.Of(play.Session);
            journey.Begin(goesDown: true);
            journey.PassDoor();
            play.Samus.ChangeState(new RidingElevatorState());
            play.RestartThrough("ToElevatorToBlueBrinstar", Facing.Right);
            ActorVisual picture = PictureOf(play);
            ActorVisual pad = play.Room.GetChildren().OfType<Elevator>().First().GetNode<ActorVisual>("Visual");
            play.Steps(2);
            var shown = new List<bool>();
            var pads = new HashSet<string>();
            for (int update = 0; update < 16; update++)
            {
                play.Step();
                Expect.True(play.Samus.State is RidingElevatorState, $"flashing {flashing}, update {update}: she rides");
                shown.Add(picture.Visible && picture.Picture.Length > 0);
                pads.Add(pad.Picture);
            }

            for (int update = 1; update < shown.Count; update++)
                Expect.Equal(!flashing || !shown[update - 1], shown[update], $"flashing {flashing}, update {update}: she is shown");
            Expect.Equal("objects/elevator/elevator_pad_lit.png objects/elevator/elevator_pad_unlit.png",
                string.Join(" ", pads.Order(StringComparer.Ordinal)), $"flashing {flashing}: the pad's pictures");
        }
    }

    private static ActorVisual PictureOf(GlitchPlay play) => play.Samus.GetNode<ActorVisual>("Visual/Picture");
}
