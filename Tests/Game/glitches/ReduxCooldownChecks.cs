using Engine.Configuration;
using Engine.Actors;
using Engine.Tests;
using Game.Data;
using Game.Settings;

namespace Game.Tests.Glitches;

/// <summary>
/// Super Metroid Redux's cooldowns (#4819) as an option of the project's mod <c>redux</c> (#4859), WEAPON COOLDOWN: its
/// waits after her beams' and missiles' shots, given in her weapons' data, and the weapon's own where Redux writes none.
/// </summary>
public sealed class ReduxCooldownChecks
{
    /// <summary>The project's mod of Super Metroid Redux, with its weapon cooldown on and its other options off.</summary>
    private static readonly ProjectMod Cooldown = new("redux", "weapon_cooldown");

    /// <summary>
    /// Redux's waits by her beams switched on: ten without spazer or plasma, eleven with spazer, twelve with plasma,
    /// pressed or held; spazer and plasma together, the Hyper Beam and a charged shot keep the cartridge's.
    /// </summary>
    [Check]
    public void ReduxsBeamWaitsGoByHerBeams()
    {
        using var play = ReduxPhysicsChecks.Play("redux_beam_waits", Cooldown);
        Samus samus = play.Samus;
        Inventory inventory = samus.Inventory;
        WeaponStats beam = samus.Weapons.Named(Arsenal.Beam);
        string Waits() => $"{beam.CooldownFor(inventory, charged: false)}/{beam.HeldCooldownFor(inventory)}";

        Expect.Equal("10/10", Waits(), "the power beam");
        inventory.Grant(Equipment.ChargeBeam);
        Expect.Equal("10/10", Waits(), "the charge beam alone");
        Expect.Equal(30, beam.CooldownFor(inventory, charged: true), "a charged shot");
        foreach (string equipment in new[] { Equipment.WaveBeam, Equipment.IceBeam, Equipment.Spazer, Equipment.PlasmaBeam, Equipment.HyperBeam })
        {
            inventory.Grant(equipment);
            inventory.Switch(equipment, on: false);
        }

        inventory.Switch(Equipment.WaveBeam, on: true);
        inventory.Switch(Equipment.IceBeam, on: true);
        Expect.Equal("10/10", Waits(), "wave and ice");
        inventory.Switch(Equipment.Spazer, on: true);
        Expect.Equal("11/11", Waits(), "wave, ice and spazer");
        inventory.Switch(Equipment.Spazer, on: false);
        inventory.Switch(Equipment.PlasmaBeam, on: true);
        Expect.Equal("12/12", Waits(), "wave, ice and plasma");
        inventory.Switch(Equipment.Spazer, on: true);
        Expect.Equal("15/25", Waits(), "spazer and plasma together");
        inventory.Switch(Equipment.Spazer, on: false);
        inventory.Switch(Equipment.IceBeam, on: false);
        inventory.Switch(Equipment.HyperBeam, on: true);
        Expect.Equal("21/21", Waits(), "the Hyper Beam");
    }

    /// <summary>Redux's missiles wait eight updates and its Super Missiles ten; the bombs keep their own.</summary>
    [Check]
    public void ReduxsMissileWaitsAreThePatchs()
    {
        using var play = ReduxPhysicsChecks.Play("redux_missile_waits", Cooldown);
        Samus samus = play.Samus;
        Expect.Equal(8, samus.Weapons.Named(Arsenal.Missile).CooldownFor(samus.Inventory, charged: false));
        Expect.Equal(10, samus.Weapons.Named(Arsenal.SuperMissile).CooldownFor(samus.Inventory, charged: false));
        string bombFile = samus.Values.WeaponFiles.Values.Single(file => WeaponStats.Read(Engine.Content.ContentLibrary.ForProject(), file).Name == Arsenal.Bomb);
        Expect.Equal(WeaponStats.Read(Engine.Content.ContentLibrary.ForProject(), bombFile).CooldownFor(samus.Inventory, charged: false),
            samus.Weapons.Named(Arsenal.Bomb).CooldownFor(samus.Inventory, charged: false), "the bomb's wait is the game's own");
    }

    /// <summary>
    /// Her waits are Redux's only with the option on and TAS SYNC off, and the cartridge's otherwise; switched during play,
    /// on the mod's page, they hold from the next update.
    /// </summary>
    [Check]
    public void HerWaitsAreReduxsWithTheOptionOn()
    {
        using var play = ReduxPhysicsChecks.Play("redux_waits_option", Cooldown);
        Samus samus = play.Samus;
        string Waits()
        {
            WeaponStats beam = samus.Weapons.Named(Arsenal.Beam), missile = samus.Weapons.Named(Arsenal.Missile);
            return $"{beam.CooldownFor(samus.Inventory, charged: false)} {beam.HeldCooldownFor(samus.Inventory)} {missile.CooldownFor(samus.Inventory, charged: false)}";
        }

        Expect.Equal("10 10 8", Waits(), "the option on");
        play.Session.Mods.SwitchOption("redux", "weapon_cooldown", on: false);
        ShownSettings.Apply(play.Session);
        play.Step();
        Expect.Equal("15 25 10", Waits(), "the option switched off");
        play.Session.Mods.SwitchOption("redux", "weapon_cooldown", on: true);
        ShownSettings.Apply(play.Session);
        play.Step();
        Expect.Equal("10 10 8", Waits(), "the option switched on again");
        play.Session.Configuration.Update<PlaySettings>(group => group with { TasSync = true });
        ShownSettings.Apply(play.Session);
        play.Step();
        Expect.Equal("15 25 10", Waits(), "TAS SYNC");
    }
}
