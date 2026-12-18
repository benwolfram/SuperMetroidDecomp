namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>The Maridia elevatube's draw (#2034): its one solid block and its extracted picture (#1557).</summary>
internal static partial class MaridiaElevatubeObjectDraws
{
    /// <summary>The elevatube's block, pictured by its extracted frame.</summary>
    internal static RoomObjectDrawFamily<MaridiaElevatubeObjectDefinitions.Draw> Family { get; } =
        new RoomObjectDrawFamily<MaridiaElevatubeObjectDefinitions.Draw>("Maridia elevatube",
            _ => MaridiaElevatubeObjectDefinitions.Shape);
}
