using System.Runtime.CompilerServices;

namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>
/// The SPC700's 64 KiB audio RAM, which the managed driver and the S-DSP share (#1503). Every read the driver or the
/// DSP makes goes through the indexer, so a render can record exactly which bytes its output depended on
/// (<see cref="RenderFootprint"/>).
/// </summary>
internal sealed partial class SpcRam
{
    /// <summary>The bytes of audio RAM.</summary>
    private readonly byte[] bytes = new byte[SpcDriverDefinitions.ApuRamSize];

    /// <summary>What a render keeping its footprint has read and written of this RAM; null for one that keeps none.</summary>
    internal RenderFootprint? Footprint { get; set; }

    /// <summary>The byte at <paramref name="address"/>.</summary>
    internal byte this[int address]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            byte value = bytes[address];
            Footprint?.Read(address, value);
            return value;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set
        {
            bytes[address] = value;
            Footprint?.Wrote(address);
        }
    }

    /// <summary>Zeroes <paramref name="length"/> bytes from <paramref name="start"/>.</summary>
    internal void Clear(int start, int length)
    {
        Array.Clear(bytes, start, length);
        if (Footprint is { } footprint)
        {
            for (int address = start; address < start + length; address++)
                footprint.Wrote(address);
        }
    }
}
