using System.Globalization;
using System.Text.Json.Nodes;

namespace SmvUpdates;

/// <summary>A movie the converter cannot turn into updates faithfully: its message says why.</summary>
internal sealed class ConversionException(string message) : Exception(message);

/// <summary>
/// The steps that turn an unchanged SMV or lsnes movie plus an instrumented native trace into port input updates.
/// </summary>
/// <remarks>
/// This is deliberately not a duplicate-frame remover. The capture must observe the pinned J/U main-loop and accepted-NMI
/// controller-read boundaries. WRAM stays private. An update is a JSON object, as the updates file holds it.
/// </remarks>
internal static class Conversion
{
    public const int DoorLoaderFunction = 0xE4A9;  // DoorTransitionFunction_LoadSpritesBGPLMsAudio_RunDoorRoomASM

    // Native addresses are capture-format identities, not guessed timing rules.
    public const int ReadEnter = 0x809459, ReadComplete = 0x809496;
    public const int MainBegin = 0x828948, MainEnd = 0x82897A, NmiWait = 0x808338;

    /// <summary>
    /// MessageBox_Routine entry. Its frame, relative to the dispatch's input read, is how many lag frames the dispatch spent
    /// before the box's own controller polling began.
    /// </summary>
    public const int MessageBox = 0x858080;

    /// <summary>
    /// MessageBox_Routine's common return. The box's own controller reads start new updates, so it can close in a later
    /// update than it opened; the dispatch may then run on (a save writes SRAM), and those frames are the dispatch's, not
    /// the box's.
    /// </summary>
    public const int MessageBoxReturn = 0x8580BA;

    public static int Int(JsonNode? node) => node!.GetValue<int>();

    public static bool Flag(JsonNode? node) => node!.GetValue<bool>();

    public static string Text(JsonNode? node) => node!.GetValue<string>();

    /// <summary>Describes observed execution; this classification never drops an input.</summary>
    public static string ClassifyTiming(string kind, bool uploadActive, int scrollBefore, int scrollAfter, string? previousClass = null)
    {
        if (kind == "main-loop")
            return "main-loop";
        if (kind != "nmi-continuation")
            throw new ConversionException($"Unknown input interval kind: {kind}");
        if (scrollBefore != scrollAfter)
            return "door-scroll-continuation";
        if (uploadActive)
            return "apu-upload-continuation";
        if (previousClass is "apu-upload-continuation" or "apu-upload-tail-continuation")
        {
            // SendAPUData returned, but the rest of the same outer dispatch's prologue (HDMA objects, layer blending, RNG)
            // overran into one more accepted NMI. No main-loop dispatch began in between, so this is still that upload's
            // stall.
            return "apu-upload-tail-continuation";
        }
        return "other-continuation";
    }

    /// <summary>
    /// Per boundary: enemy slots whose Initialise_Enemies init AI has completed in $82:E4A9.
    /// </summary>
    /// <remarks>
    /// The loader's CPU work spans several NMIs. Load_Enemies clears every slot before Initialise_Enemies writes each slot's
    /// ID ahead of its init AI, so slot k is known complete once slot k+1 has an ID, and every slot once $0E4E holds the
    /// count the routine stores on exit (it zeroes $0E4E on entry). None outside the loader or before the clear.
    /// </remarks>
    public static List<int?> DoorLoaderEnemyProgress(IReadOnlyList<(int State, int Function, bool Finished)> boundaryLoading,
        IReadOnlyList<(int[] Ids, int Initialised)> boundaryEnemyIds)
    {
        var progress = new List<int?>();
        bool cleared = false;
        for (int at = 0; at < Math.Min(boundaryLoading.Count, boundaryEnemyIds.Count); at++)
        {
            (int state, int function, _) = boundaryLoading[at];
            (int[] ids, int initialised) = boundaryEnemyIds[at];
            if (state != 0x0B || function != DoorLoaderFunction)
            {
                cleared = false;
                progress.Add(null);
                continue;
            }
            if (!ids.Any(id => id != 0))
                cleared = true;
            if (!cleared)
            {
                progress.Add(null);
                continue;
            }
            int written = Array.IndexOf(ids, 0);
            if (written < 0)
                written = ids.Length;
            if (ids.Skip(written).Any(id => id != 0))
                throw new ConversionException("Initialise_Enemies left a gap in the enemy slots");
            progress.Add(written != 0 && initialised == written ? written : Math.Max(written - 1, 0));
        }
        return progress;
    }

