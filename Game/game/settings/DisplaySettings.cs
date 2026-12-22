using Engine.Core;
using GraphicsRenderer = Engine.Core.Renderer;

namespace Game.Settings;

/// <summary>How the game is shown on a HUD style (<see cref="DisplaySettings.HudStyle"/>).</summary>
public enum HudStyle
{
    /// <summary>The HUD as the cartridge has it, on its black strip.</summary>
    Classic,

    /// <summary>The HUD's pictures over the room, which fills the top of the screen, each part with a dark edge; the default (#5252).</summary>
    Floating,

    /// <summary>The HUD as light on Samus's visor over the room, moving with her.</summary>
    Visor,
}

/// <summary>How what Samus carries is shown on the HUD styles that are not the cartridge's (<see cref="DisplaySettings.WeaponSelect"/>).</summary>
public enum WeaponSelectStyle
{
    /// <summary>In the weapon readout at the bottom right; the default.</summary>
    Modern,

    /// <summary>As the strip's icons and counts, in the HUD's top row.</summary>
    Classic,
}

/// <summary>The size of the weapon readout (<see cref="DisplaySettings.WeaponReadout"/>).</summary>
public enum ReadoutSize
{
    /// <summary>A screen pixel for each of its pixels.</summary>
    Small,

    /// <summary>Twice that size, for a small screen held in the hand.</summary>
    Large,
}

/// <summary>
/// How the game is shown (#5253): its window, what it is drawn with, its lights and effects, its HUD, and how much moves
/// and flashes. The section of the configuration named for it; each setting's default is its own.
/// </summary>
public sealed record DisplaySettings
{
    /// <summary>The most a level (the darkness, a volume) is set to, and how far a step of it goes.</summary>
    public const int FullLevel = 100, LevelStep = 10;

    /// <summary>
    /// The darkness's usual level, the one every light and glow is given in full at and the darkness is a share of, and
    /// how far a step of it goes: half its most, so a bright screen may be given twice the usual darkness (#4565); in
    /// steps of half a level's, so every darkness it could be set to when the usual was its most can still be set.
    /// </summary>
    public const int UsualDarkness = FullLevel / 2, DarknessStep = LevelStep / 2;

    /// <summary>The darkness a player starts with: lighter than the usual (the owner's, 2026-12-06).</summary>
    public const int DefaultDarkness = 40;

    /// <summary>The VISOR LIGHT a player starts with, at which her cone shows in the air as it did before it could be set.</summary>
    public const int DefaultVisorLight = 70;

    /// <summary>How far a step of VISOR LIGHT goes.</summary>
    public const int VisorLightStep = LevelStep / 2;

    /// <summary>
    /// The shape of the cartridge's own picture, the standard screen (256 by 224), as ASPECT RATIO names it: a window
    /// of it shows the standard screen whole and nothing past it, at the scale its height
    /// <see cref="CartridgeResolution"/> names, its pixels square (#4540).
    /// </summary>
    public const string CartridgeShape = "8X7";

    /// <summary>ASPECT RATIO's choices: 16X9, and the cartridge's own shape.</summary>
    public static readonly IReadOnlyList<string> AspectRatios = ["16X9", CartridgeShape];

    /// <summary>RESOLUTION's choices for the 16X9 window, each its height.</summary>
    public static readonly IReadOnlyList<int> Resolutions = [720, 900, 1080, 1440, 2160];

    /// <summary>RESOLUTION's choices for the 8X7 window, each a whole multiple of the standard screen's height, three times it to nine.</summary>
    public static readonly IReadOnlyList<int> CartridgeResolutions = [672, 896, 1120, 1344, 1568, 1792, 2016];

    /// <summary>The computer's own renderer, as RENDERER names it.</summary>
    public const string AutoRenderer = "AUTO";

    /// <summary>Each renderer a game may offer, by the name RENDERER gives it.</summary>
    private static readonly Dictionary<string, GraphicsRenderer> RendererNames = new()
    {
        ["OPENGL"] = GraphicsRenderer.OpenGl, ["D3D11"] = GraphicsRenderer.Direct3D11, ["VULKAN"] = GraphicsRenderer.Vulkan, ["D3D12"] = GraphicsRenderer.Direct3D12,
        ["VULKAN_MOBILE"] = GraphicsRenderer.VulkanMobile,
    };

    /// <summary>RENDERER's choices: AUTO and every renderer a game may offer, by its name.</summary>
    public static readonly IReadOnlyList<string> Renderers = [AutoRenderer, .. RendererNames.Keys];

    /// <summary>Every lighting effect: the rooms' darkness, the light things give off and throw, and their shadows.</summary>
    public bool Lights { get; init; } = true;

