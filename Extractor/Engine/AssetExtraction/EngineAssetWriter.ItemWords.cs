using SuperMetroid.Core.Rooms;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The words of the Godot game's item messages (#4480 to #4500): each item's name, as the cartridge's message titles
/// it; the instruction manual's description of it, the owner's approved text (#1425), line by line as the manual
/// breaks it; and, where the item is used by a button, how, in each control style or in all of them alike, in place of
/// the manual's fixed "Method of use". In braces is what is drawn in place of the words: an action's button (by the
/// action's name) or the item's icon (<c>{icon}</c>).
/// </summary>
/// <remarks>
/// The words are written in capitals, the only letters the cartridge's lettering has one to a character. The manual's
/// own words are kept as it prints them, its slips too ("can destroyed"); the asterisk that sets its notes apart has no
/// character, and the note is a line of its own without it.
/// </remarks>
public sealed partial class EngineAssetWriter
{
    /// <summary>An item's message's words: its name, its description's lines, and its controls.</summary>
    /// <param name="Title">The name.</param>
    /// <param name="Description">The description, its lines apart.</param>
    /// <param name="Controls">How it is used, the same in every style; empty for none, or where <paramref name="Styles"/> gives it.</param>
    /// <param name="Styles">How it is used in each style, by the style's name, where the styles differ.</param>
    /// <param name="Cartridge">
    /// The cartridge's own line under the title, shown for a tank after the first of its kind (#4523) and for every
    /// item with the player's ITEM DESCRIPTIONS off (#4787); empty where the cartridge's message is the title alone.
    /// </param>
    private sealed partial record ItemWords(string Title, string[] Description, string Controls = "", IReadOnlyDictionary<string, string>? Styles = null, string Cartridge = "");

    /// <summary>How an item held in hand with item select is used in each style, by the action that uses it and the item's own button.</summary>
    private static Dictionary<string, string> SelectedItem(string use, string ownButton, string after = "") => new()
    {
        ["classic"] = $"SELECT {{icon}} WITH {{item_select}} {use}{after}.",
        ["modern"] = $"{use.TrimStart('&', ',', ' ').Replace("{attack}", ownButton, StringComparison.Ordinal).Replace("{run}", ownButton, StringComparison.Ordinal)}{after}.",
    };