    /// <summary>Counts accepted NMIs before the first main-loop dispatch of a power-on movie.</summary>
    /// <remarks>
    /// Native <c>Boot</c> displays the logo with NMI enabled, then <c>CommonBootSection</c> ($80:8482) clears all of bank
    /// $7E, including the NMI counter and held-input history, before seeding RNG and entering <c>MainGameLoop</c>. Nothing
    /// read by those prelude NMIs survives into gameplay, so they are not port updates.
    /// </remarks>
    public static int BootPreludeLength(IReadOnlyList<JsonObject> updates)
    {
        for (int index = 0; index < updates.Count; index++)
        {
            if (Text(updates[index]["kind"]) == "main-loop")
                return index;
        }
        throw new ConversionException("Movie never reaches the native main game loop");
    }

    /// <summary>Locates each recorded console reset's boot prelude and marks the dispatch that follows it.</summary>
    /// <remarks>
    /// A Snes9x SMV records a press of the console's reset button as the controller word $FFFF. The reset vector reboots
    /// the cartridge: like power-on, its boot accepts NMIs that read the controller before <c>CommonBootSection</c> clears
    /// bank $7E, and nothing those reads latch survives. The prelude NMIs are therefore not port updates. The first
    /// main-loop dispatch after the clear is marked <c>consoleReset</c>: the port reboots before it, and the update the reset
    /// interrupted is completed by the post-boot checkpoint read at that dispatch.
    /// </remarks>
    public static (HashSet<int> Prelude, List<JsonObject> Resets) ConsoleResetPreludes(IReadOnlyList<JsonObject> updates, IEnumerable<int> resetFrames)
    {
        var prelude = new HashSet<int>();
        var resets = new List<JsonObject>();
        foreach (int frame in resetFrames)
        {
            int interrupted = -1;
            for (int index = 0; index < updates.Count; index++)
            {
                if (Int(updates[index]["sourceFrame"]) < frame)
                    interrupted = index;
            }
            if (interrupted < 0)
                throw new ConversionException($"Console reset at SMV frame {frame} precedes the first native update");
            int first = -1;
            for (int index = interrupted + 1; index < updates.Count; index++)
            {
                if (Text(updates[index]["kind"]) == "main-loop")
                {
                    first = index;
                    break;
                }
            }
            if (first < 0 || !Flag(updates[first]["bootDispatch"]) || updates[first]["inputRecord"] is null)
                throw new ConversionException($"Console reset at SMV frame {frame} reaches no boot-cleared dispatch with its own read");
            for (int index = interrupted + 1; index < first; index++)
            {
                if (Text(updates[index]["kind"]) != "nmi-continuation" || Int(updates[index]["sourceFrame"]) <= frame)
                    throw new ConversionException($"Console reset at SMV frame {frame} has a non-prelude update before its boot");
                prelude.Add(index);
            }
            updates[first]["consoleReset"] = true;
            var inputs = new JsonArray();
            for (int index = interrupted + 1; index < first; index++)
            {
                inputs.Add(new JsonObject
                {
                    ["sourceFrame"] = updates[index]["sourceFrame"]?.DeepClone(),
                    ["input"] = updates[index]["input"]?.DeepClone(),
                    ["record"] = updates[index]["inputRecord"]?.DeepClone(),
                });
            }
            resets.Add(new JsonObject { ["resetFrame"] = frame, ["interruptedUpdate"] = interrupted, ["preludeInputs"] = inputs });
        }
        return (prelude, resets);
    }

