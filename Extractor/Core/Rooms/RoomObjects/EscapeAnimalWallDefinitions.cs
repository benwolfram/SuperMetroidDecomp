using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>The animal-rescue wall of the Zebes escape: where it stands and the blocks its setup and reaction write.</summary>
public static partial class EscapeAnimalWallDefinitions
{
    /// <summary>The block column the room's setup spawns the rescue wall at.</summary>
    public const int WallX = 15;

    /// <summary>The block row the room's setup spawns the rescue wall at.</summary>
    public const int WallY = 10;

    /// <summary>The rescue wall's height in blocks: its origin block and the extension blocks standing down from it (#2432).</summary>
    public const int HeightInBlocks = 3;

    /// <summary>The block behaviour of the rescue wall's shootable origin block, which selects the critters-escape reaction.</summary>
    public static readonly RoomBlockBehavior ReactionBehavior = RoomBlockBehavior.Reacting(ShootableReaction.AnimalEscape);

    /// <summary>The collision type the setup gives the wall's origin block, keeping its artwork.</summary>
    public const RoomCollisionType OriginCollisionType = RoomCollisionType.ShootableBlock;

    /// <summary>The collision type of the blocks below the origin, which extend it.</summary>
    public const RoomCollisionType ExtensionCollisionType = RoomCollisionType.VerticalExtension;
}
