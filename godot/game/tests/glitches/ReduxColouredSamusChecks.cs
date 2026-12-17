using Engine.Actors;
using Engine.Actors.Components;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The Super Metroid Redux mod's Coloured Samus (#4805): the equipment page shows her drawn in colour, in the colours of
/// the suit she is seen in, as Redux loads its suit's palette over the page's ($82:F70F, with the Gravity Suit's before
/// the Varia Suit's); nothing of it but her colours file and the names of the pictures, which show her as the extractor
/// draws her from the ending's Samus waiting in her suit, in the ending's colours.
/// </summary>
public sealed class ReduxColouredSamusChecks
{
    /// <summary>The ending's lightest suit ink, its palette's colour 2, as the extracted picture of her in colour is drawn.</summary>
    private static readonly Color SuitLight = Color.Color8(0xff, 0x84, 0x84);

    /// <summary>An ink of the ending's own, which no suit's palette has: the suits draw it in their colour 12.</summary>
    private static readonly Color EndingOwnInk = Color.Color8(0xb5, 0x84, 0x00);

    /// <summary>The power suit's colours 2 and 12 ($9B:9400).</summary>
    private static readonly (Color Light, Color OwnInk) PowerSuit = (Color.Color8(0xef, 0xef, 0x00), Color.Color8(0x94, 0x94, 0x00));

    /// <summary>The Varia Suit's colours 2 and 12 ($9B:9520).</summary>
    private static readonly (Color Light, Color OwnInk) VariaSuit = (Color.Color8(0xff, 0xbd, 0x00), Color.Color8(0x94, 0x94, 0x00));

    /// <summary>The Gravity Suit's colours 2 and 12 ($9B:9800).</summary>
    private static readonly (Color Light, Color OwnInk) GravitySuit = (Color.Color8(0xff, 0x84, 0x84), Color.Color8(0xa5, 0x9c, 0x00));

    /// <summary>
    /// With Coloured Samus on, the wireframe's place shows her in colour, as the extractor draws her for that wireframe,
    /// and her suit's inks in the colours of the suit she wears: the power suit's, the Varia Suit's, the Gravity Suit's,
    /// with or without the Varia Suit under it. Without it, the wireframe is shown as the cartridge draws it, and nothing
    /// changes its colours whatever she wears. Every case plays under TAS SYNC, which lays only what changes no play: the
    /// option is look alone.
    /// </summary>
    [Check]
    public void TheWireframeShowsHerInTheColoursOfHerSuitWithColouredSamusOn()
    {
        GlitchRoom room = GlitchRoom.Open("redux_coloured_samus", 16, 16, (_, row) => row == 12);
        using var assets = new GlitchAssets();
        ProjectMod[] on = [new ProjectMod("redux", "coloured_samus")];
        (string Label, string[] Suits, ProjectMod[] Mods, bool InColour, (Color Light, Color OwnInk) Shown)[] cases =
        [
            ("the power suit, Coloured Samus on", [], on, true, PowerSuit),
            ("the Varia Suit, Coloured Samus on", [Equipment.VariaSuit], on, true, VariaSuit),
            ("the Gravity Suit, Coloured Samus on", [Equipment.GravitySuit], on, true, GravitySuit),
            ("both suits, Coloured Samus on", [Equipment.VariaSuit, Equipment.GravitySuit], on, true, GravitySuit),
            ("the power suit, Coloured Samus off", [], [], false, (SuitLight, EndingOwnInk)),
            ("the Gravity Suit, Coloured Samus off", [Equipment.GravitySuit], [], false, (SuitLight, EndingOwnInk)),
        ];
        foreach ((string label, string[] suits, ProjectMod[] mods, bool inColour, (Color light, Color ownInk)) in cases)
        {
            using var play = Paused(room, assets, mods, suits);
            ActorVisual wireframe = Wireframe(play);
            string inColourPicture = wireframe.Picture.Replace("_wireframe_", "_samus_", StringComparison.Ordinal);
            Expect.True(play.Session.Content.Has(inColourPicture), $"{label}: the extractor draws her in colour for {wireframe.Picture}");
            Expect.Equal(
                inColour, play.Session.Content.FileOf(wireframe.Picture) == play.Session.Content.FileOf(inColourPicture),
                $"{label}: whether the wireframe's place shows her in colour");
            Expect.Equal((light, ownInk), InksShown(wireframe), $"{label}: her suit's lightest ink and the ending's own");
        }
    }

    /// <summary>
    /// The wireframe takes the colours of a suit switched off on the page at once, as Redux loads its palette again at
    /// each switch ($82:B5C5, $82:B5E3): with both suits, the Gravity Suit switched off leaves the Varia Suit's colours.
    /// The selector starts on the Varia Suit, the first thing she has; down takes it to the Gravity Suit.
    /// </summary>
    [Check]
    public void SwitchingTheGravitySuitOffShowsTheVariaSuitsColours()
    {
        GlitchRoom room = GlitchRoom.Open("redux_coloured_samus", 16, 16, (_, row) => row == 12);
        using var assets = new GlitchAssets();
        using var play = Paused(room, assets, [new ProjectMod("redux", "coloured_samus")], [Equipment.VariaSuit, Equipment.GravitySuit]);
        Expect.Equal(GravitySuit, InksShown(Wireframe(play)), "both suits on");
        play.Step(GameAction.MenuDown);
        for (int update = 0; update < 10; update++)
            play.Step();
        play.Step(GameAction.Jump, GameAction.Confirm);
        for (int update = 0; update < 10; update++)
            play.Step();
        Expect.False(play.Samus.Inventory.IsOn(Equipment.GravitySuit), "the Gravity Suit is switched off");
        Expect.Equal(VariaSuit, InksShown(Wireframe(play)), "the Gravity Suit switched off");
    }

    /// <summary>Pauses wearing <paramref name="suits"/>, with <paramref name="mods"/> laid and TAS SYNC on, and turns to the equipment page.</summary>
    private static GlitchPlay Paused(GlitchRoom room, GlitchAssets assets, ProjectMod[] mods, string[] suits)
    {
        var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right, assets: assets, projectMods: mods);
        foreach (string suit in suits)
            play.Samus.Inventory.Grant(suit);
        play.Step(GameAction.Pause);
        // Up angled turns to the equipment page, which takes its presses once it has slid in.
        for (int update = 0, inUse = 0; inUse < 200; update++)
        {
            if (update == 2000)
                throw new CheckFailedException("The pause screen did not come into use.");
            bool used = play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse };
            inUse += used ? 1 : 0;
            play.Step(used && inUse <= 10 ? [Actions.MenuPageRight] : []);
        }

        return play;
    }

    /// <summary>The equipment page's wireframe, in whose place Coloured Samus shows her in colour.</summary>
    private static ActorVisual Wireframe(GlitchPlay play) =>
        ((PauseScreen)play.Session.Mode).FindChild("Wireframe", recursive: true, owned: false) as ActorVisual
            ?? throw new CheckFailedException("The equipment page shows no wireframe.");

    /// <summary>What <paramref name="wireframe"/> shows the ending's lightest suit ink and its ink of its own as.</summary>
    private static (Color Light, Color OwnInk) InksShown(ActorVisual wireframe) => (wireframe.ShownAs(SuitLight, 0), wireframe.ShownAs(EndingOwnInk, 0));
}
