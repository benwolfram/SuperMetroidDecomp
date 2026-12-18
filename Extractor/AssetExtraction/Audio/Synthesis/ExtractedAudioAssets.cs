namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>
/// The audio's cartridge data decoded from the cartridge (#1693), in memory: the manifest, and the upload streams and PCM
/// samples it names, each by the path the manifest gives it. The Godot game's sounds are rendered
/// from it.
/// </summary>
/// <param name="Manifest">The manifest: every upload, sample, bank and sound definition.</param>
/// <param name="Streams">Each upload stream's bytes, by the path the manifest names it at.</param>
/// <param name="Samples">Each canonical sample's PCM, by the path the manifest names it at.</param>
internal sealed partial record ExtractedAudioAssets(
    AudioAssetManifest Manifest, IReadOnlyDictionary<string, byte[]> Streams, IReadOnlyDictionary<string, short[]> Samples);
