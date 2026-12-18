# OggVorbisEncoder

A managed port of libvorbis's encoder by Steve Lillis, under the MIT license in `LICENSE`, vendored from
https://github.com/SteveLillis/.NET-Ogg-Vorbis-Encoder at commit `9211018f92f09cff58bb0e98e3af322e83c48f3c`
(2026-02-03). The asset extractor encodes the Godot game's sounds and music with it, on the device (#4081).

It is vendored rather than taken from NuGet because the port as published has two defects, fixed here:

- `ProcessingState`: input was written from sample 0 instead of from the middle of the first long block
  (libvorbis's `pcm_current = centerW`), so the pre-extrapolation overwrote the first half-block of every stream and
  1024 frames were lost at 44.1 and 48 kHz.
- `Setup/Templates/Residue/Shared.cs`: the high-quality coupled residue template (stereo, quality 0.6 and up) was a
  copy of the low one, with 9 partition classes instead of libvorbis's 10, so loud low-frequency partitions were
  clamped and whole blocks decoded wrong.

With both fixed, a 48 kHz stereo encode at quality 0.6 has a setup header byte-identical to libvorbis 1.3.7's, and its
audio packets match libvorbis's but for float rounding (2,672 of 2,710 identical on a 55-second song, the rest within
an RMS of 0.7 of a 16-bit step once decoded).

The rest is as upstream wrote it, apart from the project file, which builds it for this repository's frameworks.