    /// <summary>Collapses the boot preludes and proven post-scroll upload waits, keeping their input's trail.</summary>
    public static (List<JsonObject> Normalized, List<JsonObject> Excluded) NormalizeUploadIntervals(
        IReadOnlyList<JsonObject> updates, int initialInput, int prelude = 0, IReadOnlySet<int>? resetPrelude = null)
    {
        resetPrelude ??= new HashSet<int>();
        var normalized = new List<JsonObject>();
        var excluded = new List<JsonObject>();
        for (int index = 0; index < updates.Count; index++)
        {
            JsonObject update = updates[index].DeepClone().AsObject();
            JsonNode evidence = update["timingEvidence"]!;
            if (index < prelude || resetPrelude.Contains(index))
                continue;
            string timingClass = Text(update["timingClass"]);
            if (timingClass is "apu-upload-continuation" or "apu-upload-tail-continuation")
            {
                if (update["messageBoxStartFrame"] is not null || update["messageBoxEndFrame"] is not null)
                    throw new ConversionException("A message box cannot open or close inside an excluded upload wait");
                // This contract is deliberately limited to the native door music wait. No new CPU gameplay dispatch or
                // moving door IRQ runs in this interval; an upload tail only finishes the dispatch its main-loop update
                // already owns. $82:E664 runs after the upload in the same dispatch and, once the music queue is clear,
                // stores $E6A2 as its only write; a tail NMI may land after that store.
                int[] doorFunctions = timingClass == "apu-upload-tail-continuation" ? [0xe664, 0xe6a2] : [0xe664];
                if (normalized.Count == 0 || Text(normalized[^1]["kind"]) != "main-loop"
                    || !Flag(normalized[^1]["timingEvidence"]!["apuUploadActiveAtNextBoundary"])
                    || Int(evidence["nativeGameState"]) != 11 || !doorFunctions.Contains(Int(evidence["nativeDoorFunction"]))
                    || !Flag(evidence["doorScrollFinished"])
                    || Int(evidence["doorScrollCounterBefore"]) != Int(evidence["doorScrollCounterAfter"]))
                    throw new ConversionException("Unsupported APU continuation; cannot prove a pure post-scroll hardware wait");
                // The music wait runs no gameplay, but each of its NMIs still reads the controller and replaces the
                // held/new latch. The replay therefore keeps the last such read (`hardwareWaitLatch`) without dispatching
                // an update.
                excluded.Add(new JsonObject
                {
                    ["sourceFrame"] = update["sourceFrame"]?.DeepClone(),
                    ["input"] = update["input"]?.DeepClone(),
                    ["pressed"] = update["pressed"]?.DeepClone(),
                    ["record"] = update["inputRecord"]?.DeepClone(),
                    ["update"] = index,
                });
                continue;
            }
            if (Flag(evidence["apuUploadActiveAtInput"]))
                throw new ConversionException("APU upload overlaps another owner; automatic normalization is unsupported");
            update["excludedNmiBefore"] = excluded.Count;
            bool waited = excluded.Count > 0 && Int(excluded[^1]["update"]) == index - 1;
            update["hardwareWaitLatch"] = waited ? excluded[^1]["input"]?.DeepClone() : null;
            normalized.Add(update);
        }
        if (normalized.Count == 0 || Int(normalized[^1]["update"]) != updates.Count)
            throw new ConversionException("Movie ends during hardware upload; completed gameplay boundary is unavailable");
        JsonNode? terminalRecord = updates[^1]["expectedRecord"];
        // A power-on port starts with an empty controller latch, as the cleared native bank $7E did; any held prelude input
        // must therefore not hide a new press.
        int previous = prelude != 0 ? 0 : initialInput;
        for (int index = 0; index < normalized.Count; index++)
        {
            JsonObject update = normalized[index];
            if (Flag(update["consoleReset"]))
            {
                // CommonBootSection cleared the native latch, as power-on does.
                previous = 0;
            }
            if (update["hardwareWaitLatch"] is not null)
                previous = Int(update["hardwareWaitLatch"]);
            if (Int(update["pressed"]) != (Int(update["input"]) & ~previous))
                throw new ConversionException($"Removing hardware waits would change a consumed input edge at SMV frame {update["sourceFrame"]}");
            previous = Int(update["input"]);
            JsonObject? following = index + 1 < normalized.Count ? normalized[index + 1] : null;
            update["update"] = index + 1;
            update["expectedRecord"] = following is not null ? following["inputRecord"]?.DeepClone() : terminalRecord?.DeepClone();
            update["endSourceFrame"] = following is not null ? following["sourceFrame"]?.DeepClone() : update["endSourceFrame"]?.DeepClone();
            update["excludedNmiAfter"] = following is not null ? following["excludedNmiBefore"]?.DeepClone() : excluded.Count;
        }
        return (normalized, excluded);
    }

