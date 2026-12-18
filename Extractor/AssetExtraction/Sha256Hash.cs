using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;
using ArmSha256 = System.Runtime.Intrinsics.Arm.Sha256;

namespace SuperMetroid.AssetExtraction;

/// <summary>
/// SHA-256 (FIPS 180-4), computed in this library. The extractor names and checks what it makes by SHA-256 digests;
/// it runs inside the Android game, which is compiled ahead of time for linux-bionic, where .NET's own SHA-256 goes
/// to an OpenSSL that Android does not give an app (#4778). The digests are SHA-256's, the same on every platform.
/// On a processor with the ARMv8 SHA-256 instructions the blocks are compressed with them.
/// </summary>
public sealed class Sha256Hash
{
    /// <summary>The length of a digest, in bytes.</summary>
    public const int DigestLength = 32;

    private const int BlockLength = 64;

    private static readonly uint[] RoundConstants =
    [
        0x428a2f98, 0x71374491, 0xb5c0fbcf, 0xe9b5dba5, 0x3956c25b, 0x59f111f1, 0x923f82a4, 0xab1c5ed5,
        0xd807aa98, 0x12835b01, 0x243185be, 0x550c7dc3, 0x72be5d74, 0x80deb1fe, 0x9bdc06a7, 0xc19bf174,
        0xe49b69c1, 0xefbe4786, 0x0fc19dc6, 0x240ca1cc, 0x2de92c6f, 0x4a7484aa, 0x5cb0a9dc, 0x76f988da,
        0x983e5152, 0xa831c66d, 0xb00327c8, 0xbf597fc7, 0xc6e00bf3, 0xd5a79147, 0x06ca6351, 0x14292967,
        0x27b70a85, 0x2e1b2138, 0x4d2c6dfc, 0x53380d13, 0x650a7354, 0x766a0abb, 0x81c2c92e, 0x92722c85,
        0xa2bfe8a1, 0xa81a664b, 0xc24b8b70, 0xc76c51a3, 0xd192e819, 0xd6990624, 0xf40e3585, 0x106aa070,
        0x19a4c116, 0x1e376c08, 0x2748774c, 0x34b0bcb5, 0x391c0cb3, 0x4ed8aa4a, 0x5b9cca4f, 0x682e6ff3,
        0x748f82ee, 0x78a5636f, 0x84c87814, 0x8cc70208, 0x90befffa, 0xa4506ceb, 0xbef9a3f7, 0xc67178f2,
    ];

    private readonly uint[] _state = [0x6a09e667, 0xbb67ae85, 0x3c6ef372, 0xa54ff53a, 0x510e527f, 0x9b05688c, 0x1f83d9ab, 0x5be0cd19];
    private readonly byte[] _pending = new byte[BlockLength];
    private int _pendingLength;
    private ulong _length;
    private bool _finished;

    /// <summary>The SHA-256 digest of <paramref name="data"/>.</summary>
    public static byte[] HashData(ReadOnlySpan<byte> data)
    {
        var hash = new Sha256Hash();
        hash.Append(data);
        return hash.Finish();
    }

    /// <summary>Adds <paramref name="data"/> to what is hashed.</summary>
    public void Append(ReadOnlySpan<byte> data)
    {
        if (_finished)
            throw new InvalidOperationException("The SHA-256 digest has been taken; nothing more can be added to it.");
        _length += (ulong)data.Length;
        if (_pendingLength > 0)
        {
            int taken = Math.Min(BlockLength - _pendingLength, data.Length);
            data[..taken].CopyTo(_pending.AsSpan(_pendingLength));
            _pendingLength += taken;
            data = data[taken..];
            if (_pendingLength < BlockLength)
                return;
            Compress(_state, _pending);
            _pendingLength = 0;
        }

        int whole = data.Length - (data.Length % BlockLength);
        if (whole > 0)
            Compress(_state, data[..whole]);
        data[whole..].CopyTo(_pending);
        _pendingLength = data.Length - whole;
    }

    /// <summary>The digest of everything added. Nothing can be added after it.</summary>
    public byte[] Finish()
    {
        if (_finished)
            throw new InvalidOperationException("The SHA-256 digest has already been taken.");
        _finished = true;
        Span<byte> tail = stackalloc byte[BlockLength * 2];
        _pending.AsSpan(0, _pendingLength).CopyTo(tail);
        tail[_pendingLength] = 0x80;
        int tailLength = _pendingLength + 1 + 8 <= BlockLength ? BlockLength : BlockLength * 2;
        BinaryPrimitives.WriteUInt64BigEndian(tail.Slice(tailLength - 8, 8), _length * 8);
        Compress(_state, tail[..tailLength]);

        byte[] digest = new byte[DigestLength];
        for (int word = 0; word < 8; word++)
            BinaryPrimitives.WriteUInt32BigEndian(digest.AsSpan(word * 4, 4), _state[word]);
        return digest;
    }

