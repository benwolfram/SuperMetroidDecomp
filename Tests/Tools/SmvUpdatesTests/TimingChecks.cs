using System.Globalization;
using System.Text.Json.Nodes;
using SmvUpdates;
using Xunit;

namespace SmvUpdatesTests;

/// <summary>That native APU waits are not mislabeled as authored gameplay waits, and the rest of the converter's rules.</summary>
public sealed class TimingChecks
{
    /// <summary>As the converter leaves them: one checkpoint per controller read, completed by the next.</summary>
    private static List<JsonObject> Numbered(List<JsonObject> updates)
    {
        for (int index = 0; index < updates.Count; index++)
        {
            updates[index]["update"] = index + 1;
            updates[index]["inputRecord"] = index;
            updates[index]["expectedRecord"] = index + 1;
        }
        return updates;
    }

    private static JsonObject Interval(int frame, bool upload = false, bool nextUpload = false) => new()
    {
        ["sourceFrame"] = frame,
        ["endSourceFrame"] = frame + 1,
        ["input"] = 0,
        ["pressed"] = 0,
        ["messageBoxStartFrame"] = null,
        ["messageBoxEndFrame"] = null,
        ["consoleReset"] = false,
        ["kind"] = upload ? "nmi-continuation" : "main-loop",
        ["timingClass"] = upload ? "apu-upload-continuation" : "main-loop",
        ["timingEvidence"] = new JsonObject
        {
            ["apuUploadActiveAtInput"] = upload,
            ["apuUploadActiveAtNextBoundary"] = nextUpload,
            ["nativeGameState"] = 11,
            ["nativeDoorFunction"] = 0xe664,
            ["doorScrollFinished"] = true,
            ["doorScrollCounterBefore"] = 64,
            ["doorScrollCounterAfter"] = 64,
        },
    };

    private static List<JsonObject> Source() => Numbered([Interval(1, nextUpload: true), Interval(2, true, true), Interval(3, true), Interval(4)]);

    private static List<JsonObject> Copy(List<JsonObject> updates) => [.. updates.Select(update => update.DeepClone().AsObject())];

    private static Dictionary<string, string> Event(int ordinal, int frame, int pc, int held, int pressed, int nmi = 0x40, int state = 8) => new()
    {
        ["event"] = ordinal.ToString(CultureInfo.InvariantCulture),
        ["source_frame"] = frame.ToString(CultureInfo.InvariantCulture),
        ["pc"] = pc.ToString("x", CultureInfo.InvariantCulture),
        ["held"] = held.ToString("x", CultureInfo.InvariantCulture),
        ["pressed"] = pressed.ToString("x", CultureInfo.InvariantCulture),
        ["nmi"] = nmi.ToString("x", CultureInfo.InvariantCulture),
        ["state"] = state.ToString("x", CultureInfo.InvariantCulture),
    };

    private static List<Dictionary<string, string>> BootEvents(int clearedHeld = 0, int clearedNmi = 0) =>
    [
        Event(0, 1, 0x809459, 0, 0), Event(1, 1, 0x809496, 0xc0, 0xc0),
        Event(2, 2, 0x828948, clearedHeld, 0, clearedNmi, 0), Event(3, 2, 0x82897a, 0, 0),
        Event(4, 3, 0x809459, 0, 0), Event(5, 3, 0x809496, 0x40, 0x40),
        Event(6, 3, 0x828948, 0x40, 0x40),
    ];

    private static readonly int[] BootInputs = [0, 0xc0, 0xc0, 0x40];

    [Theory]
    // Native Ridley source frames 294..334: completed scroll, CPU in APU upload.
    [InlineData("nmi-continuation", true, 64, 64, "apu-upload-continuation")]
    // Source frame 214: IRQ advances scrolling without another main dispatch.
    [InlineData("nmi-continuation", false, 2, 3, "door-scroll-continuation")]
    // Uploads must never hide simultaneously advancing IRQ gameplay.
    [InlineData("nmi-continuation", true, 2, 3, "door-scroll-continuation")]
    // Final scroll continuation has no counter change; retain it as unresolved.
    [InlineData("nmi-continuation", false, 64, 64, "other-continuation")]
    [InlineData("main-loop", true, 64, 64, "main-loop")]
    public void TimingIsClassifiedByWhatRan(string kind, bool upload, int before, int after, string expected) =>
        Assert.Equal(expected, Conversion.ClassifyTiming(kind, upload, before, after));

