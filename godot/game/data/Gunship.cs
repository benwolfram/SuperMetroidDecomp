namespace Game.Data;

/// <summary>
/// Samus's gunship at the Landing Site, as a place a game is in: where a game saved in it resumes, where the save made
/// at the end resumes, and where a randomizer game begins (#4925).
/// </summary>
[NotForMods("The room and the way in are named as any room's are, in its own file.")]
public static class Gunship
{
    /// <summary>The room the gunship stands in.</summary>
    public const string Room = "rooms/crateria/landing_site.room";

    /// <summary>The entry point of a game in the gunship: Samus comes up out of it.</summary>
    public const string EntryPoint = "AtGunship";

    /// <summary>The entry point of the landing on Zebes from Ceres, where the game saved by itself as Ceres is left is taken up.</summary>
    public const string LandingEntryPoint = "AtZebesArrival";
}
