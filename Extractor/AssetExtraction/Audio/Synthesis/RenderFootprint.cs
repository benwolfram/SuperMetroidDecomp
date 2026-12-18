namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>
/// What a render read of the state the loads before it left (#4080): every byte of audio RAM it read before it wrote it,
/// the driver's whole state, and every sample source the S-DSP looked up. The driver and the S-DSP are deterministic, the
/// loads write the S-DSP only the same constants whatever they load, and every read of audio RAM passes through
/// <see cref="SpcRam"/>: so a render begun from any loaded state that <see cref="Holds"/> the same is the same render,
/// sample for sample, and need not be rendered again.
/// </summary>
internal sealed partial class RenderFootprint
{
    /// <summary>The addresses read or written since the render began: a later read sees what the render itself left.</summary>
    private readonly bool[] touched = new bool[SpcDriverDefinitions.ApuRamSize];

    /// <summary>Each address read before the render wrote it, with what the loads had left there.</summary>
    private readonly List<(int Address, byte Value)> reads = [];

    /// <summary>The source numbers the S-DSP looked up.</summary>
    private readonly HashSet<int> sources = [];

    /// <summary>The driver's whole state as the loads left it; null until the render begins.</summary>
    private byte[]? driver;

    /// <summary>The samples the loads extracted.</summary>
    private ManagedPcmSampleBank? samples;

    /// <summary>Whether the render has begun: the loads are done and the reads are being kept.</summary>
    internal bool Begun => driver is not null;

    /// <summary>Takes the state <paramref name="player"/>'s loads left, and keeps what its render reads from here on.</summary>
    /// <exception cref="InvalidOperationException">The render has already begun.</exception>
    internal void Begin(ManagedSpcPlayer player)
    {
        if (Begun)
            throw new InvalidOperationException("The render this footprint keeps has already begun.");
        driver = DriverState(player);
        samples = player.dsp.SampleBank;
        player.ram.Footprint = this;
        player.dsp.Footprint = this;
    }

    /// <summary>Notes a read of <paramref name="address"/>, which held <paramref name="value"/>.</summary>
    internal void Read(int address, byte value)
    {
        if (touched[address])
            return;
        touched[address] = true;
        reads.Add((address, value));
    }

    /// <summary>Notes a write of <paramref name="address"/>: what is read there after is the render's own.</summary>
    internal void Wrote(int address) => touched[address] = true;

    /// <summary>Notes a look-up of sample source <paramref name="source"/>.</summary>
    internal void LookedUp(int source) => sources.Add(source);

    /// <summary>
    /// Whether <paramref name="loaded"/>, a driver its loads have just left, holds everything the render read: the same
    /// driver state, the same bytes at every address read, and every source looked up playing the same samples.
    /// </summary>
    /// <exception cref="InvalidOperationException">The render has not begun.</exception>
    internal bool Holds(ManagedSpcPlayer loaded)
    {
        if (driver is null || samples is null)
            throw new InvalidOperationException("The render this footprint keeps has not begun.");
        if (!DriverState(loaded).AsSpan().SequenceEqual(driver))
            return false;
        foreach ((int address, byte value) in reads)
        {
            if (loaded.ram[address] != value)
                return false;
        }

        ManagedPcmSampleBank theirs = loaded.dsp.SampleBank;
        foreach (int source in sources)
        {
            bool has = samples.Samples.ContainsKey(source);
            if (has != theirs.Samples.ContainsKey(source))
                return false;
            if (!has)
                continue;
            PcmLoopEntry loop = samples.ResolveLoopEntry(source), theirLoop = theirs.ResolveLoopEntry(source);
            if (!samples.Resolve(source).PlaysAs(theirs.Resolve(source))
                || loop.Cursor != theirLoop.Cursor || !loop.Sample.PlaysAs(theirLoop.Sample))
                return false;
        }
        return true;
    }

    /// <summary>The whole state of <paramref name="player"/>'s driver, its tempo phase included.</summary>
    private static byte[] DriverState(ManagedSpcPlayer player)
    {
        var state = new List<byte>();
        player.WriteSequencerState(state, includeTempoPhase: true);
        return [.. state];
    }
}