    /// <summary>
    /// How dark the rooms are while the lights are on: from none, the cartridge's, through the lighting's usual darkness
    /// at <see cref="UsualDarkness"/>, to twice it at the most.
    /// </summary>
    public int Darkness { get; init => field = Math.Clamp(value, 0, FullLevel); } = DefaultDarkness;

    /// <summary>
    /// VISOR LIGHT: how strongly Samus's visor cone shows in the room's air, from none up, at
    /// <see cref="DefaultVisorLight"/> as it showed before it could be set. What her beam lights is not changed by it,
    /// but for none, which puts her beam out altogether and leaves the glint on her glass (#4738).
    /// </summary>
    public int VisorLight { get; init => field = Math.Clamp(value, 0, FullLevel); } = DefaultVisorLight;

    /// <summary>Every effect drawn in depth in place of the cartridge's pictures: shots, blasts, liquids and particles.</summary>
    public bool Effects3D { get; init; } = true;

    /// <summary>
    /// RESOLUTION (#4446) of the 16X9 window on a computer: its height, sixteen wide for every nine high; 720 by default,
    /// 1280x720, as the game opens (#4445). A setting of the machine, not of a game. Each shape has its own
    /// (<see cref="ResolutionNow"/>, #4643).
    /// </summary>
    public int Resolution { get; init => field = SettingChoices.Of(value, Resolutions, nameof(Resolution)); } = 720;

    /// <summary>
    /// RESOLUTION of the 8X7 window (#4643): its height, the window the standard screen at that scale; 672 by default,
    /// 768x672. The machine's, as <see cref="Resolution"/>.
    /// </summary>
    public int CartridgeResolution { get; init => field = SettingChoices.Of(value, CartridgeResolutions, nameof(CartridgeResolution)); } = 672;

    /// <summary>
    /// ASPECT RATIO (#4469): the window's shape on a computer, as width by height, written as the menus' lettering can
    /// show it: 16X9 by default, or 8X7, the cartridge's own picture (<see cref="CartridgeShape"/>). The machine's, as
    /// <see cref="Resolution"/>. 4X3, which it offered before, is read as 8X7 (#4540, <see cref="SettingNames"/>).
    /// </summary>
    public string AspectRatio { get; init => field = SettingChoices.Of(value, AspectRatios, nameof(AspectRatio)); } = "16X9";

    /// <summary>
    /// FULL SCREEN (#4446): the game fills the screen on a computer, in place of a window, at the screen's own resolution
    /// and as <see cref="AspectRatio"/> has it (#4645, <see cref="FullScreenSize"/>). Off by default; the machine's.
    /// </summary>
    public bool FullScreen { get; init; }

    /// <summary>
    /// RENDERER: what the game is drawn with, from its next start: AUTO by default, the machine's own
    /// (<see cref="GraphicsRenderer.ForMachine"/>), or one of the renderers its game offers (<see cref="GraphicsRenderer.Offered"/>).
    /// The machine's.
    /// </summary>
    public string Renderer { get; init => field = SettingChoices.Of(value, Renderers, nameof(Renderer)); } = AutoRenderer;

    /// <summary>How the HUD is shown: on its strip, over the room, or on the visor; floating by default (#5252).</summary>
    public HudStyle HudStyle { get; init; } = HudStyle.Floating;

    /// <summary>
    /// MODERN BANNERS (#5306): the item messages and the stations' and the ship's notices, the save's question among them,
    /// are shown on a band across the display (<see cref="VisorBand"/>) in place of the cartridge's boxes, whatever the HUD's
    /// style. With the VISOR HUD the band curves with the visor's glass; with the others it lies flat. On by default.
    /// </summary>
    public bool ModernBanners { get; init; } = true;

    /// <summary>
    /// WEAPON SELECT (#5308, #5324): on the HUD styles that are not the cartridge's, MODERN, the default, shows what Samus
    /// carries and her energy in the weapon readout at the bottom right, at the size <see cref="WeaponReadout"/> sets;
    /// CLASSIC shows no readout, and the HUD's top row shows the strip's icons and counts in its place.
    /// </summary>
    public WeaponSelectStyle WeaponSelect { get; init; } = WeaponSelectStyle.Modern;

    /// <summary>The weapon readout (#4813) on the HUD styles that are not the cartridge's: small by default.</summary>
    public ReadoutSize WeaponReadout { get; init; } = ReadoutSize.Small;

    /// <summary>
    /// DARK CORNERS: with the VISOR HUD, whether the glass darkens the room toward its corners, as a curved lens does. On
    /// by default.
    /// </summary>
    public bool DarkCorners { get; init; } = true;

    /// <summary>Whether the weapon readout is shown: with WEAPON SELECT MODERN, at its size; with CLASSIC, not at all (#5363).</summary>
    public bool ShowsReadout => WeaponSelect == WeaponSelectStyle.Modern;

