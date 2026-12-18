using SuperMetroid.Core.Fx.ColourEffects;
using SuperMetroid.Core.Rooms;

namespace SuperMetroid.Core.Frontend.Intro;

/// <summary>The opening cinematic's shared definitions: its text layout, crossfade timing, music, actors' sounds, and the narration caret.</summary>
public static partial class IntroCinematicDefinitions
{
    /// <summary>The timing of the repeating crossfades between the narration and the flashback scenes.</summary>
    public static partial class Crossfade
    {
        /// <summary>
        /// The crossfaded scenes in the order their shades are listed and laid over each other (#2567): the narration's, the
        /// flashback's, then the laboratory's.
        /// </summary>
        internal static IReadOnlyList<IntroCrossfadeScene> ShadedScenes { get; } =
            [IntroCrossfadeScene.Narration, IntroCrossfadeScene.Flashback, IntroCrossfadeScene.Laboratory];
    }

    /// <summary>
    /// The old Mother Brain fight's blinking background lights (#1733), started as a crossfade into a flashback ends while
    /// Samus draws first, and ended on the update the cinematic starts page two.
    /// </summary>
    public const ColourEffectId FightLights = ColourEffectId.OldMotherBrainFightBackgroundLights;

    /// <summary>Samus as the flashback to her fight with Mother Brain sets her up.</summary>
    public static partial class Flashback
    {
        /// <summary>The Missiles she carries, and her capacity for them.</summary>
        public const int Missiles = 900;
    }

    /// <summary>The actors' sounds.</summary>
    public static partial class Sounds
    {
        /// <summary>The Baby Metroid's first cry.</summary>
        public static readonly SoundEffectId BabyHighCry = RoomSound.BabyMetroidHighCry;
        /// <summary>The typewriter sound while narration characters appear.</summary>
        public static readonly SoundEffectId Typewriter = RoomSound.Typewriter;
        /// <summary>The sound of the Baby Metroid hatching.</summary>
        public static readonly SoundEffectId EggHatch = EnemySound.ContactKill;
    }

    /// <summary>The narration caret's positions and the text characters' size.</summary>
    public static partial class NarrationLayout
    {
        /// <summary>The caret's leftmost column, in pixels.</summary>
        public const int CaretLeftX = 8;
        /// <summary>Width and height of one text character in pixels.</summary>
        public const int CharacterPixelSize = 8;
        /// <summary>The Japanese text's next-page arrow's column, in pixels from the screen's left: the screen's middle (#1655).</summary>
        public const int NextPageArrowX = 128;
        /// <summary>The Japanese text's next-page arrow's row, in pixels from the screen's top: below the page's text (#1655).</summary>
        public const int NextPageArrowY = 216;
    }
}