    [Fact]
    public void AnUnknownKindOfExecutionIsRefused() =>
        Assert.Throws<ConversionException>(() => Conversion.ClassifyTiming("unknown", false, 0, 0));

    [Fact]
    public void UploadWaitsAreCollapsedOntoTheirDispatch()
    {
        List<JsonObject> source = Source();
        (List<JsonObject> normalized, List<JsonObject> skipped) = Conversion.NormalizeUploadIntervals(source, 0);
        Assert.Equal(2, normalized.Count);
        Assert.Equal(2, skipped.Count);
        Assert.Equal(3, normalized[0]["expectedRecord"]!.GetValue<int>());
        Assert.Equal(4, normalized[0]["endSourceFrame"]!.GetValue<int>());
        Assert.Equal(2, normalized[0]["excludedNmiAfter"]!.GetValue<int>());
        Assert.Equal(2, normalized[1]["excludedNmiBefore"]!.GetValue<int>());
        Assert.Equal(4, normalized[1]["expectedRecord"]!.GetValue<int>());
        Assert.False(source[0].ContainsKey("excludedNmiBefore"), "normalization mutated input evidence");
    }

    [Fact]
    public void InputHeldThroughTheMusicWaitIsKept()
    {
        // A button held through the music wait is retained when no edge changes.
        List<JsonObject> held = Copy(Source());
        for (int index = 0; index < 4; index++)
            held[index]["input"] = 0x8000;
        held[0]["pressed"] = 0x8000;
        Assert.Equal(2, Conversion.NormalizeUploadIntervals(held, 0).Normalized.Count);
    }

    [Fact]
    public void APressFirstReadDuringTheWaitIsLatchedThere()
    {
        // A press first read during the wait is latched there, so the following update sees it as held rather than newly
        // pressed, exactly as native did.
        List<JsonObject> hidden = Copy(Source());
        hidden[1]["input"] = 0x8000;
        hidden[1]["pressed"] = 0x8000;
        hidden[2]["input"] = 0x8000;
        hidden[3]["input"] = 0x8000;
        (List<JsonObject> latched, _) = Conversion.NormalizeUploadIntervals(hidden, 0);
        Assert.Equal(0x8000, latched[1]["hardwareWaitLatch"]!.GetValue<int>());
        Assert.Null(latched[0]["hardwareWaitLatch"]);
    }

    [Fact]
    public void AnUploadTailAfterTheStoreIsTheSameStall()
    {
        // The upload's own dispatch runs $82:E664 after SendAPUData returns, storing $E6A2; a tail NMI landing after that
        // store is still the same dispatch's stall.
        List<JsonObject> tail = Copy(Source());
        tail[2]["timingClass"] = "apu-upload-tail-continuation";
        tail[2]["timingEvidence"]!["apuUploadActiveAtInput"] = false;
        tail[2]["timingEvidence"]!["nativeDoorFunction"] = 0xe6a2;
        Assert.Equal(2, Conversion.NormalizeUploadIntervals(tail, 0).Excluded.Count);
    }

    [Theory]
    [InlineData("lost-press")]
    [InlineData("scroll")]
    [InlineData("unfinished")]
    [InlineData("overlap")]
    [InlineData("advanced-mid-upload")]
    public void AnUnsafeCollapseIsRefused(string mutation)
    {
        List<JsonObject> altered = Copy(Source());
        switch (mutation)
        {
            case "lost-press":
                // A retained edge that native did not report cannot be reproduced.
                altered[3]["input"] = 0x8000;
                break;
            case "scroll":
                altered[1]["timingEvidence"]!["doorScrollCounterAfter"] = 65;
                break;
            case "unfinished":
                altered[1]["timingEvidence"]!["doorScrollFinished"] = false;
                break;
            case "overlap":
                altered[1]["timingClass"] = "door-scroll-continuation";
                break;
            case "advanced-mid-upload":
                // While the upload itself runs, $E664 has not executed, so $E6A2 is foreign.
                altered[1]["timingEvidence"]!["nativeDoorFunction"] = 0xe6a2;
                break;
        }
        Assert.Throws<ConversionException>(() => Conversion.NormalizeUploadIntervals(altered, 0));
    }

