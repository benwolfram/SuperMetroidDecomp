using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Bosses.SporeSpawn;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Bosses.SporeSpawn.Artwork;

/// <summary>
/// Spore Spawn's extracted RGB5 images, each kept as extracted. Health thresholds, death timing, and target/current
/// palette ownership remain compiled behavior.
/// </summary>
public sealed partial class SporeSpawnColorCatalog
{
    /// <summary>The extracted spore colours.</summary>
    private readonly ColourRows spores;
    /// <summary>The extracted health bands.</summary>
    private readonly KeyedColourRows<SporeSpawnHealthBand> health;
    /// <summary>The extracted sprite-death phases.</summary>
    private readonly ColourRows deathSprite;
    /// <summary>The extracted level-graphics death phases.</summary>
    private readonly ColourRows deathLevel;
    /// <summary>The extracted background death phases.</summary>
    private readonly ColourRows deathBackground;

    /// <summary>Keeps every complete extracted colour set.</summary>
    /// <param name="spores">The spores' <see cref="SporeSpawnColorFormat.ColorsPerFrame"/> colours.</param>
    /// <param name="health">The health bands' colours.</param>
    /// <param name="deathSprite">The sprite-death phases' colours.</param>
    /// <param name="deathLevel">The level-graphics death phases' colours.</param>
    /// <param name="deathBackground">The background death phases' colours.</param>
    /// <exception cref="InvalidDataException">A set is missing a frame or a colour.</exception>
    internal SporeSpawnColorCatalog(RgbColor[] spores, IReadOnlyDictionary<SporeSpawnHealthBand, RgbColor[]> health, RgbColor[][] deathSprite, RgbColor[][] deathLevel,
        RgbColor[][] deathBackground)
    {
        this.spores = new ColourRows(spores, SporeSpawnColorFormat.ColorsPerFrame, "Spore Spawn spores");
        this.health = new KeyedColourRows<SporeSpawnHealthBand>(health, SporeSpawnHealthBandDefinitions.HighestFirst,
            SporeSpawnColorFormat.ColorsPerFrame, "Spore Spawn health band");
        this.deathSprite = new ColourRows(deathSprite, SporeSpawnColorFormat.DeathSpriteFrameCount,
            SporeSpawnColorFormat.ColorsPerFrame, "Spore Spawn death sprite");
        this.deathLevel = new ColourRows(deathLevel, SporeSpawnColorFormat.DeathSceneFrameCount,
            SporeSpawnColorFormat.ColorsPerFrame, "Spore Spawn death level");
        this.deathBackground = new ColourRows(deathBackground, SporeSpawnColorFormat.DeathSceneFrameCount,
            SporeSpawnColorFormat.ColorsPerFrame, "Spore Spawn death background");
    }

    /// <summary>Gets extracted spore ink 0–15, shown in sprite palette 7.</summary>
    public RgbColor ResolveSpore(int color) => spores.Colour(color);
    /// <summary>Gets extracted ink 0–15 of health band <paramref name="band"/>, selected by boss health and copied to sprite palette 1.</summary>
    public RgbColor ResolveHealth(SporeSpawnHealthBand band, int color) =>
        health.Colour(band, color);
    /// <summary>Gets extracted ink 0–15 of sprite-death phase 0–7.</summary>
    public RgbColor ResolveDeathSprite(int frame, int color) => deathSprite.Colour(frame, color);
    /// <summary>Gets extracted ink 0–15 of level-graphics death phase 0–6, assigned to background palette 4 by the death-script owner.</summary>
    public RgbColor ResolveDeathLevel(int frame, int color) => deathLevel.Colour(frame, color);
    /// <summary>Gets extracted ink 0–15 of background death phase 0–6, assigned to background palette 7 by the death-script owner.</summary>
    public RgbColor ResolveDeathBackground(int frame, int color) => deathBackground.Colour(frame, color);
}
