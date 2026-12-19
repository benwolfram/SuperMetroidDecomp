-- What a fight with each of the great bosses takes of the player, by how good at it the difficulty counts on them being, as
-- Map Rando reckons it (boss_requirements.rs of its maprando-logic), with this game's suits and super missiles.
local Supplies = require("randomizer/supplies.luau")
local Settings = require("randomizer/settings.luau")

local Bosses = {}

local ceil, floor, max, min = math.ceil, math.floor, math.max, math.min
local Endless = math.huge

-- Damage no one lives through, past which a fight is not reckoned on.
local Calamity = 10000

local function truncate(value: number): number
	return if value < 0 then ceil(value) else floor(value)
end

-- What a charged shot does with the beams held; 0 without the Charge Beam.
local function charged(holdings): number
	if not holdings:owns("charge_beam") then
		return 0
	end
	local wave, ice = holdings:owns("wave_beam"), holdings:owns("ice_beam")
	local function by(neither: number, iced: number, waved: number, both: number): number
		return if not wave and not ice then neither elseif not wave then iced elseif not ice then waved else both
	end
	local shot = if holdings:owns("plasma_beam") then by(150, 200, 250, 300)
		elseif holdings:owns("spazer") then by(40, 60, 70, 100)
		else by(20, 30, 50, 60)
	return 3 * shot
end

local function takes(s, here, damage: number): boolean
	return damage <= Calamity and Supplies.useEnergy(s, truncate(damage), here.most, here.backwards)
end

-- Shoots as many of what is had at the health as it takes, each doing so much: how many, and the health left.
local function spend(health: number, damage: number, available: number): (number, number)
	local shots = max(0, min(available, ceil(health / damage)))
	return shots, health - shots * damage
end

-- Whether the difficulty counts on the player bearing with a fight of so many seconds.
local function bears(skill, seconds: number, patient: number, veryPatient: number, extremelyPatient: number): boolean
	return (seconds < patient or Settings.knows(skill, "canBePatient")) and (seconds < veryPatient or Settings.knows(skill, "canBeVeryPatient"))
		and (seconds < extremelyPatient or Settings.knows(skill, "canBeExtremelyPatient"))
end

function Bosses.phantoon(s, here): boolean
	local health = 2500
	local skill = here.skill.phantoon
	local rate, shot, time = 0.5 + 0.5 * skill, charged(here.holdings), Endless
	-- Ammunition is not counted: his flames give it back.
	if shot > 0 then
		time = min(time, ceil(health / shot) * 10 / rate)
	end
	if here.most.missiles > 0 then
		time = min(time, ceil(health / 100) * 10 / 3 / rate)
	end
	if here.most.supers > 0 then
		time = min(time, ceil(health / 600) * 30)
	end
	if time == Endless then
		return false
	end
	local perSecond = 10 * (1 - 0.6 * skill) / here.suitFactor - 4 * (0.25 + 0.75 * skill)
	return takes(s, here, max(0, perSecond) * time)
end

