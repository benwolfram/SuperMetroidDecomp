-- What a way through a room, or leaving a room by a door, requires and takes, as the randomizer's logic writes it
-- (randomizer/logic.json), judged as Map Rando judges its own (apply_requirement of its traverse.rs).
--
-- A word: "free", "never", an item of equipment ("item:morph_ball"), a technique ("tech:canWallJump"), a strat the
-- difficulty allows by name ("notable:Room|Strat"), a flag of the world raised ("flag:f_DefeatedKraid"), an obstacle of
-- the room cleared or not ("obstacle:A", "!obstacle:A"), a door of the room opened, by its node ("door:2"), the room left
-- by one and come into again ("reset:2"), or a fight with a boss ("fight:draygon").
--
-- Or an object of one key. Every one of a list in its order ("and"), or any of one ("or"). Of a thing, by its name and so
-- much: room to carry it ("capacity"), having it ("available"), lacking no more ("missing"), spending it ("use"), being
-- run down to it ("drain"), being filled up to it ("refill"). Updates in heat ("heat", "heat_without_gravity",
-- "heat_without_suits", and "heat_plain", as long at any difficulty), lava ("lava", "lava_without_gravity"), acid ("acid",
-- "acid_without_gravity") and a Metroid's grip ("metroids"), and in heat or lava among enemies whose drops give energy
-- ("heat_with_drops", "lava_with_drops"). Damage before any suit's share ("damage"). So many enemies of so much health shot,
-- with what a missile, a super missile and a power bomb take of it ("shoot"). The fight with Ridley ("ridley": with power
-- bombs, in G-mode, where he is stuck). The reserves run into ("reserve_trigger": least, most, how hot). Tiles run to
-- charge a shinespark ("shine_charge"), to run at full speed ("blue_speed") and to roll at it ("speed_ball"), each with
-- whether it is in heat; the updates a charge is held ("shine_frames"); those of a spark and how many of them may be cut
-- short ("shinespark"). Updates of a round of farming ("cycle", "cycle_plain").
--
-- Each requirement is a table of its kind's: pay(self, supplies, here), whether the player "here" meets it with the
-- supplies, which are left with what it takes taken; through(self, ways, here), the ways that come through it, the best
-- of them; knowing(self, known), it with what is known settled.
--
-- "here", the situation it is judged in: holdings, most (what can be carried), flags and opened (sets), skill, room (nil
-- where what is asked is of no room), world, backwards, and inHeat and suitFactor of the suits held.
local Supplies = require("randomizer/supplies.luau")
local Settings = require("randomizer/settings.luau")

local Requirements = {}

local ceil, floor, max, min = math.ceil, math.floor, math.max, math.min
local knows, allows = Settings.knows, Settings.allows

-- The energy so many updates take at so much each, the difficulty's share counted.
function Requirements.energy(here, updates: number, each: number): number
	return ceil(updates * here.skill.energyShare * each)
end
local energyOf = Requirements.energy

-- The situation a requirement is judged in.
function Requirements.situation(holdings, most, flags, opened, skill, world, backwards: boolean)
	local varia, gravity = holdings:owns("varia_suit"), holdings:owns("gravity_suit")
	return {
		holdings = holdings, most = most, flags = flags, opened = opened, skill = skill, room = nil, world = world, backwards = backwards,
		-- Whether heat hurts them, whom neither suit protects; by how much the suits worn lessen most damage, as on the
		-- cartridge: to a quarter in the Gravity Suit, to half in the Varia Suit.
		inHeat = not varia and not gravity, suitFactor = if gravity then 4 elseif varia then 2 else 1,
	}
end

-- The same situation, with one thing of it otherwise.
function Requirements.with(here, key: string, value)
	local copy = table.clone(here)
	copy[key] = value
	return copy
end

-- What every kind has: pay each way in turn, and know nothing beforehand.
local Base = {}
Base.__index = Base

function Base:through(ways, here)
	local through = Supplies.ways()
	for at = 1, ways.count do
		local supplies = Supplies.copy(Supplies.way(ways, at))
		if self:pay(supplies, here) then
			Supplies.add(through, supplies, here.most, here.backwards)
		end
	end
	return through
end

function Base:knowing(_known)
	return self