    [Fact]
    public void ThePowerOnPreludeIsNoUpdate()
    {
        // Power-on prelude: logo NMIs before the first main loop are not port updates.
        JsonObject Logo(int input)
        {
            JsonObject logo = Interval(0);
            logo["kind"] = "nmi-continuation";
            logo["timingClass"] = "other-continuation";
            logo["input"] = input;
            return logo;
        }
        List<JsonObject> boot = Numbered([Logo(0), Logo(0x10), .. Copy(Source())]);
        Assert.Equal(2, Conversion.BootPreludeLength(boot));
        (List<JsonObject> booted, _) = Conversion.NormalizeUploadIntervals(boot, 0, 2);
        Assert.Equal(2, booted.Count);
        Assert.Equal(2, booted[0]["inputRecord"]!.GetValue<int>());
        Assert.Equal(0, booted[0]["excludedNmiBefore"]!.GetValue<int>());
        // Prelude-held input that hides a first new press is refused.
        boot[2]["input"] = 0x10;
        Assert.Throws<ConversionException>(() => Conversion.NormalizeUploadIntervals(boot, 0, 2));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TheBootClearConsumesAnEmptyLatch(bool fromReset)
    {
        // Power-on boot clear (#1275, SMV frames 168-272): the last logo NMI reads A+X, CommonBootSection clears bank $7E,
        // the first dispatch runs on an empty latch, and the next read reports the still-held X as a new press. Quitting
        // from game over reruns the clear in the middle of any movie.
        (List<JsonObject> updates, int reads) = Conversion.CollectInputUpdates(BootEvents(), BootInputs, 3, fromReset);
        Assert.Equal(2, updates.Count);
        Assert.Equal(2, reads);
        Assert.Equal(0, updates[0]["inputRecord"]!.GetValue<int>());
        Assert.Equal(1, updates[1]["inputRecord"]!.GetValue<int>());
        Assert.Equal((0, 0), (updates[0]["input"]!.GetValue<int>(), updates[0]["pressed"]!.GetValue<int>()));
        Assert.Equal((0x40, 0x40), (updates[1]["input"]!.GetValue<int>(), updates[1]["pressed"]!.GetValue<int>()));
    }

    [Fact]
    public void QuittingFromGameOverStartsAnUpdateOfItsOwn()
    {
        // Quitting from game over (#1275, SMV frames 87442-87464): the menu's dispatch jumps into the boot without an NMI
        // wait, so the post-boot dispatch runs under the same read. It becomes its own update with no checkpoint of its own.
        List<Dictionary<string, string>> quitEvents =
        [
            Event(0, 1, 0x809459, 0, 0), Event(1, 1, 0x809496, 0x8280, 0x8280),
            Event(2, 1, 0x828948, 0x8280, 0x8280, 0x40d8, 0x1a),
            Event(3, 2, 0x828948, 0, 0, 0, 0), Event(4, 2, 0x82897a, 0, 0, 1, 1),
            Event(5, 2, 0x808338, 0, 0, 1, 1), Event(6, 3, 0x809459, 0, 0, 1, 1),
            Event(7, 3, 0x809496, 0x8200, 0x8200, 1, 1),
        ];
        (List<JsonObject> updates, int reads) = Conversion.CollectInputUpdates(quitEvents, [0, 0x8280, 0x8280, 0x8200], 3, false);
        Assert.Equal(3, updates.Count);
        (JsonObject menu, JsonObject boot, JsonObject after) = (updates[0], updates[1], updates[2]);
        Assert.Equal(2, reads);
        Assert.Equal(0x8280, menu["input"]!.GetValue<int>());
        Assert.Equal(1, menu["mainLoopDispatches"]!.GetValue<int>());
        Assert.True(boot["bootCleared"]!.GetValue<bool>());
        Assert.Null(boot["inputRecord"]);
        Assert.Equal(0, boot["input"]!.GetValue<int>());
        Assert.Equal(2, boot["sourceFrame"]!.GetValue<int>());
        Assert.Equal(1, boot["mainLoopDispatches"]!.GetValue<int>());
        Assert.Equal(1, after["inputRecord"]!.GetValue<int>());
    }

    [Fact]
    public void WithoutTheClearTheHeldButtonIsNoNewPress() =>
        // Without the clear the held X is not a new press, and a power-on movie cannot reach its first dispatch without one.
        Assert.Throws<ConversionException>(() => Conversion.CollectInputUpdates(BootEvents(clearedNmi: 0x40), BootInputs, 3, false));

    [Fact]
    public void ABootClearThatSeesALatchIsRefused() =>
        Assert.Throws<ConversionException>(() => Conversion.CollectInputUpdates(BootEvents(clearedHeld: 0xc0), BootInputs, 3, true));

    [Fact]
    public void APowerOnMovieFirstDispatchNeedsABootClear() =>
        Assert.Throws<ConversionException>(() => Conversion.CollectInputUpdates(BootEvents(clearedNmi: 0x40).GetRange(0, 3), [.. BootInputs[..2], 0], 2, true));

    [Fact]
    public void AConsoleResetRebootsBeforeTheBootClearedDispatch()
    {
        // A console reset the movie records (the lowc movie's SMV frame 99,920): the interrupted dispatch is followed by the
        // boot's NMI reads, then the boot-cleared first dispatch.
        List<JsonObject> reset = Numbered([Interval(1), Interval(2), Interval(5), Interval(6), Interval(7), Interval(8)]);
        foreach (int index in new[] { 2, 3 })
        {
            reset[index]["kind"] = "nmi-continuation";
            reset[index]["timingClass"] = "other-continuation";
        }
        foreach (JsonObject update in reset)
            update["bootDispatch"] = false;
        reset[4]["bootDispatch"] = true;
        reset[1]["input"] = 0x8000;
        reset[1]["pressed"] = 0x8000;
        reset[5]["input"] = 0x8000;
        reset[5]["pressed"] = 0x8000;
        (HashSet<int> prelude, List<JsonObject> resets) = Conversion.ConsoleResetPreludes(reset, [3]);
        Assert.Equal(new HashSet<int> { 2, 3 }, prelude);
        Assert.True(reset[4]["consoleReset"]!.GetValue<bool>());
        Assert.False(reset[5]["consoleReset"]!.GetValue<bool>());
        Assert.Equal(1, resets[0]["interruptedUpdate"]!.GetValue<int>());
        Assert.Equal(2, resets[0]["preludeInputs"]!.AsArray().Count);
        (List<JsonObject> rebooted, _) = Conversion.NormalizeUploadIntervals(reset, 0, resetPrelude: prelude);
        Assert.Equal(new[] { 1, 2, 7, 8 }, rebooted.Select(update => update["sourceFrame"]!.GetValue<int>()));
        // The interrupted dispatch is completed by the post-boot read.
        Assert.Equal(4, rebooted[1]["expectedRecord"]!.GetValue<int>());
        // The boot cleared the latch, so a press held across the reset is new again after it.
        Assert.Equal(0x8000, rebooted[3]["pressed"]!.GetValue<int>());
        reset[4]["bootDispatch"] = false;
        Assert.Throws<ConversionException>(() => Conversion.ConsoleResetPreludes(reset, [3]));
    }

    [Fact]
    public void AnIncompleteTerminalUploadIsRefused()
    {
        List<JsonObject> source = Source();
        Assert.Throws<ConversionException>(() => Conversion.NormalizeUploadIntervals(source.GetRange(0, source.Count - 1), 0));
    }
}
