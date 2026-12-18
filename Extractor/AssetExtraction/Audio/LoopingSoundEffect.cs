using SuperMetroid.Core.Audio;

namespace SuperMetroid.AssetExtraction.Audio;

/// <summary>A never-ending sound effect, as the clip manifest stores it (#2560): one looping layer per channel.</summary>
/// <param name="Layers">The channels' layers.</param>
public sealed partial record LoopingSoundEffect(IReadOnlyList<LoopingSoundEffectLayer> Layers) : SoundEffectShape
{
}
