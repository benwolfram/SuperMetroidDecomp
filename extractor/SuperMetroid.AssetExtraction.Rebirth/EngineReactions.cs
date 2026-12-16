using System.Collections.Concurrent;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Samus.Grapple;
using SuperMetroid.Core.Samus.Projectiles;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Turns the old game's table of what each weapon does to an enemy into the Godot game's list of reactions. The old
/// table has an entry for every beam Samus can fire, for a charged shot, for each missile and bomb and for each way
/// her body can strike. A hit in the Godot game carries every kind that is true of it, and the reaction that applies
/// is the one naming the most of them; so the list is found by writing a reaction for every hit Samus can deliver and
/// then taking away every reaction, and every kind in one, that the rest answer for just as the table does.
/// </summary>
internal static partial class EngineReactions
{
    /// <summary>What a hit does: how many halves of its damage are taken, and what else follows.</summary>
    /// <param name="Halves">The damage taken, in halves of the hit's.</param>
    /// <param name="KillingHit">
    /// Where the hit destroys the enemy whatever its health, the damage the hit carries, which it takes as many times over
    /// as it takes to reach the enemy's health; 0 where it does not.
    /// </param>
    /// <param name="Freezes">Whether it freezes the enemy every time.</param>
    /// <param name="FreezesInsteadOfKilling">Whether it freezes the enemy in place of destroying it.</param>
    /// <param name="Unhittable">How many updates the enemy cannot be hit after taking the damage.</param>
    private readonly partial record struct Outcome(
        int Halves, int KillingHit = 0, bool Freezes = false, bool FreezesInsteadOfKilling = false, int Unhittable = 0, bool Passes = false,
        bool Swallows = false, bool Touches = false);

    /// <summary>What a hit with no reaction does in the Godot game: its whole damage and nothing more.</summary>
    private static readonly Outcome Unanswered = new(2);

    private static readonly Outcome Nothing = new(0);

    /// <summary>
    /// What the old game's reaction that does nothing comes to: the hit takes no notice of the enemy, and what
    /// delivered it goes on unspent. A dud is not that: it does nothing to the enemy and spends the shot.
    /// </summary>
    private static readonly Outcome Passed = new(0, Passes: true);

    /// <summary>
    /// What the old game's ignoring reaction comes to for a shot it marks as collided, which is every shot but a plasma
    /// beam: nothing is done to the enemy or shown, and the shot is spent and deleted on its next update.
    /// </summary>
    private static readonly Outcome Swallowed = new(0, Swallows: true);

    /// <summary>
    /// What a shot that does no harm comes to on an enemy whose own reaction to a shot only marks it without an impact:
    /// the enemy is struck, no dud is shown, and the shot is spent but for a plasma beam, which flies on.
    /// </summary>
    private static readonly Outcome Struck = new(0, Touches: true);

    /// <summary>
    /// The damage the grapple beam's hit carries. The old grapple takes no health from anything it touches: it stops
    /// on an enemy, holds it, or destroys it outright. A reaction can only take a share or a multiple of a hit's damage,
    /// so the hit carries the least damage there is, and the enemies it destroys take it as many times over as they have
    /// health; every enemy's reactions answer it, none by its plain damage.
    /// </summary>
    internal const int GrappleHitDamage = 1;

