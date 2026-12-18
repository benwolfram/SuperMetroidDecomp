using Engine.Actors;
using Engine.Shared;
using Engine.Tests;

namespace Game.Tests.Glitches;

/// <summary>Checks of what the X-ray scope sees of a room's tiles (#4514).</summary>
public sealed class XraySightChecks
{
    /// <summary>
    /// An open tile the scope sees as nothing is seen as nothing where the room shows its picture on something solid, a
    /// false wall (the blocks of the X-ray scope's room that Samus rolls through), and keeps its picture where the room
    /// shows it only in the open, a picture of the room's background (the face of Spore Spawn's room, the owner's,
    /// 2026-12-01): the scope showed the X-ray room's passage as the blocks it is drawn as (#4514).
    /// </summary>
    [Check]
    public void AFalseWallIsSeenAsNothingAndTheBackgroundKeepsItsPicture()
    {
        const string Block = "tiles/red_brinstar_kraid/95.png", Background = "tiles/green_blue_brinstar/768.png";
        var room = new GlitchRoom("xray_sight", [.. Enumerable.Range(0, 16).Select(row => row switch
        {
            4 => "....rrfff....bbb" + new string('.', 16),
            < 12 => new string('.', 32),
            _ => new string('r', 32),
        })])
        {
            Tiles = new Dictionary<char, Dictionary<string, object>>
            {
                ['r'] = new() { ["kind"] = "solid", ["picture"] = Block },
                ['f'] = new() { ["kind"] = "empty", ["picture"] = Block, ["seen"] = "" },
                ['b'] = new() { ["kind"] = "empty", ["picture"] = Background, ["seen"] = "" },
            },
        };
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(400, 150), Facing.Right);
        play.Step();

        for (int column = 6; column <= 8; column++)
            Expect.Equal("", play.Room.Terrain.PictureSeenAt(4, column));
        for (int column = 13; column <= 15; column++)
            Expect.True(play.Room.Terrain.PictureSeenAt(4, column) is null, $"the background at column {column} is seen otherwise than it is shown");
    }
}
