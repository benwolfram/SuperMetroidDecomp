namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The game's own control styles (#4295), each a file of <c>controls/schemes</c> the Controls page offers: CLASSIC, the
/// cartridge's controls with an item button for each item that toggles it; GBA, the item chosen in her hand only while
/// ARM is held; and MODERN, each item on a button of its own that puts it in her hand and uses it at once, with nothing
/// to cycle through.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The Modern style's item buttons: each button's action, the item it puts in hand, and the action that uses it.</summary>
    private static readonly (string Button, string Item, string Uses)[] ModernItemButtons =
    [
        ("missile", "missiles", "attack"), ("super_missile", "super_missiles", "attack"), ("power_bomb", "power_bombs", "attack"),
        ("xray", "xray_scope", "run"), ("grapple", "grapple_beam", "attack"),
    ];

    /// <summary>Writes the game's own control styles.</summary>
    private void WriteControlSchemes()
    {
        _tree.WriteData("controls/schemes/classic.json", new ControlSchemeData { Order = 0, ItemChoice = "toggle" }.Serialize());
        _tree.WriteData("controls/schemes/gba.json", new ControlSchemeData { Order = 1, ItemChoice = "armed" }.Serialize());

        var hands = new Dictionary<string, ItemHandData?>();
        var rules = new Dictionary<string, InputRuleData?>
        {
            ["no_item_select"] = new() { Order = 0, Drops = ["item_select"] },
            ["no_item_cancel"] = new() { Order = 1, Drops = ["item_cancel"] },
        };
        for (int index = 0; index < ModernItemButtons.Length; index++)
        {
            (string button, string item, string uses) = ModernItemButtons[index];
            hands[item] = new() { Order = index, Held = [button], Items = [item] };
            rules[$"{button}_uses"] = new() { Order = 2 + index, Held = [button], Gives = [uses] };
        }

        _tree.WriteData("controls/schemes/modern.json", new ControlSchemeData { Order = 2, ItemChoice = "toggle", Hands = hands, Rules = rules }.Serialize());
    }

    /// <summary>Writes the game's own difficulty, NORMAL, the cartridge's game: a mod adds others beside it (#3038).</summary>
    private void WriteDifficulties() => _tree.WriteData("difficulties/normal.json", new DifficultyData { Order = 0 }.Serialize());
}
