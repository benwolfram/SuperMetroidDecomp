using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Hud;
using SuperMetroid.Core.Input;
using SuperMetroid.Core.Rooms;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The game's messages: the picture of each that is shown as a picture, for every set of graphics a room is drawn with;
/// the lettering and words of the item messages, which the Godot game writes (#4480 to #4500); and how a message is
/// shown (<c>messages/box.json</c>): the window that opens and closes about it, when a question reads its answer, and
/// what a written message is drawn with.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The file of how a message is shown.</summary>
    private const string MessageBoxFile = "messages/box.json";

    /// <summary>
    /// The name the Godot game keeps one of the old controller's buttons under: the control an action of play is on,
    /// whose glyph a written message draws.
    /// </summary>
    private static string ControlName(ControllerButton button) => button switch
    {
        ControllerButton.A => "a",
        ControllerButton.B => "b",
        ControllerButton.X => "x",
        ControllerButton.Y => "y",
        ControllerButton.Select => "select",
        ControllerButton.L => "l",
        ControllerButton.R => "r",
        _ => throw new InvalidDataException($"The Godot game keeps no control for the old button {button}."),
    };

    /// <summary>The ending of the name of the picture of <paramref name="button"/>'s glyph.</summary>
    private static string ButtonPictureName(ControllerButton button) => EngineSheets.FileName(ControllerButtonKeys.Written.Of(button));

    /// <summary>How many updates <paramref name="message"/> stays up before it can be dismissed.</summary>
    /// <exception cref="InvalidDataException">The message is one that is not held.</exception>
    private static int MessageHold(GameplayMessageId message) => GameplayMessageBoxDefinitions.Message(message).MinimumDisplayFrames
        ?? throw new InvalidDataException($"The message {message} has no time it stays up.");

    /// <summary>
    /// How many updates one of the old message box's pauses lasts: the pause is begun on a box's pauses of its own
    /// and counted until it is over.
    /// </summary>
    private static int UpdatesOf(Action<MessageBoxPauses> begin)
    {
        var pauses = new MessageBoxPauses();
        begin(pauses);
        int updates = 0;
        while (!pauses.IsOver)
        {
            pauses.Advance();
            updates++;
        }

        return updates;
    }

    /// <summary>
    /// What each update of one of the old message box's pauses does while the box covers play: whether the music's
    /// queue gets its turn, how many turns the sounds' queues get, and whether the room's liquid, statues and a power
    /// bomb's blast move.
    /// </summary>
    private static List<MessagePauseUpdateData> PauseOf(Action<MessageBoxPauses> begin)
    {
        var pauses = new MessageBoxPauses();
        begin(pauses);
        var updates = new List<MessagePauseUpdateData>();
        while (!pauses.IsOver)
        {
            MessageBoxFrameAudio update = pauses.Advance();
            if (update.MusicQueuePasses > 1)
                throw new InvalidDataException("An update of a message box's pause gives the music more than one turn.");
            updates.Add(new MessagePauseUpdateData
            {
                Music = update.MusicQueuePasses != 0,
                SoundTurns = update.SoundQueuePasses,
                OpensRoom = update.AdvancesLiquidWaveAndStatueDescent,
            });
        }

        return updates;
    }

    /// <summary>
    /// When the old save question looks at the controller: how many updates it waits after its window has opened
    /// before its first look, and how many between one look and the next, counted on the old cadence itself.
    /// </summary>
    private static (int First, int Between) QuestionReads()
    {
        var cadence = new SaveChoiceInputCadence();
        cadence.Begin();
        int WaitsBeforeRead()
        {
            int waits = 0;
            while (true)
            {
                SaveChoiceInputCadence.Update update = cadence.Advance();
                if (update == SaveChoiceInputCadence.Update.ReadsController)
                    return waits;
                if (update != SaveChoiceInputCadence.Update.Waits)
                    throw new InvalidDataException($"The save question's cadence gave {update} with no choice moved.");
                waits++;
            }
        }

        int first = WaitsBeforeRead();
        return (first, WaitsBeforeRead());
    }

    /// <summary>
    /// Writes the pictures of the game's messages that are shown as pictures, once for every set of graphics a room is
    /// drawn with: a message is drawn with the room's own colours. One that asks yes or no has a picture of each answer
    /// chosen. The item messages are written by the game in place of the old game's pictures, which are not written:
    /// their lettering and words are. Then writes how a message is shown.
    /// </summary>
    private void WriteMessages()
    {
        const string family = AssetFamilyNames.RoomBlockSheetDirectoryName;
        GiveItemMessageWords();
        Dictionary<string, NoticeData> notices = WriteNotices(family, Layouts.GraphicsSets);
        (int firstRead, int betweenReads) = QuestionReads();
        _tree.WriteData(MessageBoxFile, new MessageBoxStyleData
        {
            Notices = notices,
            CentreY = GameplayMessageBoxDefinitions.Layout.WindowCenterY,
            FullRadius = GameplayMessageBoxDefinitions.Timing.MaximumRadiusPixels,
            RadiusStep = GameplayMessageBoxDefinitions.Timing.RadiusStepPixels,
            // The old box's first update of nothing is the update of play that asked for it, which the Godot game
            // stops part way through; and the rest of that update is played on the last update of nothing once
            // the box has closed.
            BeforeOpening = PauseOf(pauses => pauses.BeginBeforeOpening()),
            AfterClosing = PauseOf(pauses => pauses.BeginAfterClosing()),
            // The old game asks every library of sounds to stop as a box opens over play.
            SilencesSounds = true,
            // The old fanfare ($84:8BDD, every item's) asks nothing to stop: the box it comes with does.
            FanfareSilencesSounds = false,
            FirstReadUpdates = firstRead,
            UpdatesBetweenReads = betweenReads,
            // The old question's choice is moved by the menus' left and right, and by select: select is the button the
            // old game gives the choosing of an item to.
            MoveActions = ["menu_left", "menu_right", "item_select"],
            MoveSound = EngineNames.Sound(SamusSound.MenuCursor),
            Written = WriteMessageLettering(family, Layouts.GraphicsSets),
        }.Serialize());
    }
}