    /// <summary>
    /// The reactions of the enemy the old game defines as <paramref name="definition"/>; a shot that does it no harm
    /// only strikes it where <paramref name="shotsOnlyStrike"/> says its own reaction marks such a shot without an impact.
    /// </summary>
    internal static Dictionary<string, ReactionData> Of(RoomEnemyDefinition definition, bool shotsOnlyStrike = false)
    {
        EnemyVulnerabilities table = definition.Vulnerability;
        // An enemy whose shots are duds, are ignored or pass it by is harmed by none of them whatever its table says.
        // Shots pass the two species whose own reaction lets a shot fly on. One whose reaction is to do nothing marks
        // the shot as collided unless it is a plasma beam: the plasma beam flies on, and any other shot is swallowed.
        bool shotsPass = ReferenceEquals(definition.Shot, SuperMetroid.Core.Enemies.FaceBlocks.FaceBlockReactions.Shot)
            || ReferenceEquals(definition.Shot, SuperMetroid.Core.Enemies.Sparks.SparkReactions.Shot);
        bool shotsIgnored = ReferenceEquals(definition.Shot, EnemyReaction.Ignore);
        bool shotsHarm = !definition.Shot.IsDud && !shotsPass && !shotsIgnored;
        Outcome spared = shotsPass ? Passed : shotsIgnored ? Swallowed : Nothing;
        Outcome sparedPlasma = shotsIgnored ? Passed : spared;
        // A bomb's blast is not taken away by an enemy that ignores it.
        Outcome sparedBlast = shotsIgnored ? Passed : spared;
        bool touchHarms = !ReferenceEquals(definition.Touch, EnemyReaction.Ignore);
        bool powerBombHarms = !ReferenceEquals(definition.PowerBombReaction, EnemyReaction.Ignore);

        var hits = new List<(string[] Kinds, Outcome Outcome)>();
        void Beams(string[] family, EnemyBeamFamilyVulnerability beams)
        {
            (string[] Kinds, EnemyWeaponVulnerability Beam)[] combined =
            [
                ([], beams.Plain), (["wave"], beams.Wave), (["ice"], beams.Ice), (["ice", "wave"], beams.IceWave),
            ];
            foreach ((string[] kinds, EnemyWeaponVulnerability beam) in combined)
            {
                bool ice = kinds.Contains("ice"), plasma = family.Contains("plasma");
                Outcome unharmed = plasma ? sparedPlasma : spared;
                hits.Add((["beam", .. family, .. kinds], shotsHarm ? OfBeam(beam, beam.Multiplier, ice, plasma) : unharmed));
                // A charged shot takes the charged beam's damage, and still freezes as the beam it is does.
                hits.Add((["beam", "charged", .. family, .. kinds], shotsHarm ? OfBeam(beam, table.ChargedBeam.Multiplier, ice, plasma) : unharmed));
            }
        }

        Beams([], table.Power);
        Beams(["spazer"], table.Spazer);
        Beams(["plasma"], table.Plasma);
        hits.Add((["missile"], shotsHarm ? new Outcome(Halves(table.Ordnance.Missile.Multiplier)) : spared));
        hits.Add((["super_missile"], shotsHarm ? new Outcome(Halves(table.Ordnance.SuperMissile.Multiplier)) : spared));
        // The Chainsaw's strike, a glitch beam's that the cartridge takes through the Super Missile's column (#4113).
        hits.Add((["chainsaw"], shotsHarm ? new Outcome(Halves(table.Ordnance.SuperMissile.Multiplier)) : spared));

        // The other glitch beams, Spazer with Plasma alone, the Spacetime Beam (with Ice) and the Murder Beam (with Ice
        // and Wave): the cartridge reads each one's response past the end of the beam rows, the missile's, the bomb's
        // and the Power Bomb's, and takes it as a beam's, freezing, sparing and charged as a beam is, with Plasma's
        // invincibility after (Classic's UnauthoredBeamVulnerability, #3535). Each reaction names all its shot's kinds
        // and the beam's own, so that it is the one taken.
        foreach ((string[] kinds, EnemyWeaponVulnerability column, bool ice) in GlitchBeamColumns(table))
        {
            hits.Add((kinds, shotsHarm ? OfBeam(column, column.Multiplier, ice, plasma: true) : sparedPlasma));
            hits.Add(([.. kinds, "charged"], shotsHarm ? OfBeam(column, table.ChargedBeam.Multiplier, ice, plasma: true) : sparedPlasma));
        }

        // The VAR Beam, Spazer with Plasma alone, destroys whatever its shots harm with one hit, plain or charged, whatever its health
        // (the owner's design, #4624).
        hits.Add((VarBeamKinds, shotsHarm ? new Outcome(0, KillingHit: VarBeamDamage) : sparedPlasma));
        hits.Add(([.. VarBeamKinds, "charged"],
            shotsHarm ? new Outcome(0, KillingHit: VarBeamDamage * SamusProjectileDamageDefinitions.ChargedBeamDamageMultiplier) : sparedPlasma));
        hits.Add((["bomb"], shotsHarm ? new Outcome(Halves(table.Ordnance.Bomb.Multiplier)) : sparedBlast));
        // A power bomb's blast takes no notice of an enemy whose table gives the blast nothing against it: the old
        // game passes such an enemy by before anything of the enemy's is asked, so it shows no dud, and it is not
        // kept taking its turns out of view as an enemy the blast has reached is.
        int powerBomb = powerBombHarms ? Halves(table.Ordnance.PowerBomb.Multiplier) : 0;
        hits.Add((["power_bomb"], powerBomb > 0
            ? new Outcome(powerBomb, Unhittable: EnemyCollisionDefinitions.PowerBombInvincibilityUpdates)
            : Passed));
        hits.Add((["speed_boost"], touchHarms ? new Outcome(Halves(table.Contact.SpeedBooster.Multiplier)) : Passed));
        hits.Add((["shinespark"], touchHarms ? new Outcome(Halves(table.Contact.Shinespark.Multiplier)) : Passed));
        hits.Add((["screw_attack"], touchHarms ? new Outcome(Halves(table.Contact.ScrewAttack.Multiplier)) : Passed));
        hits.Add((["charged_spin"], touchHarms ? new Outcome(Halves(table.Contact.PseudoScrew.Multiplier)) : Passed));

        // The grapple beam destroys some enemies outright, goes on past those that have no reaction to it as if they
        // were not there, and does nothing to the rest but stop on them.
        hits.Add((["grapple"], definition.GrappleResponse.BeamReaction switch
        {
            GrappleEnemyReaction.Kill => new Outcome(0, KillingHit: GrappleHitDamage),
            GrappleEnemyReaction.None => Passed,
            _ => Nothing,
        }));

        if (shotsOnlyStrike)
            hits = [.. hits.Select(hit => hit.Outcome == Nothing && IsShot(hit.Kinds) ? (hit.Kinds, Struck) : hit)];
        string answering = string.Join(';', hits.Select(hit => $"{string.Join(',', hit.Kinds)}={hit.Outcome}"));
        (string[] Kinds, Outcome Outcome)[] reactions = FewestByHits.GetOrAdd(answering, _ => Fewest(hits));

        var written = new Dictionary<string, ReactionData>(StringComparer.Ordinal);
        foreach ((string[] kinds, Outcome outcome) in reactions)
        {
            var reaction = new ReactionData { Kinds = [.. kinds.Order(StringComparer.Ordinal)], Damage = Damage(outcome, definition) };
            if (outcome.Freezes || outcome.FreezesInsteadOfKilling)
            {
                reaction.Status = "frozen";
                reaction.StatusWhen = outcome.Freezes ? StatusWhen.Always : StatusWhen.InsteadOfDying;
                reaction.StatusUpdates = EnemyCollisionDefinitions.FreezeUpdates;
                reaction.StatusUnhittableUpdates = EnemyCollisionDefinitions.FreezeInvincibilityUpdates;
            }

            if (outcome.Unhittable > 0)
                reaction.UnhittableUpdates = outcome.Unhittable;
            if (outcome.Passes)
                reaction.Passes = true;
            if (outcome.Swallows)
                reaction.Swallows = true;
            if (outcome.Touches)
                reaction.Touches = true;
            written.Add(string.Join("_", reaction.Kinds), reaction);
        }

        return written;
    }

