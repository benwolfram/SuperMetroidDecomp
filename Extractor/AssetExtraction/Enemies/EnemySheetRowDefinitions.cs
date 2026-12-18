using SuperMetroid.Core.Enemies;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>
/// The sprite palette rows the extractor colours enemy sheets and their shades in (#1512): where a room load leaves the
/// shared colours, and which enemies' initialization draws them in another enemy's or a shared row than their graphics
/// set's. Gameplay names none of them.
/// </summary>
internal static partial class EnemySheetRowDefinitions
{
    /// <summary>The row of the common sprite colours a room load fills, which a hit flash shows.</summary>
    internal const int Common = 0;

    /// <summary>The row of the enemy projectiles' colours a room load fills, which an enemy its set does not load draws in.</summary>
    internal const int EnemyProjectiles = 5;

    /// <summary>The row Samus's beam colours fill, which a frozen enemy shows.</summary>
    internal const int Beams = 6;

    /// <summary>The row Mother Brain's brain's initialization selects, which her colour loads write as her brain's.</summary>
    internal const int MotherBrainBrain = 1;

    /// <summary>
    /// The row the Baby Metroid's and the Zebetites' initializations select, which Mother Brain's phase-two load writes as her
    /// attack's.
    /// </summary>
    internal const int MotherBrainAttack = 2;

    /// <summary>The row the Baby's cutscene initialization selects, which Mother Brain's encounter writes as the Baby's.</summary>
    internal const int MotherBrainBaby = 7;

    /// <summary>The row Ridley's initialization selects for his draws, in Ceres and in Norfair, which his encounter writes.</summary>
    internal const int Ridley = 7;

    /// <summary>The row Draygon's initializations select for his body, tail and arms ($A5:8687, $A5:C599, $A5:C5AD).</summary>
    internal const int Draygon = 7;

    /// <summary>The row the gunship's initializations select for its top and bottom ($A2:A644, $A2:A6D2).</summary>
    internal const int Gunship = 7;

    /// <summary>The row Crocomire's tongue's initialization selects ($A4:F67A).</summary>
    internal const int CrocomireTongue = 7;

    /// <summary>The row Rinka's initialization selects ($A2:B602).</summary>
    internal const int Rinka = 2;

    /// <summary>The row the Ninja Space Pirates' initialization loads the gold wall Pirate's colours into.</summary>
    internal const int NinjaGoldWall = 7;

    /// <summary>The row the doors of Ceres show their colours in once active, and the escape's falling tiles show.</summary>
    internal const int CeresDoorActive = 7;

    /// <summary>
    /// The row every Ceres door's and wall's initialization selects first ($A6:F6DA), the one the Ceres sets load the
    /// door header's colours into; the door of Ridley's room keeps it until the escape (#1989).
    /// </summary>
    internal const int CeresDoorInactive = 2;

    /// <summary>The row the Baby Metroid's encounter installs the drained corpses' colours in.</summary>
    internal const int DrainedCorpses = 7;

    /// <summary>The rows the Tourian statue scene's initialization installs its statue and base decoration colours in.</summary>
    internal const int TourianStatueBody = 2;

    /// <summary>The row of the Tourian statue scene's base decoration colours, whose colours nine to twelve are the eyes.</summary>
    internal const int TourianStatueBase = 7;

    /// <summary>The row Ridley's statue's colours lie in.</summary>
    internal const int TourianStatueRidley = 1;

    /// <summary>The first of the two rows the Chozo statues and the n00b tube's cracks install their 32 colours in.</summary>
    internal const int ChozoAndTubeFirst = 1;

    /// <summary>The colour within its row a dead Sidehopper's drain starts at; colour zero stays transparent.</summary>
    internal const int SidehopperDrainFirstColour = 1;

    /// <summary>The colour within its row the face block's and the Work Robot's glows start at.</summary>
    internal const int GlowFirstColour = 9;

    /// <summary>
    /// The row each enemy's palette holds when it spawns the objects its own sheet holds, where that is not the row it draws
    /// in (#2657): Crocomire's death clears his palette before it spawns the spike wall's pieces with his graphics
    /// ($A4:9995), the only objects his sheet holds, so they show the rows their parts name, the wall's and the wall spikes'.
    /// </summary>
    internal static IReadOnlyDictionary<EnemyDefinitionId, int> SpawnRows { get; } = new Dictionary<EnemyDefinitionId, int>
    {
        [EnemyDefinitionId.Crocomire] = Common,
    };

