
namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>
/// One phrase-flow instruction of a music track (#2548): a closed choice of playing a phrase, turning the driver's
/// fast-forward on or off, repeating from an earlier instruction, or ending the track. Each holds only its own operands.
/// </summary>
public abstract partial record AudioMusicTrackInstructionMetadata;