function Bosses.draygon(s, here): boolean
	local goops = 1 / 15
	local swoops = goops * 2
	local holdings = here.holdings
	local gravity, morph, plasma = holdings:owns("gravity_suit"), holdings:owns("morph_ball"), holdings:owns("plasma_beam")
	local health, skill = 6000, here.skill.draygon
	local accuracy, firing = 0.5 + 0.5 * skill, 0.5 + 0.5 * skill
	local rate = firing * (if gravity then 1 else 0.5) * (if morph then 1 else 0.7)
	local shot = (if plasma then swoops + goops * 3 else 0.5 * swoops + goops) * rate * charged(holdings) * accuracy

	local farming = 0.1 + 0.2 * skill + 0.7 * skill * skill
	local farmed = farming * (if plasma then (if holdings:owns("wave_beam") then 11 else 10) else 7) * (if gravity then 1 else 0.6)
	local energyRate = if floor(160 / here.suitFactor) >= here.most.energy then 0 else goops * farmed * (5 * 0.02 + 20 * 0.12)
	local missileRate = goops * min(farmed * 2 * 0.44, here.most.missiles)
	local hits = 160 * (goops + swoops) * (if gravity or morph then (1 - skill) ^ 2 * (if gravity and morph then 0.5 else 1) else (1 - 0.9 * skill) ^ 0.5)

	-- Every super missile first.
	local supers = min(health / 300 / accuracy, Supplies.superMissilesAvailable(s, here.most, here.backwards))
	health -= supers * accuracy * 300
	local time = supers / ((5 * goops + swoops) * rate)
	if health > 0 then
		local missiles = (12 * goops + 3 * swoops) * rate
		local net, damage = missiles - missileRate, 100 * missiles * accuracy
		local dead = health / damage
		local spent = if here.most.missiles == 0 then 0 elseif net > 0 then Supplies.missilesAvailable(s, here.most, here.backwards) / net else Endless
		local shooting = min(dead, spent)
		time += shooting
		health -= shooting * damage
		if spent < dead then
			-- On with missiles as they are farmed, or charged shots, whichever does more.
			local after = max(if here.most.missiles > 0 then 100 * missileRate * accuracy else 0, shot)
			if after == 0 then
				return false
			end
			time += health / after
		end
	end
	-- The ammunition is not counted: it is farmed, or picked up after.
	return bears(here.skill, time * firing * accuracy, 150, 240, 360) and takes(s, here, max(0, hits / here.suitFactor - energyRate) * time)
end

function Bosses.ridley(s, here, how): boolean
	local holdings = here.holdings
	local bottom, stuck, morph = how.stuck == "bottom", how.stuck ~= "no", holdings:owns("morph_ball")
	local health, time, skill = 18000, 0, here.skill.ridley
	local accuracy, rate = 0.8 + 0.2 * skill, 0.15 + 0.85 * skill
	local shot, missile, bomb = charged(holdings) * accuracy, 100 * accuracy, 400 * accuracy
	local superTime, chargeTime = (if bottom then 0.34 else 0.5) / rate, (if bottom then 1.1 else 1.4) / rate
	local missileTime, bombTime = (if bottom then 0.17 else 0.34) / rate, (if bottom then 2.65 else 3) / rate
	local shots

	local supers
	supers, health = spend(health, 600 * accuracy, Supplies.superMissilesAvailable(s, here.most, here.backwards))
	time += supers * superTime
	if shot > 0 and shot / chargeTime >= missile / missileTime then
		shots, health = spend(health, shot, Endless)
		time += shots * chargeTime
	end
	local missiles
	missiles, health = spend(health, missile, Supplies.missilesAvailable(s, here.most, here.backwards))
	time += missiles * missileTime
	if shot > 0 and shot / chargeTime >= bomb / bombTime then
		shots, health = spend(health, shot, Endless)
		time += shots * chargeTime
	end
	local bombs = 0
	if morph and how.withPowerBombs then
		bombs, health = spend(health, bomb, Supplies.powerBombsAvailable(s, here.most, here.backwards))
	end
	time += bombs * bombTime
	if shot > 0 then
		shots, health = spend(health, shot, Endless)
		time += shots * chargeTime
	end
	if health > 0 or not Supplies.useSuperMissiles(s, supers, here.most, here.backwards) or not Supplies.useMissiles(s, missiles, here.most, here.backwards)
		or not Supplies.usePowerBombs(s, bombs, here.most, here.backwards)
		or not bears(here.skill, time * rate * accuracy * (if stuck then 1 else 1.15), 120, 180, 360) then
		return false
	end
	local hitRate = if morph then 0.5 - 0.5 * skill elseif holdings:owns("screw_attack") then 1 - skill else 1 - 0.8 * skill
	local damage = (if stuck then 0 else 50) * hitRate * time
	if damage > Calamity then
		return false
	end
	local energy = truncate(damage / here.suitFactor)
	if here.inHeat and not how.gMode then
		energy += truncate((time + 16) * 15)
	end
	return Supplies.useEnergy(s, energy, here.most, here.backwards)
