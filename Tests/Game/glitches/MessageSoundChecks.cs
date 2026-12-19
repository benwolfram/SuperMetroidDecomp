using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Settings;

namespace Game.Tests.Glitches;

/// <summary>Checks of what Samus asks to be heard again once a message that cut off every sound hands play back.</summary>
public sealed class MessageSoundChecks
{
    /// <summary>
    /// With her energy low, the warning a message cut off is not asked for while the message shows, and is asked for
    /// again on the update the message hands play back, as the cartridge's does after every message box (#4768).
    /// </summary>
    [Check]
    public void TheLowEnergyWarningIsAskedForAgainAsAMessageThatCutItOffHandsBack()
    {
        string[] rows = new string[32];
        for (int row = 0; row < 32; row++)
        {
            rows[row] = string.Concat(Enumerable.Range(0, 16).Select(column =>
                row is 0 or 16 || (row < 16 && column is 0 or 15) ? '#' : '.'));
        }

        using var play = new GlitchPlay(new GlitchRoom("message_sounds", rows), PixelPosition.FromWhole(64, 235), Facing.Right);
        GameSession session = play.Session;
        session.Configuration.Update<PlaySettings>(group => group with { NoItemFanfare = false });
        Expect.True(session.Definition.MessagesCutSoundsOff(session), "a message box cuts the sounds off");
        play.Samus.Inventory.Lose(Amounts.Energy, play.Samus.Inventory.Amount(Amounts.Energy) - 20);
        play.Steps(2);
        session.Sounds.TakeAccepted();

        session.RequestMessage("missile_tank");
        play.Step();
        Expect.True(session.Mode is MessageBoxMode, "the message is shown");
        var heardUnder = new List<string>();
        for (int update = 0; update < 1000 && session.Mode is MessageBoxMode; update++)
        {
            heardUnder.AddRange(session.Sounds.TakeAccepted().Select(sound => sound.Sound));
            play.Step(update % 2 == 0 ? [GameAction.Jump] : []);
        }

        Expect.True(session.Mode is PlayingMode, "the message hands play back");
        Expect.False(heardUnder.Contains(Sounds.LowEnergy), "the warning is not asked for while the message shows");
        Expect.True(session.Sounds.TakeAccepted().Any(sound => sound.Sound == Sounds.LowEnergy),
            "the warning is asked for again on the update the message hands play back");
    }
}