    /// <summary>Each item message's words.</summary>
    private static readonly IReadOnlyDictionary<GameplayMessageId, ItemWords> ItemMessageWords = new Dictionary<GameplayMessageId, ItemWords>
    {
        [GameplayMessageId.EnergyTank] = new("ENERGY TANK",
            ["EVERY ENERGY TANK THAT YOU COLLECT WILL GIVE SAMUS 99 UNITS OF ENERGY.",
             "YOU CAN REFILL YOUR ENERGY TANKS TO CAPACITY BY TAPPING IN TO AN ENERGY CHARGE UNIT."]),
        [GameplayMessageId.MissileTank] = new("MISSILE",
            ["FOR EVERY MISSILE TANK THAT YOU COLLECT, YOU'LL HAVE THE CAPACITY TO CARRY FIVE MORE MISSILES.",
             "YOU CAN REFILL YOUR MISSILE CAPACITY BY TAPPING IN TO A MISSILE CHARGE UNIT."],
            Styles: SelectedItem("& PRESS {attack}", "{missile}"), Cartridge: "SELECT {icon} & PRESS THE {attack} BUTTON."),
        [GameplayMessageId.SuperMissileTank] = new("SUPER MISSILE",
            ["SUPER MISSILES ARE MUCH MORE POWERFUL THAN STANDARD MISSILES. FOR EVERY SUPER MISSILE TANK THAT YOU COLLECT, YOU'LL BE ABLE TO CARRY FIVE MORE OF THESE EXPLOSIVE ITEMS.",
             "BLOCKS THAT SHOW THE SUPER MISSILE ICON CAN BE DESTROYED BY SUPER MISSILES."],
            Styles: SelectedItem("& PRESS {attack}", "{super_missile}"), Cartridge: "SELECT {icon} & PRESS THE {attack} BUTTON."),
        [GameplayMessageId.PowerBombTank] = new("POWER BOMB",
            ["THE BLAST OF THESE POWERFUL BOMBS CAN HIT EVERYTHING ON THE SCREEN.",
             "BLOCKS WITH THE POWER BOMB ICON CAN DESTROYED BY POWER BOMBS."],
            Styles: SelectedItem("& PRESS {attack}", "{power_bomb}", " WHILE ROLLED UP"), Cartridge: "SELECT {icon} & SET IT WITH THE {attack} BUTTON."),
        [GameplayMessageId.GrappleBeam] = new("GRAPPLING BEAM",
            ["YOU CAN USE THIS BEAM TO GRAB ONTO SPECIAL BLOCKS, THEN SWING INTO OPEN AREAS.",
             "YOU CAN SHOOT THE GRAPPLING BEAM INTO METALLIC BLOCKS WITH HOLES IN THE CENTER."],
            Styles: SelectedItem(", PRESS & HOLD {attack}", "{grapple}"), Cartridge: "SELECT {icon} PRESS & HOLD THE {attack} BUTTON."),
        [GameplayMessageId.XrayScope] = new("X-RAY SCOPE",
            ["THIS ITEM ALLOWS YOU TO SEE HIDDEN PASSAGES."],
            Styles: SelectedItem(", PRESS & HOLD {run}", "{xray}"), Cartridge: "SELECT {icon} PRESS & HOLD THE {run} BUTTON."),
        [GameplayMessageId.ReserveTank] = new("RESERVE TANK",
            ["RESERVE TANKS ACT AS SAMUS' EMERGENCY ENERGY SOURCE. RESERVE TANKS ARE EMPTY WHEN YOU COLLECT THEM."],
            "BRING THE CURSOR TO RESERVE TANK ON THE SAMUS SCREEN, THEN PRESS {confirm} TO START SUPPLYING ENERGY."),
        [GameplayMessageId.ChargeBeam] = new("CHARGE BEAM",
            ["THE CHARGE ITEM ALLOWS YOU TO CHARGE YOUR BEAM AND SEND OUT A SUPER-POWERFUL BLAST."],
            "HOLD {attack} TO CHARGE, LET GO TO FIRE."),
        [GameplayMessageId.IceBeam] = new("ICE BEAM",
            ["THE ICE BEAM FREEZES ENEMIES FOR A SHORT TIME. YOU CAN USE FROZEN ENEMIES AS PLATFORMS."]),
        [GameplayMessageId.WaveBeam] = new("WAVE BEAM",
            ["THE WAVE BEAM SENDS OUT A CHARGE IN A WAVY PATTERN AND PIERCES SOME OBSTACLES."]),
        [GameplayMessageId.SpazerBeam] = new("SPAZER",
            ["THE SPAZER BEAM IS A THREE BEAM ATTACK ALLOWING YOU TO HIT OBJECTS IN A WIDER RANGE."]),
        [GameplayMessageId.PlasmaBeam] = new("PLASMA BEAM",
            ["THE MOST POWERFUL OF ALL THE BEAMS CAN DESTROY SEVERAL TARGETS AT ONCE."]),
        [GameplayMessageId.VariaSuit] = new("VARIA SUIT",
            ["THIS SUIT CUTS THE DAMAGE FROM ENEMY ATTACKS IN HALF AND ALLOWS YOU TO EXPLORE IN HIGH-TEMPERATURE ZONES."]),
        [GameplayMessageId.GravitySuit] = new("GRAVITY SUIT",
            ["THIS SUIT REDUCES THE DAMAGE FROM ENEMY ATTACKS TO ONE FOURTH AND ALLOWS YOU TO MOVE FREELY IN WATER-FILLED AREAS.",
             // Not the manual's: the owner's, 2026-12-05, that it say what the suit does in lava (#4592).
             "THE GRAVITY SUIT ALSO PROTECTS SAMUS FROM DAMAGE IN LAVA."]),
        [GameplayMessageId.MorphBall] = new("MORPHING BALL",
            ["YOU CAN USE THE MORPHING BALL TO MAKE SAMUS ROLL INTO A BALL AND SQUEEZE INTO NARROW AREAS."],
            "PRESS {down} TWICE TO ROLL UP."),
        [GameplayMessageId.Bombs] = new("BOMB",
            ["WHEN YOU HAVE THE BOMBS, YOU CAN SET EXPLOSIVE DEVICES BY MAKING SAMUS ROLL INTO A BALL AND PRESSING THE FIRE BUTTON.",
             "IN ADDITION TO DAMAGING ENEMIES, BOMBS CAN BLOW OPEN CERTAIN SECTIONS OF THE FLOORS AND WALLS."],
            "ROLL UP & PRESS {attack}.", Cartridge: "{icon} & SET IT WITH THE {attack} BUTTON."),
        [GameplayMessageId.SpringBall] = new("SPRING BALL",
            ["THE SPRING BALL ALLOWS SAMUS TO JUMP WHILE SHE IS ROLLED UP INTO A BALL."],
            "ROLL UP & PRESS {jump}."),
        [GameplayMessageId.ScrewAttack] = new("SCREW ATTACK",
            ["THIS POWERFUL ITEM TURNS SAMUS' SUIT INTO A WEAPON. WHEN THE SCREW ATTACK IS ACTIVATED, SAMUS CAN SOMERSAULT INTO ENEMIES AND BLAST THEM OUT OF THE AIR.",
             "THE SCREW ATTACK DOES NOT WORK IN WATER UNLESS SAMUS IS WEARING THE GRAVITY SUIT."]),
        [GameplayMessageId.HiJumpBoots] = new("HI-JUMP BOOTS",
            ["THE HI-JUMP BOOTS ALLOW SAMUS TO REACH HIGHER PLACES."]),
        [GameplayMessageId.SpaceJump] = new("SPACE JUMP",
            ["WITH THE SPACE JUMP BOOTS, SAMUS CAN JUMP CONTINUOUSLY IN THE AIR AND FLY THROUGH OPEN AREAS. TO OPERATE THIS ITEM, PRESS {jump} JUST AFTER SAMUS PEAKS IN A SOMERSAULT JUMP.",
             "THE SPACE JUMP AND SPEED BOOSTER CANNOT BE USED IN WATER UNLESS SAMUS IS USING THE GRAVITY SUIT."]),
        [GameplayMessageId.SpeedBooster] = new("SPEED BOOSTER",
            ["THESE BOOTS ALLOW SAMUS TO RUN AT A SUPER HIGH SPEED AND MAKE HER INVINCIBLE AS SHE RUNS THROUGH ENEMIES.",
             "BLOCKS WITH THE SPEED BOOSTER ICON MELT AWAY WHEN SAMUS RUNS INTO OR OVER THEM AT SUPER SPEED.",
             "THE SPACE JUMP AND SPEED BOOSTER CANNOT BE USED IN WATER UNLESS SAMUS IS USING THE GRAVITY SUIT."],
            "PRESS & HOLD {run} TO RUN.", Cartridge: "PRESS & HOLD THE {run} BUTTON TO RUN."),
    };

