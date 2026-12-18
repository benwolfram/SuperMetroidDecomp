using Engine.Input;
using Godot;

namespace Engine.Tests.Input;

/// <summary>Checks that a stick is read as one push, a diagonal only near the middle way between two directions (#4747).</summary>
public sealed class StickReadingChecks
{
    private static string[] Read(StickReading reading, float across, float down) =>
        [.. reading.Ways(JoyAxis.LeftX, JoyAxis.LeftY, across, down).Order(StringComparer.Ordinal)];

    [Check]
    public void FullDownWithALittleAcrossIsDownAlone()
    {
        // The owner's report: full Y with only a tiny bit of X went diagonal.
        Expect.True(Read(StickReading.Standard, 0.25f, 1).SequenceEqual(["axis:1+"]), "full down and a little right is down");
        Expect.True(Read(StickReading.Standard, -1, -0.3f).SequenceEqual(["axis:0-"]), "full left and a little up is left");
    }

    [Check]
    public void APushNearTheMiddleWayIsADiagonal()
    {
        Expect.True(Read(StickReading.Standard, 0.7f, -0.7f).SequenceEqual(["axis:0+", "axis:1-"]), "right and up alike is the diagonal");

        // 30 degrees from across: within the standard diagonal's 22.5 to 67.5, outside a diagonal 20 wide (35 to 55).
        float across = MathF.Cos(MathF.PI / 6), down = MathF.Sin(MathF.PI / 6);
        Expect.Equal(2, Read(StickReading.Standard, across, down).Length, "30 degrees is a diagonal by the standard");
        Expect.True(Read(StickReading.Standard with { Diagonal = 20 }, across, down).SequenceEqual(["axis:0+"]), "and across where the diagonal is 20 wide");
        Expect.Equal(1, Read(StickReading.Standard with { Diagonal = 0 }, 0.7f, 0.69f).Length, "a diagonal of none is never two ways");
    }

    [Check]
    public void APushShortOfTheDeadzoneIsNothing()
    {
        Expect.Equal(0, Read(StickReading.Standard, 0.1f, 0.1f).Length, "a push of 0.14 is short of 0.2");
        Expect.Equal(0, Read(StickReading.Standard with { Deadzone = 0 }, 0, 0).Length, "a stick at rest is nothing");
        Expect.True(Read(StickReading.Standard with { Deadzone = 0.5f }, 0.4f, 0).Length == 0, "nor a push short of a deadzone set higher");
    }
}
