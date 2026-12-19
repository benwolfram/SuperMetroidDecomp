using Engine.Configuration;
using Engine.Actors;
using Engine.Shared;
using Game.Data;
using Game.Settings;

namespace Game;

public partial class Samus
{
    /// <summary>
    /// The charge at the end of her arm cannon as a saw (CHARGE SAW, #4687, the player's ask; not the cartridge's): a
    /// point as wide as the charge's glow where the glow is shown, gone after two updates (one is spent on the update it
    /// is made, before anything meets it), met by no terrain and opening nothing, holding no place among her shots,
    /// striking whatever it overlaps each update it can be struck.
    /// </summary>
    private static readonly ProjectileSettings ChargeSawSettings = new()
    {
        Width = 12,
        Height = 12,
        Motion = ProjectileMoves.Still,
        MeetingTerrain = ProjectileTerrain.PassesThrough,
        MeetingTarget = ProjectileTarget.PassesThroughAndRehits,
        HitsEachUpdate = true,
        MeetsRoomThings = false,
        LastsUpdates = 2,
        HoldsNoPlace = true,
        ViewMargin = -1,
    };

    /// <summary>
    /// While the charge's glow is shown at the end of her arm cannon (<see cref="SamusFlare.GlowShown"/>) and CHARGE SAW
    /// is on, the glow strikes what it touches with her charged spin's hit, the cartridge's pseudo screw attack, which
    /// every enemy takes by its own table: a saw of one update at the glow, made again each update the glow is shown.
    /// Off while play is held to the cartridge's.
    /// </summary>
    private void StrikeWithCharge()
    {
        if (Flare is not { GlowShown: true } || !CartridgePlay.Allows(Room.Session, Room.Session.Configuration.Get<Game.Settings.PlaySettings>().ChargeSaw)
            || Power(HitKinds.ChargedSpin) is not { } spin)
            return;
        Room.Spawn(Projectile.Of(spin.Hit, FlarePoint, PixelVelocity.Zero, ChargeSawSettings, this));
    }
}
