using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Frontend.Title;
using SuperMetroid.Core.Frontend.Title.Artwork;
using SuperMetroid.Core.Fx.ColourEffects;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// How the title comes up: four cards of words typed a letter at a time, each followed by a move across the backdrop
/// seen from close to, the last by the backdrop drawing back to its own size; then the title fades in over it, and
/// the copyright under that. The larva in its tube on the backdrop pulses and cries throughout.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The opening of the title, for the title's data file; its pictures go under <paramref name="folder"/>.</summary>
    private TitleOpeningData TitleOpening(string folder)
    {
        // A title sprite drawn at a place, by where its corner then lies.
        (int X, int Y) Corner(string frame, Offset16<ScreenPixels> origin)
        {
            (int _, int _, int originX, int originY) = _sheets.SpriteSize(SpriteSheetId.Title, frame);
            return (origin.X - originX, origin.Y - originY);
        }

        var steps = new List<TitleStepData>();
        foreach (TitleTextSequenceDefinition sequence in TitleSequenceDefinitions.TextSequences.All)
        {
            (_, TitleCardDefinition card, Offset16<ScreenPixels> origin, TitleSpriteColouring colouring) = sequence;
            // The card's words, in a lettering of its letters as the card draws them (#4829): each letter a cell, typed
            // where the card's corner lies. A space is a letter that shows nothing, and still takes its turn to be typed.
            var frames = new List<string>();
            var typed = new System.Text.StringBuilder();
            (int x, int y) = (0, 0);
            foreach (TitleCardTyping typing in TitleCards.Typings(card))
            {
                string frame = TitleSpriteDefinitions.LetterFrameName(typing);
                char letter = card.Text[typing.Letters - 1];
                if (_sheets.SpriteIsBlank(SpriteSheetId.Title, frame) != (letter == ' '))
                    throw new InvalidDataException($"The title's card {card.Card} types \"{letter}\" as {frame}, which {(letter == ' ' ? "shows something" : "shows nothing")}.");
                if (letter == ' ')
                    continue;
                (x, y) = Corner(frame, origin);
                frames.Add(frame);
                typed.Append(letter);
            }

            string lettering = CellLettering(SpriteSheetId.Title, frames, typed.ToString(), $"{folder}/{Named(card.Card)}_letters", null, TitleShades.Drawn(colouring).Key);
            steps.Add(new TitleStepData
            {
                Card = new TitleCardData
                {
                    OpeningUpdates = card.OpeningFrames, HoldUpdates = card.HoldFrames,
                    Words = new PlacedWordsData
                    {
                        Words = Words($"title_{Named(card.Card)}", card.Text), Lettering = lettering, X = x, Y = y,
                        Centred = InMiddle(x, card.Text.Length * Cell, MenuScreenWidth),
                    },
                },
            });
            steps.Add(card.Ending switch
            {
                TitleCardCue.StartLowerPan => Pan(TitleSequenceDefinitions.Scenes.LowerPan, -1, 0, "x_below", TitleSequenceDefinitions.Scenes.LowerPanEndX),
                TitleCardCue.StartUpperPan => Pan(TitleSequenceDefinitions.Scenes.UpperPan, -1, 0, "x_below", TitleSequenceDefinitions.Scenes.UpperPanEndX),
                TitleCardCue.StartDownwardPan => Pan(TitleSequenceDefinitions.Scenes.DownwardPan, 0, 1, "y_at_least", TitleSequenceDefinitions.Scenes.DownwardPanEndY),
                TitleCardCue.StartFinalZoom => new TitleStepData
                {
                    Zoom = Scene(TitleSequenceDefinitions.Scenes.FinalZoom, new TitleZoomData
                    {
                        // The backdrop draws back by the finest step there is, on every so many updates.
                        GrowsBy = Pixels.FromNumber(FloorZoom.OwnSize.FloorPixelsPerScreenPixel - FloorZoom.OwnSize.Narrowed(FloorZoomStep.Finest).FloorPixelsPerScreenPixel),
                        Every = TitleSequenceDefinitions.Scenes.FinalZoomCadence.Period,
                    }),
                },
                _ => throw new InvalidDataException($"A card of the title ends by {card.Ending}, which this does not know."),
            });
        }

        // A picture that fades in: one picture, as its sheet has it, whose colours come up a step at a time and then
        // stay. Each step is the old fade's shade laid over the colouring the title draws it in; the last is what it
        // rests in.
        TitleFadingData Fading(string frame, Offset16<ScreenPixels> origin, TitleSpriteColouring colouring, ColourEffectId effect, string name)
        {
            string picture = _sheets.WriteSpriteWithRegions(_tree, SpriteSheetId.Title, frame, $"{folder}/{name}.png");
            var places = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [picture] = [EngineSheets.SheetOf(SpriteSheetId.Title)] };
            (int x, int y) = Corner(frame, origin);
            return new TitleFadingData
            {
                X = x,
                Y = y,
                Picture = picture,
                Fade = ColourSteps(effect, shade => ShadeChange($"{TitleShades.Drawn(colouring).Key}+{shade}", EngineSheets.SpriteFamily, places)),
            };
        }

        return new TitleOpeningData
        {
            Music = MusicName(TitleSequenceDefinitions.Music.OpeningTrack),
            LetterUpdates = TitleCardDefinitions.LetterFrames,
            // How far the letters already typed move as each further one is.
            LetterScroll = Place(TitleCardDefinitions.TypedScroll.X, TitleCardDefinitions.TypedScroll.Y),
            Steps = steps,
            Logo = Fading(
                "Title.SuperMetroidLogo", TitleSequenceDefinitions.Sprites.LogoOrigin, TitleSequenceDefinitions.Sprites.LogoColouring,
                TitleSequenceDefinitions.Fades.Logo, "logo"),
            LogoHold = TitleSequenceDefinitions.Timing.LogoHoldFrames,
            Copyright = Fading(
                "Title.NintendoCopyright", TitleSequenceDefinitions.Sprites.CopyrightOrigin, TitleSequenceDefinitions.Sprites.CopyrightColouring,
                TitleSequenceDefinitions.Fades.Copyright, "copyright"),
            CopyrightHold = TitleSequenceDefinitions.Timing.CopyrightHoldFrames,
            // The screen's brightness goes from full to black in fifteen steps: skipping the opening takes them some at
            // a time, an update each, the last step short; leaving the title takes them one every so many updates.
            SkipFadeUpdates = (SuperMetroid.Core.Rendering.DisplayBrightness.StepsFromBlackToFull + TitleSequenceDefinitions.Timing.SkipFadeBrightnessStep - 1)
                / TitleSequenceDefinitions.Timing.SkipFadeBrightnessStep,
            LeaveFadeLevels = SuperMetroid.Core.Rendering.DisplayBrightness.StepsFromBlackToFull,
            LeaveFadeUpdates = SuperMetroid.Core.Rendering.DisplayBrightness.StepsFromBlackToFull * TitleSequenceDefinitions.Timing.TitleFadeUpdatesPerStep,
        };

        static T Scene<T>(TitleFloorSceneDefinition scene, T more)
            where T : TitleSceneData
        {
            more.FloorPerPixel = Pixels.FromNumber(scene.Zoom.FloorZoom.FloorPixelsPerScreenPixel);
            more.X = scene.Position.X;
            more.Y = scene.Position.Y;
            return more;
        }

        static TitleStepData Pan(TitleFloorSceneDefinition scene, int across, int down, string ends, int at) => new()
        {
            Pan = Scene(scene, new TitlePanData
            {
                MoveX = Pixels.FromNumber((double)(across * TitleSequenceDefinitions.Scenes.PanVelocity.Pixels)),
                MoveY = Pixels.FromNumber((double)(down * TitleSequenceDefinitions.Scenes.PanVelocity.Pixels)),
                Ends = ends,
                At = at,
            }),
        };
    }

    /// <summary>The larva in its tube on the title's backdrop: where it lies on the backdrop, and its pulsing and crying.</summary>
    private TitleBabyData TitleBaby(string folder)
    {
        (int _, int _, int originX, int originY) = _sheets.SpriteSize(SpriteSheetId.TitleFloor, TitleFloors.BabyFrameName(TitleBabyPose.Closed));

        // The larva is drawn in other colours as it cries: each pose of it then is a picture of its own.
        string Look(TitleBabyLook look)
        {
            string frame = TitleFloors.BabyFrameName(look.Pose);
            if (_sheets.SpriteSize(SpriteSheetId.TitleFloor, frame) is var (_, _, x, y) && (x != originX || y != originY))
                throw new InvalidDataException("The larva's pictures on the title's backdrop do not all lie alike.");
            return look.Crying
                ? _sheets.WriteSprite(_tree, SpriteSheetId.TitleFloor, frame, $"{folder}/baby_{Named(look.Pose)}_cry.png", TitleShades.CryingBaby(look.Pose).Key)
                : _sheets.WriteSprite(_tree, SpriteSheetId.TitleFloor, frame, $"{folder}/baby_{Named(look.Pose)}.png");
        }

        TimelineData timeline = EngineTimelines.Of(TitleBabyAnimation.Segments, TitleBabyAnimation.Playing, Look, static (SoundEffectId cry) => EngineNames.SoundCue(cry));
        return new TitleBabyData { X = -originX, Y = -originY, Timeline = timeline };
    }
}