    /// <summary>
    /// The fewest reactions found for each list of hits, by the hits and what each comes to: many enemies' tables come
    /// to the same for every hit, and finding the fewest is slow (<see cref="Fewest"/>).
    /// </summary>
    private static readonly ConcurrentDictionary<string, (string[] Kinds, Outcome Outcome)[]> FewestByHits = new(StringComparer.Ordinal);

    /// <summary>
    /// The fewest reactions, each naming the fewest kinds, that answer each of <paramref name="hits"/> as it comes to:
    /// a reaction for every hit, then every reaction, and every kind in one, taken away that the rest answer for.
    /// </summary>
    private static (string[] Kinds, Outcome Outcome)[] Fewest(List<(string[] Kinds, Outcome Outcome)> hits)
    {
        var reactions = hits.Select(hit => (Kinds: hit.Kinds.ToList(), hit.Outcome)).ToList();
        bool AnswersAll() => hits.All(hit => Answer(reactions, hit.Kinds) == hit.Outcome);
        if (!AnswersAll())
            throw new InvalidDataException("A reaction for every hit does not answer every hit as the old table does.");

        bool changed = true;
        while (changed)
        {
            changed = false;
            for (int index = reactions.Count - 1; index >= 0; index--)
            {
                (List<string> Kinds, Outcome Outcome) taken = reactions[index];
                reactions.RemoveAt(index);
                if (AnswersAll())
                {
                    changed = true;
                    continue;
                }

                reactions.Insert(index, taken);
                foreach (string kind in taken.Kinds.ToArray())
                {
                    // A reaction always names a kind: one naming none would answer hits no table speaks of.
                    if (taken.Kinds.Count == 1)
                        break;
                    taken.Kinds.Remove(kind);
                    if (reactions.Count(other => other.Kinds.ToHashSet().SetEquals(taken.Kinds)) == 1 && AnswersAll())
                        changed = true;
                    else
                        taken.Kinds.Add(kind);
                }
            }
        }

        return [.. reactions.Select(reaction => (reaction.Kinds.ToArray(), reaction.Outcome))];
    }