end

local function kind(name: string)
	local made = setmetatable({}, Base)
	made.__index = made
	made.kind = name
	return made
end

local function new(of, fields)
	return setmetatable(fields, of)
end

local none = Supplies.ways

-- Nothing is required.
local Free = kind("free")
function Free:pay()
	return true
end
function Free:through(ways)
	return ways
end
Requirements.Free = new(Free, {})

-- What can never be met.
local Never = kind("never")
function Never:pay()
	return false
end
Requirements.Never = new(Never, {})
local free, never = Requirements.Free, Requirements.Never

-- The player has a piece of equipment.
local HasEquipment = kind("item")
function HasEquipment:pay(_s, here)
	return here.holdings:owns(self.equipment)
end
function HasEquipment:through(ways, here)
	return if here.holdings:owns(self.equipment) then ways else none()
end

-- The difficulty counts on the player knowing a technique.
local KnowsTechnique = kind("tech")
function KnowsTechnique:pay(_s, here)
	return knows(here.skill, self.technique)
end
function KnowsTechnique:knowing(known)
	return if knows(known.skill, self.technique) then free else never
end

-- The difficulty counts on the player doing a strat it names.
local NotableAllowed = kind("notable")
function NotableAllowed:pay(_s, here)
	return allows(here.skill, self.notable)
end
function NotableAllowed:knowing(known)
	return if allows(known.skill, self.notable) then free else never
end

-- A flag of the world has been raised, a boss beaten or a statue used: for good, or on this way through the room.
local FlagReached = kind("flag")
function FlagReached:pay(_s, here)
	return here.flags[self.flag] == true
end
function FlagReached:through(ways, here)
	return if here.flags[self.flag] then ways else none()
end
function FlagReached:knowing(known)
	local bit = known.room:bitOf(self.flag)
	return if bit and bit32.btest(known.cleared, bit32.lshift(1, bit)) then free else self
end