end

function Bosses.botwoon(s, here, second: boolean): boolean
	local holdings = here.holdings
	local health, time, skill = 1500, 0, here.skill.botwoon
	local rate, full = 0.3 + 0.7 * skill, charged(holdings)
	local shot, super, missile = full * (0.25 + 0.65 * skill), 300 * (0.3 + 0.7 * skill), 100 * (0.2 + 0.7 * skill)
	local supers, missiles, shots = 0, 0, 0
	-- While he hits back, what does most at once; once he does not, what costs no ammunition.
	if (second and full > 0) or (not second and full >= 450) then
		shots, health = spend(health, shot, Endless)
		time += shots * 3 / rate
	elseif second then
		missiles, health = spend(health, missile, Supplies.missilesAvailable(s, here.most, here.backwards))
		supers, health = spend(health, super, Supplies.superMissilesAvailable(s, here.most, here.backwards))
	else
		supers, health = spend(health, super, Supplies.superMissilesAvailable(s, here.most, here.backwards))
		missiles, health = spend(health, missile, Supplies.missilesAvailable(s, here.most, here.backwards))
		time += (supers * 2 + missiles) / rate
		if full > 0 then
			shots, health = spend(health, shot, Endless)
			time += shots * 3 / rate
		end
	end
	if health > 0 or not Supplies.useSuperMissiles(s, supers, here.most, here.backwards) or not Supplies.useMissiles(s, missiles, here.most, here.backwards) then
		return false
	end
	if second then
		return true
	end
	local morph, gravity = holdings:owns("morph_ball"), holdings:owns("gravity_suit")
	local worst, best
	if not morph and not gravity then
		worst, best = 1, 0.25
	elseif not morph then
		worst, best = 0.8, 0.2
	elseif not gravity then
		worst, best = 0.7, 0.125
	else
		worst, best = 0.5, 0
	end
	local hits = floor(0.1 * (worst * (1 - skill) + best * skill) * time + 0.5)
	return takes(s, here, hits * 96 / here.suitFactor)
end

-- Mother Brain on her feet, her rainbow beam with it; a super missile does no more to her than on the cartridge.
function Bosses.motherBrain(s, here): boolean
	local health, time, skill = 18000, 0, here.skill.motherBrain
	local accuracy, rate = 0.75 + 0.25 * skill, 0.6 + 0.4 * skill
	local full = charged(here.holdings)
	local shot = full * accuracy
	local supers, missiles, shots
	supers, health = spend(health, 300 * accuracy, Supplies.superMissilesAvailable(s, here.most, here.backwards))
	time += supers * 0.35 / rate
	if full >= 500 then
		shots, health = spend(health, shot, Endless)
		time += shots * 1.1 / rate
	end
	missiles, health = spend(health, 100 * accuracy, Supplies.missilesAvailable(s, here.most, here.backwards))
	time += missiles * 0.17 / rate
	if full > 0 then
		shots, health = spend(health, shot, Endless)
		time += shots * 1.1 / rate
	end
	if health > 0 or not Supplies.useSuperMissiles(s, supers, here.most, here.backwards) or not Supplies.useMissiles(s, missiles, here.most, here.backwards)
		or (time >= 180 and not Settings.knows(here.skill, "canBeVeryPatient")) then
		return false
	end
	local damage = 20 * (1 - skill) * time
	-- Her beam takes 300 of one in the Varia Suit and 600 of any other, who must have the tanks to live through it.
	local varia = here.holdings:owns("varia_suit")
	return damage <= Calamity and here.most.energy >= (if varia then 151 else 301)
		and Supplies.useEnergy(s, truncate(damage / here.suitFactor) + (if varia then 300 else 600), here.most, here.backwards)
end

return Bosses
