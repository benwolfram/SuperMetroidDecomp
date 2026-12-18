using System.Collections.Concurrent;

namespace SuperMetroid.AssetExtraction.Cartridge;

/// <summary>
/// Process-wide immutable cartridge images keyed by SHA-256. Every import address space with the
/// same ROM content shares one image, and a restored debugger graph re-attaches its image by digest
/// instead of carrying a private multi-megabyte copy. Images no address space references are collected.
/// </summary>
internal static partial class CartridgeImageCache
{
    /// <summary>Weakly holds shared ROM images by uppercase SHA-256 digest without extending their lifetime.</summary>
    private static readonly ConcurrentDictionary<string, WeakReference<byte[]>> images = new(StringComparer.Ordinal);

    /// <summary>The shared image equal to <paramref name="content"/>, creating it on first use.</summary>
    internal static byte[] Share(ReadOnlySpan<byte> content, out byte[] sha256)
    {
        sha256 = Sha256Hash.HashData(content);
        string key = Convert.ToHexString(sha256);
        while (true)
        {
            if (images.TryGetValue(key, out WeakReference<byte[]>? entry))
            {
                if (entry.TryGetTarget(out byte[]? live))
                    return live;
                // A collected image is replaced; a concurrent replacement is retried, never duplicated.
                byte[] replacement = content.ToArray();
                if (images.TryUpdate(key, new WeakReference<byte[]>(replacement), entry))
                    return replacement;
                continue;
            }
            byte[] image = content.ToArray();
            if (images.TryAdd(key, new WeakReference<byte[]>(image)))
                return image;
        }
    }
}
