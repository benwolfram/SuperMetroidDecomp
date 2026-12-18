using Engine.Tests;
using Engine.Ui;
using Game.Assists;

namespace Game.Tests;

/// <summary>Checks of the tester's settings as their file keeps them.</summary>
public sealed class AssistSettingsChecks
{
    [Check]
    public void TheSettingsATesterHoldsAreReadAsTheyWereWritten()
    {
        // As v1.1.0 wrote them, with the assists it had then that the game no longer has.
        var read = new AssistSettings();
        read.Deserialize("""
            {
              "SkipOpening": true, "Invincible": true, "AmmoNeverRunsOut": false, "GrantsAllEquipment": false, "TourianOpen": true,
              "ResetsBossesOnLoad": false, "CountdownHolds": false, "EndingMinutes": 0, "MapReveal": "Charted", "LooksOff": false
            }
            """);
        Expect.True(read.Invincible);
        Expect.True(read.TourianOpen);
        Expect.Equal(MapReveal.Charted, read.MapReveal);
        Expect.True(read.Serialize().Contains("\"MapReveal\": \"Charted\"", StringComparison.Ordinal), "the map's reveal is written by its name as before");
    }
}