    /// <summary>
    /// Gives the words of each item message: <c>&lt;message&gt;_title</c>, <c>&lt;message&gt;_description</c> (its lines
    /// apart), and <c>&lt;message&gt;_controls</c> or <c>&lt;message&gt;_controls_&lt;style&gt;</c> where it is used by a
    /// button. The speed booster's controls with AUTO RUN on (#4290) are <c>speed_booster_controls_auto_run</c>, and the morph
    /// ball's where MORPH has a button, and so down rolls her up nowhere (#5255), <c>morph_ball_controls_morph</c>. The
    /// cartridge's line under the title, where it has one, is <c>&lt;message&gt;_cartridge</c> (#4523, #4787).
    /// </summary>
    private void GiveItemMessageWords()
    {
        foreach ((GameplayMessageId message, ItemWords words) in ItemMessageWords)
        {
            string name = MessageName(message);
            Words(name + "_title", words.Title);
            Words(name + "_description", string.Join('\n', words.Description));
            if (words.Controls.Length > 0)
                Words(name + "_controls", words.Controls);
            foreach ((string style, string controls) in words.Styles ?? new Dictionary<string, string>())
                Words($"{name}_controls_{style}", controls);
            if (words.Cartridge.Length > 0)
                Words(name + "_cartridge", words.Cartridge);
        }

        Words(MessageName(GameplayMessageId.SpeedBooster) + "_controls_auto_run", "RUN.");
        Words(MessageName(GameplayMessageId.MorphBall) + "_controls_morph", "PRESS {morph} TO ROLL INTO A BALL.");
    }
}
