using Engine.Configuration;
using Engine.Core;
using Engine.Shared;
using Engine.Tests;
using Engine.World.Objects;
using Game.Settings;

namespace Game.Tests.Glitches;

/// <summary>An item's message stays up until a press closes it, as the cartridge's does (#5230).</summary>
public sealed class ItemMessageChecks
{
    /// <summary>
    /// #5230: Samus walks into the Morph Ball and lets go of everything as its message shows; the message is still up
    /// 1000 updates later, with the game's own controls and with the GBA scheme, which holds the manners of play with
    /// nothing pressed (she runs unasked), and with Redux's quicker messages and without. A press then closes it.
    /// </summary>
    [Check]
    public void AnItemsMessageStaysUpWithNothingPressed()
    {
        foreach (string? scheme in new[] { null, "gba" })
        {
            foreach (bool quick in new[] { false, true })
            {
                string named = $"{scheme ?? "the game's controls"}{(quick ? " with Redux's MESSAGE BOXES" : "")}";
                ProjectMod[] mods = [.. scheme is null ? [] : new[] { new ProjectMod(scheme) }, .. quick ? new[] { new ProjectMod("redux", "message_boxes") } : []];
                using var play = new GlitchPlay("rooms/brinstar/morph_ball.room", PixelPosition.FromWhole(1360, 680), Facing.Right,
                    projectMods: mods, tasSync: false);
                if (scheme is not null)
                    play.Session.Configuration.Update<ControlSettings>(group => group with { ControlStyle = scheme });
                Item ball = play.Room.Objects.OfType<Item>().Single(item => item.RememberedAs == "morph_ball_exposed_morph_ball");
                int x = ball.Position.X.Whole - 40;
                play.Restart(PixelPosition.FromWhole(x, play.RestingY(x, ball.Position.Y.Whole / 16 - 2)), Facing.Right);
                play.Steps(2);
                for (int update = 0; update < 300 && play.Session.Mode is not MessageBoxMode; update++)
                    play.StepInputs("right");
                Expect.True(play.Session.Mode is MessageBoxMode, $"{named}: the Morph Ball's message shows");

                for (int update = 0; update < 1000; update++)
                {
                    play.StepInputs();
                    Expect.True(play.Session.Mode is MessageBoxMode, $"{named}: the message is still up {update + 1} updates after it showed, with nothing pressed");
                }

                for (int update = 0; update < 100 && play.Session.Mode is MessageBoxMode; update++)
                    play.StepInputs("jump");
                Expect.True(play.Session.Mode is not MessageBoxMode, $"{named}: a press closes the message");
            }
        }
    }
}