-- Every objective of the world is done, and then what follows: what getting past the barriers in Mother Brain's room,
-- and beating her first form, ask besides (is_mother_brain_barrier_clear, #5068).
local ObjectivesDone = kind("objectives_done")
function ObjectivesDone:pay(s, here)
	return here.world:objectivesDone(here.flags) and self.thenAsks:pay(s, here)
end
function ObjectivesDone:through(ways, here)
	return if here.world:objectivesDone(here.flags) then self.thenAsks:through(ways, here) else none()
end
function ObjectivesDone:knowing(known)
	local thenAsks = self.thenAsks:knowing(known)
	return if thenAsks.kind == "never" then thenAsks else new(ObjectivesDone, { thenAsks = thenAsks })
end

-- The flags raised only past the barriers or by her first form's fall: sm-json-data's ways that ask for
-- h_AllMotherBrainBarriersCleared.
local Barred = { f_KilledZebetites1 = true, f_DefeatedMotherBrain = true }

-- What a way that raises the flags given asks, the objectives with it where one of them is barred by them.
function Requirements.overObjectives(asked, flags: { string })
	for _, flag in flags do
		if Barred[flag] then
			return new(ObjectivesDone, { thenAsks = asked })
		end
	end
	return asked
end

-- An obstacle of the room has been cleared, or has not.
local ObstacleCleared = kind("obstacle")
function ObstacleCleared:pay()
	error("An obstacle is asked for with nothing known of the room.")
end
function ObstacleCleared:knowing(known)
	return if bit32.btest(known.cleared, bit32.lshift(1, self.bit)) == self.cleared then free else never
end

-- A door of the room stands open: the player opens it, paying what its cap takes; for a reset, to go out by it and come in
-- again, which has the room as it was. Its own lock is known once the room is (lock, nil for none).
local DoorOpened = kind("door")
-- How many updates going out and in again takes, how many more through the Toilet, and how many opening the door again
-- takes in a heated room beyond.
local ResetUpdates, ToiletUpdates, HeatedUpdates = 400, 600, 40
local Toilet = "rooms/maridia/toilet.room"
Requirements.Toilet = Toilet
local Exposure
function DoorOpened:pay(s, here)
	local room = here.room
	assert(room, "A door is asked for in no room.")
	local door = room.scene .. "|" .. room.doors[self.node]
	local to = here.world:leadsTo(door)
	if not to then
		return false
	end
	local opening = here.world:toOpen(door, self.lock, here.opened)
	if not self.reset then
		return opening:pay(s, here)
	end
	local toilet = string.sub(to, 1, #Toilet + 1) == Toilet .. "|"
	if toilet then
		local across = here.world:acrossToilet(to)
		if not across then
			return false
		end
		to = across
	end
	local heated = here.world:comesStraightBack(to)
	if heated == nil then
		return false
	end
	if s.cycle > 0 then
		s.cycle += ResetUpdates + (if toilet then ToiletUpdates else 0)
	end
	local again = new(Exposure, { hazard = "heat", updates = if heated then HeatedUpdates else 0 })
	if here.backwards then
		return again:pay(s, here) and opening:pay(s, here)
	end
	return opening:pay(s, here) and again:pay(s, here)
end
function DoorOpened:knowing(known)
	if not known.room.doors[self.node] then
		return never
	end
	local own = known.room.locks[self.node]
	return new(DoorOpened, { node = self.node, reset = self.reset, lock = if own then own:knowing(known) else nil })
end

-- A door of a room opened, by its node, with nothing of its lock known yet.
function Requirements.doorOpened(node: number, reset: boolean)
	return new(DoorOpened, { node = node, reset = reset, lock = nil })
end

-- Every one of its parts holds, each paid in its turn: backwards, from the last.
local AllOf = kind("and")
function AllOf:pay(s, here)
	local parts = self.parts
	local count = #parts
	for at = 1, count do
		if not parts[if here.backwards then count + 1 - at else at]:pay(s, here) then
			return false
		end
	end
	return true
end
function AllOf:through(ways, here)
	local parts = self.parts
	local count = #parts
	local through = ways
	local at = 1
	while at <= count and through.count > 0 do
		through = parts[if here.backwards then count + 1 - at else at]:through(through, here)
		at += 1
	end
	return through
end
function AllOf:knowing(known)
	local parts = {}
	for _, part in self.parts do
		local settled = part:knowing(known)
		if settled.kind == "never" then
			return settled
		elseif settled.kind == "and" then
			table.move(settled.parts, 1, #settled.parts, #parts + 1, parts)
		elseif settled.kind ~= "free" then
			table.insert(parts, settled)
		end
	end
	return if #parts == 0 then free elseif #parts == 1 then parts[1] else new(AllOf, { parts = parts })
end

-- One of its parts holds: the one that costs the least energy.
local AnyOf = kind("or")
function AnyOf:pay(s, here)
	local paid, least, best = false, 0, nil
	for _, part in self.parts do
		local after = Supplies.copy(s)
		if part:pay(after, here) then
			local cost = Supplies.cost(after, here.most, here.backwards)
			if not paid or cost < least then
				paid, least, best = true, cost, after
			end
		end
	end
	if best then
		Supplies.assign(s, best)
	end
	return paid
end
function AnyOf:through(ways, here)
	local through = none()
	for _, part in self.parts do
		local by = part:through(ways, here)
		for at = 1, by.count do
			Supplies.add(through, Supplies.way(by, at), here.most, here.backwards)
		end
	end
	return through
end
function AnyOf:knowing(known)
	local parts = {}
	for _, part in self.parts do
		local settled = part:knowing(known)
		if settled.kind == "free" then
			return settled
		elseif settled.kind == "or" then
			table.move(settled.parts, 1, #settled.parts, #parts + 1, parts)
		elseif settled.kind ~= "never" then
			table.insert(parts, settled)
		end
	end
	return if #parts == 0 then never elseif #parts == 1 then parts[1] else new(AnyOf, { parts = parts })
end

-- Something is asked of so much of a thing the player carries.
local Amount = kind("amount")
function Amount:pay(s, here)
	local asked = self.asked
	if asked == "capacity" then
		return here.holdings:capacity(self.thing) >= self.count
	elseif asked == "available" then
		return Supplies.has(s, self.thing, self.count, here.most, here.backwards)
	elseif asked == "missing" then
		return Supplies.lacks(s, self.thing, self.count, here.most, here.backwards)
	elseif asked == "use" then
		return Supplies.use(s, self.thing, self.count, here.most, here.backwards)
	elseif asked == "drain" then
		return Supplies.drain(s, self.thing, self.count, here.most, here.backwards)
	end
	Supplies.fillTo(s, self.thing, self.count, here.most, here.backwards)
	return true
end

-- The techniques without which the difficulty has no one go into heat, or into lava, unprotected.
local HeatRun, LavaDive = "canHeatRun", "canSuitlessLavaDive"

-- So many updates are spent in a hazard, which takes energy by the suits worn as on the cartridge.
Exposure = kind("exposure")
function Exposure:pay(s, here)
	local energy = self:takes(here)
	return energy ~= nil and Supplies.useEnergy(s, energy, here.most, here.backwards)
end
-- How much energy it takes; nil where the difficulty has no one go into it.
function Exposure:takes(here): number?
	local varia, gravity = here.holdings:owns("varia_suit"), here.holdings:owns("gravity_suit")
	local hazard, updates = self.hazard, self.updates
	if hazard == "heat" or hazard == "heat_plain" or hazard == "heat_without_gravity" or hazard == "heat_without_suits" then
		if hazard ~= "heat_without_suits" and (varia or (gravity and hazard ~= "heat_without_gravity")) then
			return 0
		end
		if not knows(here.skill, HeatRun) then
			return nil
		end
		return if hazard == "heat_plain" then ceil(updates / 4) else energyOf(here, updates, 1 / 4)
	elseif hazard == "lava" then
		if gravity then
			return 0
		end
		return if knows(here.skill, LavaDive) then energyOf(here, updates, if varia then 1 / 4 else 1 / 2) else nil
	elseif hazard == "lava_without_gravity" then
		return energyOf(here, updates, if varia then 1 / 4 else 1 / 2)
	elseif hazard == "acid" then
		return energyOf(here, updates, 1.5 / here.suitFactor)
	elseif hazard == "acid_without_gravity" then
		return energyOf(here, updates, if varia then 0.75 else 1.5)
	elseif hazard == "metroids" then
		return energyOf(here, updates, 0.75 / here.suitFactor)
	end
	error(tostring(hazard) .. " is no hazard.")
end

-- The energy a small and a large drop give, and the missiles a missile gives, as on the cartridge; how likely a thing
-- must be among the drops for the player to come full of it, and so have energy left in its place.
local SmallEnergy, LargeEnergy, DropMissiles, Worthwhile = 5, 20, 2, 0.05

-- The energy drops leave a player with the supplies given (get_enemy_drop_energy_value): more where what else they might
-- leave is full, which going backwards, where full says, they are then to come with. A drop is so many enemies' drops,
-- and how likely each drop is to leave each thing: { count, nothing, small, large, missile, super, bomb }.
local function energyFor(drop, s, backwards: boolean, full: boolean): number
	local small, large, missile = drop.small, drop.large, drop.missile
	local alike = drop.nothing + small + large + missile
	local smallShare, largeShare, missileShare = small / alike, large / alike, missile / alike
	if not backwards or full then
		if s.p == 0 or (full and drop.bomb > Worthwhile) then
			small, large, missile = small + drop.bomb * smallShare, large + drop.bomb * largeShare, missile + drop.bomb * missileShare
			if backwards then
				s.p = 0
			end
		end
		if s.s == 0 or (full and drop.super > Worthwhile) then
			small, large, missile = small + drop.super * smallShare, large + drop.super * largeShare, missile + drop.super * missileShare
			if backwards then
				s.s = 0
			end
		end
		if (s.m == 0 or (full and missile > Worthwhile)) and small + large > 0 then
			-- As Map Rando has it, the large ones' share is taken after the small ones have had theirs.
			small += missile * small / (small + large)
			large += missile * large / (small + large)
			if backwards then
				s.m = 0
			end
		end
	end
	local value = (small * SmallEnergy + large * LargeEnergy) * drop.count
	return if value < 0 then ceil(value) else floor(value)
end

-- What drops leave of each thing on average, where the player is full of all the rest.
local function round(drop): (number, number, number, number)
	local withoutMissiles, withoutEnergy = drop.nothing + drop.small + drop.large, drop.nothing + drop.missile
	return if withoutMissiles > 0 then (drop.small * SmallEnergy + drop.large * LargeEnergy) / withoutMissiles * drop.count else 0,
		if withoutEnergy > 0 then drop.missile / withoutEnergy * DropMissiles * drop.count else 0, drop.super * drop.count, drop.bomb * drop.count
end

-- So many updates are spent in heat or lava among enemies whose drops give energy back.
local ExposureWithDrops = kind("exposure_with_drops")
function ExposureWithDrops:payFull(s, here, full: boolean): boolean
	local takes = new(Exposure, { hazard = self.hazard, updates = self.updates }):takes(here)
	if takes == nil then
		return false
	end
	if takes == 0 then
		return true
	end
	local gives = 0
	for _, drop in self.drops do
		gives += energyFor(drop, s, here.backwards, full)
	end
	if self.hazard == "heat" then
		local net = max(0, takes - gives)
		if here.backwards then
			return Supplies.useEnergy(s, net, here.most, true) and Supplies.hasEnergy(s, takes + 1, true, here.most, true)
		end
		return Supplies.hasEnergy(s, takes + 1, true, here.most, false) and Supplies.useEnergy(s, net, here.most, false)
	end
	gives = min(gives, takes)
	if here.backwards then
		Supplies.refillEnergy(s, gives, here.most, true)
	end
	if not Supplies.useEnergy(s, takes, here.most, here.backwards) then
		return false
	end
	if not here.backwards then
		Supplies.refillEnergy(s, gives, here.most, false)
	end
	return true
end
function ExposureWithDrops:pay(s, here)
	return self:payFull(s, here, false)
end
function ExposureWithDrops:through(ways, here)
	local through = none()
	for at = 1, ways.count do
		-- Going backwards, the player may be had to come with little ammunition, or full of it for the drops to give more energy.
		for full = 0, if here.backwards then 1 else 0 do
			local supplies = Supplies.copy(Supplies.way(ways, at))
			if self:payFull(supplies, here, full == 1) then
				Supplies.add(through, supplies, here.most, here.backwards)
			end
		end
	end
	return through
end

-- So much damage is taken, less by the suits worn; as much as the player's own energy and more only by one who manages
-- their reserves.
local TakesDamage = kind("damage")
function TakesDamage:pay(s, here)
	local energy = floor(self.damage / here.suitFactor)
	return (energy < here.most.energy or here.skill.managesReserves) and Supplies.useEnergy(s, energy, here.most, here.backwards)
end

-- So many enemies are shot dead: with missiles first, then super missiles, then power bombs, which hurt them all at once
-- (apply_enemy_kill_requirement).
local Shoots = kind("shoot")
function Shoots:pay(s, here)
	local health, missiles = self.health, 0
	local count = self.count
	if self.missile > 0 then
		local each = max(0, min(floor(Supplies.missilesAvailable(s, here.most, here.backwards) / count), floor((health + self.missile - 1) / self.missile)))
		health, missiles = health - each * self.missile, each * count
	end
	if self.super > 0 then
		local each = max(0, min(floor(Supplies.superMissilesAvailable(s, here.most, here.backwards) / count), floor((health + self.super - 1) / self.super)))
		health -= each * self.super
		if not Supplies.useSuperMissiles(s, each * count, here.most, here.backwards) then
			return false
		end
	end
	if self.bomb > 0 and here.holdings:owns("morph_ball") then
		local bombs = max(0, min(Supplies.powerBombsAvailable(s, here.most, here.backwards), floor((health + self.bomb - 1) / self.bomb)))
		health -= bombs * self.bomb
		if not Supplies.usePowerBombs(s, bombs, here.most, here.backwards) then
			return false
		end
	end
	if health > 0 then
		return false
	end
	-- Missiles that what came after them made needless are kept.
	if self.missile > 0 then
		missiles = max(0, missiles - floor(-health / self.missile) * count)
	end
	return Supplies.useMissiles(s, missiles, here.most, here.backwards)
end

-- The player's energy runs out and their reserves go into it.
local RunsIntoReserves = kind("reserve_trigger")
function RunsIntoReserves:pay(s, here)
	return Supplies.triggerReserves(s, self.least, self.greatest, self.hot == 2 or (self.hot == 1 and here.inHeat), here.most, here.backwards)
end

-- The updates a charge lasts.
local ChargeUpdates = 181

-- The updates of a charge the difficulty counts on.
local function lasts(skill): number
	return ChargeUpdates - skill.chargeSpared
end

-- A run is long enough for the difficulty to count on it: for a shinespark's charge, full speed, or rolling at it.
local RunsUp = kind("run")
function RunsUp:pay(s, here)
	local hot = self.heated and here.inHeat
	local more = if hot then here.skill.heatedRunway - here.skill.runway else 0
	if self.tiles < (if self.runFor == "ball" then here.skill.ballRunway else here.skill.runway) + more then
		return false
	end
	if self.runFor == "shinecharge" then
		s.charge = if here.backwards then 0 else lasts(here.skill)
	end
	return true
end

-- A shinespark's charge is held so many updates.
local HoldsCharge = kind("shine_frames")
function HoldsCharge:pay(s, here)
	s.charge += if here.backwards then self.updates else -self.updates
	return if here.backwards then s.charge <= lasts(here.skill) else s.charge >= 1
end

-- The energy a spark ends at.
local EndsAt = 29

-- A shinespark of so many updates, which take one energy each while the player has more than 29; so many of them may be
-- cut short.
local Sparks = kind("shinespark")
function Sparks:pay(s, here)
	local reserves = here.skill.managesReserves
	local own, needed = Supplies.energyRemaining(s, here.most, false), self.updates - self.spare
	if here.backwards then
		s.charge = 1
		if own <= EndsAt and Supplies.isLeft(s.e) then
			return needed == 0 or Supplies.hasEnergy(s, EndsAt + needed, false, here.most, true)
		end
		return Supplies.useEnergy(s, self.updates, here.most, true, reserves)
	end
	if s.charge <= 0 then
		return false
	end
	if needed == 0 and own <= EndsAt then
		return true
	end
	if Supplies.energyRemaining(s, here.most, reserves) < EndsAt + needed then
		return false
	end
	if own >= EndsAt + self.updates then
		return Supplies.useEnergy(s, self.updates, here.most, false, reserves)
	end
	s.e = Supplies.left(EndsAt)
	return Supplies.useReserves(s, max(0, EndsAt + needed - own), here.most, false)
end

-- So much of a round of farming goes by.
local TakesTime = kind("cycle")
function TakesTime:pay(s, here)
	s.cycle += if self.plain then self.updates else energyOf(here, self.updates, 1)
	return true
end

-- The updates farming goes on for at most: 90 seconds, at any difficulty.
local Patience = 90 * 60

local function truncate(value: number): number
	return if value < 0 then ceil(value) else floor(value)
end

-- A round of farming, what it asks and what its enemies drop: done over and over for as long as the difficulty has anyone
-- wait (apply_farm_requirement).
local Farms = kind("farm")
function Farms:pay(s, here)
	local most, backwards = here.most, here.backwards
	-- What a round costs, begun with everything full.
	local full = Supplies.full(backwards)
	full.e, full.cycle = if backwards then Supplies.left(0) else Supplies.used(0), 1
	local after = Supplies.copy(full)
	if not self.round:pay(after, here) then
		return false
	end
	local rounds = floor(Patience / (after.cycle - full.cycle))
	local gainEnergy, gainMissiles, gainSupers, gainBombs = 0, 0, 0, 0
	for _, drop in self.drops do
		local energy, missiles, superMissiles, powerBombs = round(drop)
		gainEnergy, gainMissiles, gainSupers, gainBombs = gainEnergy + energy, gainMissiles + missiles, gainSupers + superMissiles, gainBombs + powerBombs
	end
	local netEnergy = truncate((gainEnergy + Supplies.energyAvailable(after, most, true, backwards) - Supplies.energyAvailable(full, most, true, backwards)) * rounds)
	local netMissiles = truncate((gainMissiles + Supplies.missilesAvailable(after, most, backwards) - Supplies.missilesAvailable(full, most, backwards)) * rounds)
	local netSupers = truncate((gainSupers + Supplies.superMissilesAvailable(after, most, backwards) - Supplies.superMissilesAvailable(full, most, backwards)) * rounds)
	local netBombs = truncate((gainBombs + Supplies.powerBombsAvailable(after, most, backwards) - Supplies.powerBombsAvailable(full, most, backwards)) * rounds)
	if netEnergy < 0 or netMissiles < 0 or netSupers < 0 or netBombs < 0 then
		return false
	end
	-- Forwards the round is done and then what it gives is had; backwards the other way about.
	local before = Supplies.copy(s)
	if not backwards and not self.round:pay(s, here) then
		return false
	end
	Supplies.keepBest(s, most, backwards)
	Supplies.farmFromBest(s, netEnergy, netMissiles, netSupers, netBombs, most, backwards)
	if backwards and not self.round:pay(s, here) then
		return false
	end
	s.cycle, s.charge = 0, before.charge
	Supplies.keepWhatWasMore(s, before, most, backwards)
	local whole = Supplies.Whole
	if netEnergy >= whole.energy + whole.reserves then
		Supplies.fillTo(s, "all_energy", Supplies.Endless, most, backwards)
	end
	if netMissiles >= whole.missiles then
		Supplies.fillTo(s, "missiles", Supplies.Endless, most, backwards)
	end
	if netSupers >= whole.supers then
		Supplies.fillTo(s, "super_missiles", Supplies.Endless, most, backwards)
	end
	if netBombs >= whole.bombs then
		Supplies.fillTo(s, "power_bombs", Supplies.Endless, most, backwards)
	end
	return true
end
function Farms:knowing(known)
	local settled = self.round:knowing(known)
	return if settled.kind == "never" then settled else new(Farms, { round = settled, drops = self.drops })
end

-- What a way that drops what is given asks: its round of farming where it drops anything.
function Requirements.farms(round, drops)
	return new(Farms, { round = round, drops = drops })
end

-- One of the bosses is fought, by name, and Ridley as said; the fights are reckoned in bosses.luau.
local Fights = kind("fight")
local Bosses
function Fights:pay(s, here)
	Bosses = Bosses or require("randomizer/bosses.luau")
	local boss = self.boss
	if boss == "phantoon" then
		return Bosses.phantoon(s, here)
	elseif boss == "draygon" then
		return Bosses.draygon(s, here)
	elseif boss == "botwoon_1" then
		return Bosses.botwoon(s, here, false)
	elseif boss == "botwoon_2" then
		return Bosses.botwoon(s, here, true)
	elseif boss == "mother_brain" then
		return Bosses.motherBrain(s, here)
	end
	error("The logic has a fight with \"" .. boss .. "\", which is no boss it knows.")
end

-- Ridley is fought: with power bombs or not, in G-mode or not, and stuck "top", "bottom" or "no".
local FightsRidley = kind("ridley")
function FightsRidley:pay(s, here)
	Bosses = Bosses or require("randomizer/bosses.luau")
	return Bosses.ridley(s, here, self)
end

-- --- Reading the logic's requirements ---

local function fail(why: string)
	error("The logic " .. why, 0)
end

local function number(value): number
	assert(type(value) == "number" and value >= 0 and value == floor(value), "The logic gives " .. tostring(value) .. " where a whole number is wanted")
	return value
end

local function listOf(value, count: number, what: string)
	if type(value) ~= "table" or #value ~= count then
		fail("gives " .. what .. " without its " .. count .. " values")
	end
	return value
end

-- A list of drops: each so many enemies and how likely each leaves nothing, a small, a large, a missile, a super
-- missile, a power bomb.
function Requirements.drops(written)
	local drops = {}
	for _, each in written do
		listOf(each, 7, "a drop")
		table.insert(drops, { count = truncate(each[1]), nothing = each[2], small = each[3], large = each[4], missile = each[5], super = each[6], bomb = each[7] })
	end
	return drops
end

local Hazards = {
	heat = "heat", heat_plain = "heat_plain", heat_without_gravity = "heat_without_gravity", heat_without_suits = "heat_without_suits",
	lava = "lava", lava_without_gravity = "lava_without_gravity", acid = "acid", acid_without_gravity = "acid_without_gravity", metroids = "metroids",
}
local Asked = { capacity = true, available = true, missing = true, use = true, drain = true, refill = true }
local Runs = { shine_charge = "shinecharge", blue_speed = "full_speed", speed_ball = "ball" }

-- The requirement written, of a room whose obstacles are given, each a bit of the room's cleared obstacles by its place
-- in the list (from 0), and whose nodes nodeOf numbers; nodeOf is nil for a requirement of no room.
function Requirements.read(written, obstacles: { string }, nodeOf: ((string) -> number)?)
	if type(written) == "string" then
		local colon = string.find(written, ":", 1, true)
		local word = if colon then string.sub(written, 1, colon - 1) else written
		local what = if colon then string.sub(written, colon + 1) else ""
		if word == "free" then
			return free
		elseif word == "never" then
			return never
		elseif word == "item" then
			return new(HasEquipment, { equipment = what })
		elseif word == "tech" then
			return new(KnowsTechnique, { technique = what })
		elseif word == "notable" then
			return new(NotableAllowed, { notable = what })
		elseif word == "flag" then
			return new(FlagReached, { flag = what })
		elseif word == "obstacle" or word == "!obstacle" then
			local bit = table.find(obstacles, what)
			if not bit then
				fail("names an obstacle the room has not, \"" .. what .. "\"")
			end
			return new(ObstacleCleared, { bit = bit - 1, cleared = word == "obstacle" })
		elseif word == "door" or word == "reset" then
			if not nodeOf then
				fail("asks for a door of no room, \"" .. written .. "\"")
			end
			return Requirements.doorOpened((nodeOf :: (string) -> number)(what), word == "reset")
		elseif word == "fight" then
			return new(Fights, { boss = what })
		end
		fail("has a requirement of no known kind, \"" .. written .. "\"")
	end
	if type(written) ~= "table" then
		fail("has a requirement that is neither a word nor an object")
	end
	local name, value = next(written)
	if name == nil then
		fail("has an empty requirement")
	end
	local more = next(written, name)
	if more ~= nil then
		fail("says more than one requirement, \"" .. tostring(more) .. "\" besides \"" .. tostring(name) .. "\"")
	end
	if name == "and" or name == "or" then
		local parts = {}
		for _, part in value do
			table.insert(parts, Requirements.read(part, obstacles, nodeOf))
		end
		return new(if name == "and" then AllOf else AnyOf, { parts = parts })
	elseif Asked[name] then
		listOf(value, 2, name)
		return new(Amount, { asked = name, thing = value[1], count = number(value[2]) })
	elseif Hazards[name] then
		return new(Exposure, { hazard = Hazards[name], updates = number(value) })
	elseif name == "heat_with_drops" or name == "lava_with_drops" then
		listOf(value, 2, name)
		return new(ExposureWithDrops, { hazard = if name == "heat_with_drops" then "heat" else "lava", updates = number(value[1]), drops = Requirements.drops(value[2]) })
	elseif name == "damage" then
		return new(TakesDamage, { damage = number(value) })
	elseif name == "shoot" then
		listOf(value, 5, name)
		return new(Shoots, { count = number(value[1]), health = number(value[2]), missile = number(value[3]), super = number(value[4]), bomb = number(value[5]) })
	elseif name == "ridley" then
		listOf(value, 3, name)
		return new(FightsRidley, { withPowerBombs = value[1] == true, gMode = value[2] == true, stuck = value[3] })
	elseif name == "reserve_trigger" then
		listOf(value, 3, name)
		return new(RunsIntoReserves, { least = number(value[1]), greatest = number(value[2]), hot = number(value[3]) })
	elseif Runs[name] then
		listOf(value, 2, name)
		return new(RunsUp, { runFor = Runs[name], tiles = value[1], heated = value[2] == true })
	elseif name == "shine_frames" then
		return new(HoldsCharge, { updates = number(value) })
	elseif name == "shinespark" then
		listOf(value, 2, name)
		return new(Sparks, { updates = number(value[1]), spare = number(value[2]) })
	elseif name == "cycle" or name == "cycle_plain" then
		return new(TakesTime, { updates = number(value), plain = name == "cycle_plain" })
	end
	fail("has a requirement of no known kind, \"" .. tostring(name) .. "\"")
	return never
end

return Requirements
