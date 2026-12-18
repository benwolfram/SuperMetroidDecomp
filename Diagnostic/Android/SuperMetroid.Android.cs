namespace Game;

/// <summary>
/// The Android diagnostic makes its own assets, as the game does on a handheld: Android lets no app read another's, so it
/// cannot read the game's.
/// </summary>
public partial class SuperMetroid
{
#if GODOT_ANDROID
    /// <summary>The assets are made on the device from the ROM the player chooses.</summary>
    public override Engine.Content.AssetsMaker AssetsMaker => new RomAssets();
#else
    /// <summary>The editor's runs read the project's own assets, and make none.</summary>
    public override Engine.Content.AssetsMaker AssetsMaker =>
        throw new InvalidOperationException("The Android diagnostic makes its assets on the device alone.");
#endif
}
