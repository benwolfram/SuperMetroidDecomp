using Engine.Content;
using Engine.Shared;

namespace Engine.Core;

/// <summary>
/// The Android diagnostic readies what the game readies on a handheld before its title: its assets, made from the ROM the
/// player chooses where there are none or they are another version's, and the folder of the player's files, asked for
/// where it is due (#5091), which holds the options and mods the run plays with.
/// </summary>
public partial class GameLoop
{
    private partial void BeforeRun(GameDefinition definition, Action then)
    {
#if !TOOLS
        var assets = new InstalledAssets(definition.AssetsMaker, ContentLibrary.InstalledFolder);
        if (!ContentLibrary.IsFolderAsked && assets.IsNeeded)
        {
            GameText words = assets.Maker.Words(new SettingValues(OptionsBeforePlay(definition).Settings));
            AddChild(AssetsSetup.Of(assets, words, () => ChooseFolder(definition, then)));
            return;
        }
#endif
        ChooseFolder(definition, then);
    }

    /// <summary>Asks for the folder of the player's files where it is due, again until it can be reached, then goes on.</summary>
    private void ChooseFolder(GameDefinition definition, Action then)
    {
        try
        {
            if (PlayerFiles.Choice is { } choice && ChosenFolderScreen.IsDue(choice))
            {
                GameText words = WordsBeforePlay(definition, OptionsBeforePlay(definition), ContentLibrary.ForProject());
                AddChild(ChosenFolderScreen.Of(words, choice, () => ChooseFolder(definition, then)));
                return;
            }

            then();
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }
}