    /// <summary>
    /// The enemy whose row each enemy that copies one draws in: a Baby Turtle its Mama's, Ki-Hunter wings their body's, an
    /// Evir's projectile its Evir's, Phantoon's eye, tentacles and mouth her body's, and Kraid's arm, lints, foot and
    /// fingernails Kraid's, whose row their initializations copy ($A7:AB43 to $A7:ABF8, $A7:BCF2).
    /// </summary>
    internal static IReadOnlyDictionary<EnemyDefinitionId, EnemyDefinitionId> DrawsInRowOf { get; } = new Dictionary<EnemyDefinitionId, EnemyDefinitionId>
    {
        [EnemyDefinitionId.KraidArm] = EnemyDefinitionId.Kraid,
        [EnemyDefinitionId.KraidLintTop] = EnemyDefinitionId.Kraid,
        [EnemyDefinitionId.KraidLintMiddle] = EnemyDefinitionId.Kraid,
        [EnemyDefinitionId.KraidLintBottom] = EnemyDefinitionId.Kraid,
        [EnemyDefinitionId.KraidFoot] = EnemyDefinitionId.Kraid,
        [EnemyDefinitionId.KraidFirstNail] = EnemyDefinitionId.Kraid,
        [EnemyDefinitionId.KraidSecondNail] = EnemyDefinitionId.Kraid,
        [EnemyDefinitionId.BabyTurtle] = EnemyDefinitionId.MamaTurtle,
        [EnemyDefinitionId.KihunterGreenWings] = EnemyDefinitionId.KihunterGreen,
        [EnemyDefinitionId.KihunterYellowWings] = EnemyDefinitionId.KihunterYellow,
        [EnemyDefinitionId.KihunterRedWings] = EnemyDefinitionId.KihunterRed,
        [EnemyDefinitionId.EvirProjectile] = EnemyDefinitionId.Evir,
        [EnemyDefinitionId.PhantoonEye] = EnemyDefinitionId.PhantoonBody,
        [EnemyDefinitionId.PhantoonTentacles] = EnemyDefinitionId.PhantoonBody,
        [EnemyDefinitionId.PhantoonMouth] = EnemyDefinitionId.PhantoonBody,
    };

    /// <summary>
    /// The shared row each enemy whose initialization selects one draws in for its whole life: the Tourian statues', the
    /// Chozo statues', the Torizos', Mother Brain's body's and the escape Etecoons' common colours (each initialization
    /// clears the enemy's palette bits, so its parts show the rows their own bits name), Mother Brain's brain's row, the
    /// Baby Metroid's and the Zebetites' row, the Baby's cutscene row, Ridley's own row (his breakup's fragments too,
    /// whose initialization writes it: $A6:C6A5), Ceres's steam in the enemy projectiles' colours, Ceres's doors and walls
    /// in the row their shared header's colours load into, Draygon's body, tail
    /// and arms in his row (his eye keeps the row its spawn gives it), the gunship's top and bottom, Crocomire's tongue
    /// and Rinka in the rows their initializations select.
    /// </summary>
    internal static IReadOnlyDictionary<EnemyDefinitionId, int> FixedRows { get; } = new Dictionary<EnemyDefinitionId, int>
    {
        [EnemyDefinitionId.DraygonBody] = Draygon,
        [EnemyDefinitionId.DraygonTail] = Draygon,
        [EnemyDefinitionId.DraygonArms] = Draygon,
        [EnemyDefinitionId.ShipTop] = Gunship,
        [EnemyDefinitionId.ShipBottomEntrance] = Gunship,
        [EnemyDefinitionId.CrocomireTongue] = CrocomireTongue,
        [EnemyDefinitionId.Rinka] = Rinka,
        [EnemyDefinitionId.TourianStatue] = Common,
        [EnemyDefinitionId.Chozo] = Common,
        [EnemyDefinitionId.BombTorizo] = Common,
        [EnemyDefinitionId.GoldenTorizo] = Common,
        [EnemyDefinitionId.MotherBrainBody] = Common,
        [EnemyDefinitionId.MotherBrainHead] = MotherBrainBrain,
        [EnemyDefinitionId.BabyMetroid] = MotherBrainAttack,
        [EnemyDefinitionId.Zebetite] = MotherBrainAttack,
        [EnemyDefinitionId.BabyMetroidCutscene] = MotherBrainBaby,
        [EnemyDefinitionId.EtecoonEscape] = Common,
        [EnemyDefinitionId.RidleyCeres] = Ridley,
        [EnemyDefinitionId.Ridley] = Ridley,
        [EnemyDefinitionId.RidleyBreakupPiece] = Ridley,
        [EnemyDefinitionId.SteamVent] = EnemyProjectiles,
        [EnemyDefinitionId.CeresDoor] = CeresDoorInactive,
        [EnemyDefinitionId.CeresRidleyRoomDoor] = CeresDoorInactive,
        [EnemyDefinitionId.CeresElevatorDoor] = CeresDoorInactive,
        [EnemyDefinitionId.CeresElevatorRoomWall] = CeresDoorInactive,
        [EnemyDefinitionId.CeresGetawayChamberWall] = CeresDoorInactive,
    };
}
