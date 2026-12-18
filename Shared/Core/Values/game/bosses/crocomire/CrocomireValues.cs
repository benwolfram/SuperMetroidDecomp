namespace Rebirth.Values;

/// <summary>What the data file of a crocomire gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class CrocomireValues : EnemyValues
{
    /// <summary>How near across Samus must come, in pixels, to wake it.</summary>
    public int WakeDistance { get; set; } = 224;

    /// <summary>How far across the room, in pixels, it charges the spike wall from.</summary>
    public int SpikeWallChargeX { get; set; } = 768;

    /// <summary>How far across the room the bridge begins to crumble under it, in pixels.</summary>
    public int BridgeApproachX { get; set; } = 1536;

    /// <summary>How far across the room the bridge gives way under it, in pixels.</summary>
    public int BridgeCollapseX { get; set; } = 1600;

    /// <summary>How far down the room it sinks to in the acid, and rises back to, in pixels.</summary>
    public int SunkenY { get; set; } = 280;

    /// <summary>How far down the room it rises to out of the acid, in pixels.</summary>
    public int RisenY { get; set; } = 218;

    /// <summary>How many updates it rests under the acid between heaves.</summary>
    public int SubmergedPause { get; set; } = 49;

    /// <summary>How many updates each of its two meltings takes.</summary>
    public int MeltUpdates { get; set; } = 54;

    /// <summary>How many updates apart the acid is heard burning it.</summary>
    public int AcidSoundUpdates { get; set; } = 32;

    /// <summary>How many updates apart the acid smokes about it while it sinks, rises and melts.</summary>
    public int AcidSmokeUpdates { get; set; } = 6;

    /// <summary>How far below the acid's surface its smoke starts before its rise, in pixels.</summary>
    public int AcidSmokeDepth { get; set; } = 16;

    /// <summary>How far across the room Samus must have come back, in pixels, for its skeleton to break out.</summary>
    public int WallApproachX { get; set; } = 640;

    /// <summary>
    /// How far above and below its middle it is solid to Samus once the bridge has given way under it, in pixels.
    /// </summary>
    public int SinkingHalfHeight { get; set; } = 16;

    /// <summary>How many updates it flashes as Samus's grapple takes hold of it.</summary>
    public int LatchedFlashUpdates { get; set; } = 4;

    /// <summary>
    /// How many updates the wall shows its spikes after it has rumbled, before the skeleton breaks through.
    /// </summary>
    public int SpikedWallUpdates { get; set; } = 129;

    /// <summary>How many updates its skeleton waits, broken out, before it falls.</summary>
    public int FallDelay { get; set; } = 80;

    /// <summary>How many things it drops when its skeleton falls apart.</summary>
    public int DeathDrops { get; set; } = 16;

    /// <summary>How many pixels from the view's left edge its fight keeps Samus while she faces right.</summary>
    public int SamusInViewFacingRight { get; set; } = 64;

    /// <summary>How many pixels from the view's left edge its fight keeps Samus while she faces left.</summary>
    public int SamusInViewFacingLeft { get; set; } = 80;

    /// <summary>
    /// How many pixels from the view's left edge its skeleton's break-out keeps Samus, whichever way she faces.
    /// </summary>
    public int SamusInViewAtBreakOut { get; set; } = 224;

    /// <summary>How far past the left of the view its near edge may be for a step back to move it, in pixels.</summary>
    public int StepBackScreenReach { get; set; } = 260;

    /// <summary>
    /// How far past the left of the view its near edge may be for a shot in the mouth to count for what it is, in
    /// pixels.
    /// </summary>
    public int MouthShotScreenReach { get; set; } = 256;

    /// <summary>How many updates a shot in the mouth holds it as it is.</summary>
    public int MouthShotHold { get; set; } = 8;

    /// <summary>How many updates a shot in the mouth makes it flash.</summary>
    public int MouthShotFlash { get; set; } = 14;

    /// <summary>How many updates a power bomb makes it flash.</summary>
    public int PowerBombFlash { get; set; } = 4;

    /// <summary>How many steps back a charged beam in the mouth drives it.</summary>
    public int ChargedBeamSteps { get; set; } = 2;

    /// <summary>How many steps back a missile in the mouth drives it.</summary>
    public int MissileSteps { get; set; } = 1;

    /// <summary>How many steps back a super missile in the mouth drives it.</summary>
    public int SuperMissileSteps { get; set; } = 3;

    /// <summary>How many steps a power bomb sets it charging.</summary>
    public int PowerBombSteps { get; set; } = 3;

    /// <summary>How far a claw's touch knocks Samus back, in pixels; left, when less than nothing.</summary>
    public int ClawPush { get; set; } = -4;

    /// <summary>How far right of its place its tongue is, in pixels.</summary>
    public int TongueAcross { get; set; } = 23;

    /// <summary>The effect of a cloud of dust, by the data file of its timeline.</summary>
    public string DustEffect { get; set; } = "";

    /// <summary>The effect of the smoke the acid raises about it.</summary>
    public string AcidSmokeEffect { get; set; } = "";

    /// <summary>The effect of a shot bursting harmlessly on it.</summary>
    public string DudEffect { get; set; } = "";

    /// <summary>The effect of a super missile bursting harmlessly on it.</summary>
    public string BigDudEffect { get; set; } = "";

    /// <summary>The sound of it spitting fire, by name.</summary>
    public string SpitSound { get; set; } = "";

    /// <summary>The sound of its step shaking the room.</summary>
    public string ShakeSound { get; set; } = "";

    /// <summary>The sound of the bridge giving way.</summary>
    public string BridgeSound { get; set; } = "";

    /// <summary>The sound of the acid burning it.</summary>
    public string AcidSound { get; set; } = "";

    /// <summary>The sound of the wall rumbling before its skeleton breaks out.</summary>
    public string RumbleSound { get; set; } = "";

    /// <summary>The sound of a big explosion.</summary>
    public string ExplosionSound { get; set; } = "";

    /// <summary>The sound of the wall crumbling as its skeleton breaks through.</summary>
    public string CrumbleSound { get; set; } = "";

    /// <summary>The sound of the spike wall breaking apart.</summary>
    public string WallBreakSound { get; set; } = "";

    /// <summary>
    /// The terrain patch that walls Samus in behind the fallen bridge until its skeleton is carried off.
    /// </summary>
    public string BridgeWallPatch { get; set; } = "";

    /// <summary>The terrain patch that walls Samus in before the hidden wall until its skeleton lies dead.</summary>
    public string SkeletonWallPatch { get; set; } = "";

    /// <summary>
    /// The terrain patch of the spike wall as the skeleton breaks through it: the way it came by opened, the way on
    /// still shut.
    /// </summary>
    public string SpikeWallBreakingPatch { get; set; } = "";

    /// <summary>
    /// The terrain patch of the blocks beyond the bridge that the skeleton's breaking through clears.
    /// </summary>
    public string BreakThroughPatch { get; set; } = "";
    /// <summary>The poses of its colliders, each by its name.</summary>
    public Dictionary<string, CrocomirePoseData> Poses { get; set; } = [];

    /// <summary>Its volley of spit.</summary>
    public CrocomireVolleyData Volley { get; set; } = new();

    /// <summary>Where its spit leaves it.</summary>
    public CrocomireSpitData Spit { get; set; } = new();

    /// <summary>Its rumbles.</summary>
    public List<CrocomireRumbleData> Rumbles { get; set; } = [];

    /// <summary>What it does in the acid, each step a word and its numbers, parted by colons; it begins with a sink.</summary>
    public List<string> AcidScript { get; set; } = [];

    /// <summary>The looks of its rows melting, by its body.</summary>
    public Dictionary<string, List<CrocomireMeltLookData>> MeltLooks { get; set; } = [];

    /// <summary>The fragments of the bridge it breaks.</summary>
    public CrocomireFragmentsData BridgeFragments { get; set; } = new();

    /// <summary>The pieces of the spike wall it breaks.</summary>
    public CrocomireSpikePiecesData SpikePieces { get; set; } = new();

    /// <summary>The screens of its rooms.</summary>
    public CrocomireScreensData Screens { get; set; } = new();
}
