using SuperMetroid.Core;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.AssetExtraction.Progression;

/// <summary>
/// The numbers each area's load-station list gives its load stations, which the cartridge's save image keeps a checkpoint
/// and the used-station table by, which schemas before nine of the game's own save listed them by, and which room data
/// names a save station's load station with. The extractor, the save-image codec and the legacy save upgrade number stations
/// here; the game and its save name stations and never see the number.
/// </summary>
public static partial class LoadStationNumberCodec
{
    /// <summary>Each load station's number in its area's station list.</summary>
    internal static readonly Dictionary<LoadStation, int> Numbers = new()
    {
        [LoadStationDefinitions.Gunship] = 0,
        [LoadStationDefinitions.CrateriaSave] = 1,
        [LoadStationDefinitions.ForgottenHighwayElevator] = 8,
        [LoadStationDefinitions.RedBrinstarElevator] = 9,
        [LoadStationDefinitions.BlueBrinstarElevator] = 10,
        [LoadStationDefinitions.GreenBrinstarElevator] = 11,
        [LoadStationDefinitions.StatuesElevator] = 12,
        [LoadStationDefinitions.ZebesArrival] = 18,
        [LoadStationDefinitions.BigPinkSave] = 0,
        [LoadStationDefinitions.GreenBrinstarSave] = 1,
        [LoadStationDefinitions.EtecoonSave] = 2,
        [LoadStationDefinitions.WarehouseSave] = 3,
        [LoadStationDefinitions.RedBrinstarSave] = 4,
        [LoadStationDefinitions.GreenBrinstarMainShaftElevator] = 8,
        [LoadStationDefinitions.MorphBallElevator] = 9,
        [LoadStationDefinitions.CaterpillarElevator] = 10,
        [LoadStationDefinitions.WarehouseEntranceElevator] = 11,
        [LoadStationDefinitions.PostCrocomireSave] = 0,
        [LoadStationDefinitions.BubbleMountainSave] = 1,
        [LoadStationDefinitions.FrogSave] = 2,
        [LoadStationDefinitions.CrocomireSave] = 3,
        [LoadStationDefinitions.LowerNorfairElevatorSave] = 4,
        [LoadStationDefinitions.LowerNorfairSave] = 5,
        [LoadStationDefinitions.BusinessCenterElevator] = 8,
        [LoadStationDefinitions.LowerNorfairElevator] = 9,
        [LoadStationDefinitions.MainHallElevator] = 10,
        [LoadStationDefinitions.WreckedShipSave] = 0,
        [LoadStationDefinitions.GlassTunnelSave] = 0,
        [LoadStationDefinitions.ForgottenHighwaySave] = 1,
        [LoadStationDefinitions.AqueductSave] = 2,
        [LoadStationDefinitions.DraygonSave] = 3,
        [LoadStationDefinitions.MaridiaElevator] = 8,
        [LoadStationDefinitions.MotherBrainSave] = 0,
        [LoadStationDefinitions.UpperTourianSave] = 1,
        [LoadStationDefinitions.TourianFirstElevator] = 8,
        [LoadStationDefinitions.CeresElevator] = 0,
    };

    /// <summary>The station numbered <paramref name="number"/> in <paramref name="area"/>'s station list, or null when the list numbers none.</summary>
    public static LoadStation? Find(AreaId area, int number) =>
        LoadStationDefinitions.All.SingleOrDefault(station => station.Area == area && Numbers[station] == number);
}