    /// <summary>
    /// What a beam does: one the table says freezes does only that, and any other does its damage, freezes in place of
    /// destroying when it is ice and the table does not forbid it, and leaves the enemy unhittable a while when it is plasma.
    /// </summary>
    /// <summary>
    /// The glitch beams other than the Chainsaw and Spazer with Plasma, by the kinds their shots carry (their own last),
    /// with the column of an enemy's table each reads and whether it carries Ice.
    /// </summary>
    internal static (string[] Kinds, EnemyWeaponVulnerability Column, bool Ice)[] GlitchBeamColumns(EnemyVulnerabilities table) =>
    [
        (["beam", "ice", "spazer", SpacetimeKind], table.Ordnance.Bomb, true),
        (["beam", "wave", "ice", "spazer", "plasma", MurderKind], table.Ordnance.PowerBomb, true),
    ];

    /// <summary>The hit kinds of the glitch beams' own: Spazer with Plasma alone, the Spacetime Beam and the Murder Beam.</summary>
    internal const string VarBeamKind = "var_beam", SpacetimeKind = "spacetime", MurderKind = "murder";

    /// <summary>The kinds Spazer with Plasma's shots carry, its own last.</summary>
    private static readonly string[] VarBeamKinds = ["beam", "spazer", VarBeamKind];

    /// <summary>
    /// The damage Spazer with Plasma's plain shot carries: the shot it stands in for, Spazer's, whose variant it is
    /// written from (EngineAssetWriter's glitch beams).
    /// </summary>
    private static int VarBeamDamage => SamusProjectileDamageDefinitions.UnchargedBeamDamage[SuperMetroid.Core.Progression.SamusBeamCombination.Spazer];

    private static Outcome OfBeam(EnemyWeaponVulnerability beam, WeaponDamageFactor damage, bool ice, bool plasma)
    {
        if (beam.FreezesWithoutDamage)
            return new Outcome(0, Freezes: true);
        int halves = Halves(damage);
        return halves == 0
            ? Nothing
            : new Outcome(halves, FreezesInsteadOfKilling: ice && !beam.PreventsLethalFreeze,
                Unhittable: plasma ? EnemyCollisionDefinitions.PlasmaShotInvincibilityUpdates : 0);
    }

    /// <summary>Whether a hit of <paramref name="kinds"/> is a shot: a beam's, a missile's, a super missile's or the Chainsaw's.</summary>
    private static bool IsShot(string[] kinds) => kinds.Any(kind => kind is "beam" or "missile" or "super_missile" or "chainsaw");

    /// <summary>How many halves of a hit's damage a factor takes.</summary>
    private static int Halves(WeaponDamageFactor factor) => factor.DamageFrom(2);

    /// <summary>
    /// What the Godot game answers a hit of <paramref name="kinds"/> with, of <paramref name="reactions"/>: the first
    /// of those naming the most kinds among those whose kinds the hit all carries.
    /// </summary>
    private static Outcome Answer(List<(List<string> Kinds, Outcome Outcome)> reactions, string[] kinds)
    {
        (List<string> Kinds, Outcome Outcome)? best = null;
        foreach ((List<string> Kinds, Outcome Outcome) reaction in reactions)
        {
            if (!reaction.Kinds.All(kinds.Contains))
                continue;
            if (best is null || reaction.Kinds.Count > best.Value.Kinds.Count)
                best = reaction;
        }

        return best?.Outcome ?? Unanswered;
    }

    /// <summary>The damage of an outcome, as a reaction writes it.</summary>
    private static ReactionDamage Damage(Outcome outcome, RoomEnemyDefinition definition)
    {
        // A killing hit, taken as many times over as it takes to reach the enemy's health, destroys it.
        if (outcome.KillingHit > 0)
            return new(Math.Max(1, (definition.Health + outcome.KillingHit - 1) / outcome.KillingHit), 1);
        return outcome.Halves switch
        {
            0 => new(0, 1),
            1 => new(1, 2),
            2 => ReactionDamage.Full,
            4 => new(2, 1),
            int halves when halves % 2 == 0 => new(halves / 2, 1),
            int halves => throw new InvalidDataException($"The old table takes {halves} halves of a hit's damage, which a reaction cannot say."),
        };
    }
}
