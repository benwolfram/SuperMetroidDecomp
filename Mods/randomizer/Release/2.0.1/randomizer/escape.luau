-- The escape of a randomizer game: its timings in a world of MAP (randomizer/escape.json, Map Rando's, written in this
-- game's rooms and exits, each room named as the maps name theirs), and what is so of the world through it, as Map Rando's
-- escape.asm has it.
local Common = require("randomizer/common.luau")
local Settings = require("randomizer/settings.luau")

local Escape = {}

-- The end named for the ship, which is no exit: the Landing Site's.
local ShipEnd = "ship"

-- What is so of the world once the escape has begun (escape_setup): every boss is beaten, Zebes is awake, the way into
-- Maridia broken open, Lower Norfair's acid lowered, Shaktool's path dug and the Metal Pirates' doors unlocked, so that no
-- room the way to the ship leads through is held shut.
local SoFromItsBeginning = {
	"bomb_torizo_defeated", "spore_spawn_defeated", "kraid_defeated", "phantoon_defeated", "botwoon_defeated", "draygon_defeated",
	"crocomire_defeated", "golden_torizo_defeated", "ridley_defeated",
	"metal_pirates_grey_door_facing_right", "metal_pirates_grey_door_facing_left",
	"zebes_awake", "maridia_tube_broken", "lower_norfair_acid_lowered", "shaktool_cleared_path",
}

-- The escape a randomizer game lays: what is so from its beginning, no station saving through it, the hyper beam opening
-- what else takes a super missile, a power bomb or a bomb (the hit kind escape_beam), and lasting so many hundredths of a
-- second, or the game's own time where none is given (a world not of MAP).
function Escape.laid(time: number?)
	return { records_as_it_begins = table.clone(SoFromItsBeginning), stations_save = false, beam_also_carries = { "escape_beam" }, time = time }
end

-- The timings the table read from randomizer/escape.json gives.
function Escape.read(written)
	assert(written.rooms and #written.rooms > 0, "It gives no rooms' timings of the escape.")
	local byRoom = {}
	for _, room in written.rooms do
		byRoom[Common.sceneOf(room.room)] = room.ways or {}
	end
	return {
		start = Common.exit(Common.sceneOf(written.start.room), written.start.exit),
		ship = Common.exit(Common.sceneOf(written.ship.room), ShipEnd),
		byRoom = byRoom,
	}
end

-- Whether Map Rando's condition of a timing holds in this game, judged by what the skill counts on.
local function holds(requirement: string, skill): boolean
	-- This game's escape does not clear its rooms of enemies, and has no Mother Brain fight to skip.
	if requirement == "enemies_cleared" or requirement == "can_use_power_bombs" then
		return false
	end
	local techniques = {
		can_mid_air_morph = "canMidAirMorph", can_acid_dive = "canSuitlessLavaDive", can_kago = "canKago", can_moonfall = "canMoonfall",
		can_off_camera_shot = "canOffScreenSuperShot", can_reverse_gate = "canHyperGateShot", can_hero_shot = "canHeroShot",
	}
	if techniques[requirement] then
		return Settings.knows(skill, techniques[requirement])
	end
	if requirement == "can_one_tap_shortcharge" then
		return skill.runway <= 25
	end
	error(Settings.EscapeFile .. " asks for the condition \"" .. requirement .. "\", which this game does not know.")
end

-- The seconds Map Rando gives an escape of so many seconds at the multiplier.
local function rounded(seconds: number, multiplier: number): number
	return math.min(if multiplier < 1.1 then math.ceil(seconds) else math.ceil(seconds / 5) * 5, 5995)
end

-- How long the escape of the world whose exits lead as leadsTo says lasts, in hundredths of a second, judged by what the
-- skill counts on; nil where the ship cannot be reached from Mother Brain's room. A world's escape is timed as Map Rando
-- times it: the shortest way, by the rooms' timings and the world's doors, from Mother Brain's room's left door to the
-- ship, each timing scaled by the multiplier but for its share that is not, rounded up to five seconds (to a second where
-- the multiplier is under 1.1), and no more than 5995 seconds.
function Escape.hundredths(times, leadsTo: (string) -> string?, skill): number?
	local multiplier = skill.escapeTimerMultiplier
	local best = { [times.start] = 0 }
	local waiting = { { at = times.start, cost = 0 } }
	local function reach(to: string, cost: number)
		local known = best[to]
		if known and known <= cost then
			return
		end
		best[to] = cost
		table.insert(waiting, { at = to, cost = cost })
	end
	while #waiting > 0 do
		-- The cheapest waiting first.
		local cheapest = 1
		for at = 2, #waiting do
			if waiting[at].cost < waiting[cheapest].cost then
				cheapest = at
			end
		end
		local next = table.remove(waiting, cheapest)
		local at, so = next.at, next.cost
		if at == times.ship then
			local seconds = rounded(so, multiplier) * 100
			return math.floor(seconds + 0.5)
		end
		if so <= best[at] then
			-- Through the door, as the world joins it, at no cost; then across its room to each other door of it.
			local through = leadsTo(at)
			if through then
				reach(through, so)
			end
			local room, exit = Common.parts(at)
			for _, way in times.byRoom[room] or {} do
				local all = way.from == exit
				for _, requirement in way.requires or {} do
					if not all then
						break
					end
					all = holds(requirement, skill)
				end
				if all then
					local unscaled = way.unscaled or 0
					reach(Common.exit(room, way.to), so + (unscaled + (1 - unscaled) * multiplier) * way.seconds)
				end
			end
		end
	end
	return nil
end

return Escape