    /// <summary>Compresses whole 64-byte blocks into the state.</summary>
    private static void Compress(uint[] state, ReadOnlySpan<byte> blocks)
    {
        if (ArmSha256.IsSupported)
            CompressWithArmInstructions(state, blocks);
        else
            CompressPortably(state, blocks);
    }

    private static void CompressPortably(uint[] state, ReadOnlySpan<byte> blocks)
    {
        Span<uint> schedule = stackalloc uint[64];
        uint[] k = RoundConstants;
        for (int offset = 0; offset < blocks.Length; offset += BlockLength)
        {
            for (int i = 0; i < 16; i++)
                schedule[i] = BinaryPrimitives.ReadUInt32BigEndian(blocks.Slice(offset + (i * 4), 4));
            for (int i = 16; i < 64; i++)
            {
                uint s0 = uint.RotateRight(schedule[i - 15], 7) ^ uint.RotateRight(schedule[i - 15], 18) ^ (schedule[i - 15] >> 3);
                uint s1 = uint.RotateRight(schedule[i - 2], 17) ^ uint.RotateRight(schedule[i - 2], 19) ^ (schedule[i - 2] >> 10);
                schedule[i] = schedule[i - 16] + s0 + schedule[i - 7] + s1;
            }

            uint a = state[0], b = state[1], c = state[2], d = state[3], e = state[4], f = state[5], g = state[6], h = state[7];
            for (int i = 0; i < 64; i++)
            {
                uint t1 = h + (uint.RotateRight(e, 6) ^ uint.RotateRight(e, 11) ^ uint.RotateRight(e, 25)) + ((e & f) ^ (~e & g)) + k[i] + schedule[i];
                uint t2 = (uint.RotateRight(a, 2) ^ uint.RotateRight(a, 13) ^ uint.RotateRight(a, 22)) + ((a & b) ^ (a & c) ^ (b & c));
                h = g;
                g = f;
                f = e;
                e = d + t1;
                d = c;
                c = b;
                b = a;
                a = t1 + t2;
            }

            state[0] += a;
            state[1] += b;
            state[2] += c;
            state[3] += d;
            state[4] += e;
            state[5] += f;
            state[6] += g;
            state[7] += h;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    private static void CompressWithArmInstructions(uint[] state, ReadOnlySpan<byte> blocks)
    {
        Vector128<uint> abcd = Vector128.Create(state[0], state[1], state[2], state[3]);
        Vector128<uint> efgh = Vector128.Create(state[4], state[5], state[6], state[7]);
        ReadOnlySpan<uint> k = RoundConstants;
        Span<Vector128<uint>> message = stackalloc Vector128<uint>[4];
        for (int offset = 0; offset < blocks.Length; offset += BlockLength)
        {
            for (int i = 0; i < 4; i++)
            {
                ReadOnlySpan<byte> words = blocks.Slice(offset + (i * 16), 16);
                message[i] = Vector128.Create(
                    BinaryPrimitives.ReadUInt32BigEndian(words),
                    BinaryPrimitives.ReadUInt32BigEndian(words[4..]),
                    BinaryPrimitives.ReadUInt32BigEndian(words[8..]),
                    BinaryPrimitives.ReadUInt32BigEndian(words[12..]));
            }

            Vector128<uint> savedAbcd = abcd;
            Vector128<uint> savedEfgh = efgh;
            // Sixteen groups of four rounds. Group g takes words 4g to 4g+3, and, while three groups remain to be
            // scheduled, replaces them with words 4g+16 to 4g+19.
            for (int group = 0; group < 16; group++)
            {
                Vector128<uint> words = message[group & 3];
                Vector128<uint> wk = words + Vector128.Create(k[group * 4], k[(group * 4) + 1], k[(group * 4) + 2], k[(group * 4) + 3]);
                if (group < 12)
                {
                    message[group & 3] = ArmSha256.ScheduleUpdate1(
                        ArmSha256.ScheduleUpdate0(words, message[(group + 1) & 3]),
                        message[(group + 2) & 3],
                        message[(group + 3) & 3]);
                }

                Vector128<uint> before = abcd;
                abcd = ArmSha256.HashUpdate1(abcd, efgh, wk);
                efgh = ArmSha256.HashUpdate2(efgh, before, wk);
            }

            abcd += savedAbcd;
            efgh += savedEfgh;
        }

        state[0] = abcd[0];
        state[1] = abcd[1];
        state[2] = abcd[2];
        state[3] = abcd[3];
        state[4] = efgh[0];
        state[5] = efgh[1];
        state[6] = efgh[2];
        state[7] = efgh[3];
    }
}