    /// <summary>The RetroArch shader preset the picture is drawn through (#4288), by its place in the filters' folder (<see cref="Filters.FilterPresets"/>); none by default.</summary>
    public string? Filter { get; init; }

    /// <summary>
    /// REDUCED MOTION: the title's flickering lights hold steady and its REBIRTH lands without a shake; and the pause screen
    /// fades in and out and from page to page, in place of breaking into blocks and sliding; and what is on Samus's visor
    /// neither moves with her, powers on and off nor flickers (<see cref="VisorOptics.Moves"/>). Off by default.
    /// </summary>
    public bool ReducedMotion { get; init; }

    /// <summary>
    /// FLASHING (#5082): Samus is drawn on some updates and not on others after a hit and as she rides an elevator, as on the
    /// cartridge. Off, she is drawn on them all. Only what is seen changes. On by default.
    /// </summary>
    public bool Flashing { get; init; } = true;

    /// <summary>Whether the effects are drawn in depth: 3D EFFECTS on, and the lights on too, which light them (#4517).</summary>
    public bool InDepth => Lights && Effects3D;

    /// <summary>The darkness as a share of the usual (<see cref="UsualDarkness"/>), up to two: none while the lights are off.</summary>
    public float DarknessShare => Lights ? Darkness / (float)UsualDarkness : 0;

    /// <summary>VISOR LIGHT as a share of its most.</summary>
    public float VisorLightShare => VisorLight / (float)FullLevel;

    /// <summary>
    /// Whether the HUD is on the visor, and with it the visor's own effects, its curve over the messages' band among them; on
    /// the other styles none. Whether the messages are on the band is MODERN BANNERS' (<see cref="ModernBanners"/>).
    /// </summary>
    public bool OnVisor => HudStyle == HudStyle.Visor;

    /// <summary>Whether what lies on the display may darken its corners: with the HUD on the visor, as DARK CORNERS says.</summary>
    public bool DarkensCorners => !OnVisor || DarkCorners;

    /// <summary>The scale the weapon readout is drawn at.</summary>
    public int ReadoutScale => WeaponReadout == ReadoutSize.Large ? 2 : 1;

    /// <summary>Whether the window is the cartridge's own shape.</summary>
    public bool CartridgeShaped => AspectRatio == CartridgeShape;

    /// <summary>The RESOLUTION of the shape set: each shape keeps its own.</summary>
    public int ResolutionNow => CartridgeShaped ? CartridgeResolution : Resolution;

    /// <summary>These settings with the RESOLUTION of the shape set at <paramref name="height"/>.</summary>
    public DisplaySettings WithResolution(int height) => CartridgeShaped ? this with { CartridgeResolution = height } : this with { Resolution = height };

    /// <summary>The renderer chosen, or none for the computer's own.</summary>
    public GraphicsRenderer? ChosenRenderer => Renderer != AutoRenderer ? RendererNames[Renderer] : null;

    /// <summary>The name RENDERER gives <paramref name="renderer"/>, or none for one it does not name.</summary>
    public static string? NameOf(GraphicsRenderer renderer) => RendererNames.FirstOrDefault(named => named.Value == renderer).Key;

    /// <summary>These settings with the renderer <paramref name="by"/> steps on from the one chosen, among AUTO and those this computer's game offers, round again past either end.</summary>
    public DisplaySettings WithRendererStepped(int by)
    {
        string[] offered = [AutoRenderer, .. GraphicsRenderer.Offered.Select(renderer => NameOf(renderer)!)];
        int at = Array.IndexOf(offered, Renderer);
        return this with { Renderer = offered[(((at + by) % offered.Length) + offered.Length) % offered.Length] };
    }

    /// <summary>The window's size the aspect ratio set and its resolution name.</summary>
    public Godot.Vector2I WindowSize
    {
        get
        {
            string[] ratio = AspectRatio.Split('X');
            int height = ResolutionNow;
            return new Godot.Vector2I(height * int.Parse(ratio[0], System.Globalization.CultureInfo.InvariantCulture) / int.Parse(ratio[1], System.Globalization.CultureInfo.InvariantCulture), height);
        }
    }

    /// <summary>
    /// The window the aspect ratio set asks for filling <paramref name="screen"/> (#4717, #4718): at 16X9 the whole
    /// screen, whatever its shape; at 8X7 the standard screen at the largest whole scale the screen holds, the rest of the
    /// screen padded.
    /// </summary>
    public Godot.Vector2I FullScreenSize(Godot.Vector2I screen)
    {
        if (!CartridgeShaped)
            return screen;
        Godot.Vector2I standard = GameSession.StandardScreen;
        int scale = Math.Max(1, Math.Min(screen.X / standard.X, screen.Y / standard.Y));
        return standard * scale;
    }
}