    private static int Hex(string text) => int.Parse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture);

    private static JsonObject NewUpdate(int frame, JsonNode? inputRecord, bool bootCleared) => new()
    {
        ["sourceFrame"] = frame,
        ["mainLoopDispatches"] = 0,
        ["inputRecord"] = inputRecord,
        ["bootCleared"] = bootCleared,
        ["bootDispatch"] = false,
        ["messageBoxStartFrame"] = null,
        ["messageBoxEndFrame"] = null,
    };

    /// <summary>Groups the native event stream into port updates, checking every input edge.</summary>
    /// <remarks>
    /// An update normally begins at an accepted NMI's controller read and owns the checkpoint record captured there
    /// (<c>inputRecord</c>). A main-loop dispatch entered straight out of CommonBootSection, without an intervening read,
    /// starts its own update (<c>bootCleared</c>) with the cleared latch and no checkpoint of its own.
    /// </remarks>
    public static (List<JsonObject> Updates, int Reads) CollectInputUpdates(IEnumerable<IReadOnlyDictionary<string, string>> events, IReadOnlyList<int> inputs, int frames, bool fromReset)
    {
        HashSet<int> known = [ReadEnter, ReadComplete, MainBegin, MainEnd, NmiWait, MessageBox, MessageBoxReturn];
        var updates = new List<JsonObject>();
        JsonObject? current = null;
        bool boxOpen = false;
        int previousInput = inputs[0];
        int previousFrame = 0;
        bool booted = false;
        int reads = 0;
        int ordinal = 0;
        foreach (IReadOnlyDictionary<string, string> @event in events)
        {
            int frame = int.Parse(@event["source_frame"], CultureInfo.InvariantCulture);
            int pc = Hex(@event["pc"]);
            if (int.Parse(@event["event"], CultureInfo.InvariantCulture) != ordinal || !(previousFrame <= frame && frame <= frames) || !known.Contains(pc))
                throw new ConversionException($"Invalid native event {ordinal}");
            previousFrame = frame;
            if (pc == ReadEnter)
            {
                if (current is not null)
                {
                    if (!current.ContainsKey("input"))
                        throw new ConversionException("Controller read did not complete");
                    updates.Add(current);
                }
                current = NewUpdate(frame, reads, bootCleared: false);
                reads++;
            }
            else if (pc == ReadComplete)
            {
                if (current is null || current.ContainsKey("input") || Int(current["sourceFrame"]) != frame)
                    throw new ConversionException("Ambiguous native controller-read boundary");
                int held = Hex(@event["held"]), pressed = Hex(@event["pressed"]);
                if (held != inputs[frame] || pressed != (held & ~previousInput))
                    throw new ConversionException($"Input/edge mismatch at SMV frame {frame}; cannot collapse this trace to controller masks");
                current["input"] = held;
                current["pressed"] = pressed;
                previousInput = held;
            }
            else if (pc == MainBegin)
            {
                if (current is null || !current.ContainsKey("input"))
                    throw new ConversionException("Main dispatch precedes its input event");
                // CommonBootSection ($80:8482) clears all of bank $7E, including the NMI counter, game state and
                // held/new/previous controller words, before entering MainGameLoop. Power-on runs it after the logo;
                // quitting from game over and the soft reset run it again mid-movie. Such a dispatch, recognizable by its
                // zero state and NMI counter, consumes an empty latch, whatever the last NMI read, and the next read's edge
                // starts from zero.
                bool bootCleared = Hex(@event["state"]) == 0 && Hex(@event["nmi"]) == 0;
                if (fromReset && !booted && !bootCleared)
                    throw new ConversionException($"First main-loop dispatch at SMV frame {frame} follows no CommonBootSection clear");
                if (bootCleared)
                {
                    if (Hex(@event["held"]) != 0 || Hex(@event["pressed"]) != 0)
                        throw new ConversionException($"Main-loop dispatch at SMV frame {frame} did not see the boot-cleared controller latch");
                    if (Int(current["mainLoopDispatches"]) != 0)
                    {
                        // The previous dispatch (quitting game over, a soft reset) jumped into the boot without waiting for
                        // NMI: a second dispatch under one read.
                        if (boxOpen)
                            throw new ConversionException($"Boot clear at SMV frame {frame} interrupts a message box");
                        updates.Add(current);
                        current = NewUpdate(frame, null, bootCleared: true);
                    }
                    current["input"] = 0;
                    current["pressed"] = 0;
                    current["bootDispatch"] = true;
                    previousInput = 0;
                }
                booted = true;
                current["mainLoopDispatches"] = Int(current["mainLoopDispatches"]) + 1;
            }
            else if (pc == MessageBox)
            {
                if (current is null || !current.ContainsKey("input") || Int(current["mainLoopDispatches"]) == 0)
                    throw new ConversionException($"Message box at SMV frame {frame} precedes its dispatch");
                if (current["messageBoxStartFrame"] is not null || boxOpen)
                    throw new ConversionException($"Two message boxes in the dispatch at SMV frame {current["sourceFrame"]}");
                current["messageBoxStartFrame"] = frame;
                boxOpen = true;
            }
            else if (pc == MessageBoxReturn)
            {
                if (current is null || !boxOpen)
                    throw new ConversionException($"Message box return at SMV frame {frame} has no open box");
                if (current["messageBoxEndFrame"] is not null)
                    throw new ConversionException($"Two message box returns in the update at SMV frame {current["sourceFrame"]}");
                current["messageBoxEndFrame"] = frame;
                boxOpen = false;
            }
            ordinal++;
        }
        if (current is null || !current.ContainsKey("input"))
            throw new ConversionException("No completed terminal input step");
        if (boxOpen)
            throw new ConversionException("The movie ends inside a message box");
        updates.Add(current);
        if (Int(updates[^1]["sourceFrame"]) != frames)
            throw new ConversionException("Native trace does not cover the original movie's final input");
        return (updates, reads);
    }
}
