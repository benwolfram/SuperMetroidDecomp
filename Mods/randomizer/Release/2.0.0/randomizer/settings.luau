-- The randomizer's settings, randomizer.json: what the page begins on, each difficulty's skill, how items are placed,
-- what the player begins with, and how long generation may go on.
local Settings = {}

Settings.File = "randomizer/randomizer.json"
Settings.LogicFile = "randomizer/logic.json"
Settings.MapsFile = "randomizer/maps.json"
Settings.EscapeFile = "randomizer/escape.json"

-- The difficulties, in the order DIFFICULTY steps through them, each counting on all the one before it does.
Settings.Difficulties = { "easy", "medium", "hard" }

-- What a difficulty counts on of the player, from one of Map Rando's skill presets.
local function skillOf(written, difficulty: string)
	assert(written, "It does not give the difficulty " .. difficulty .. ".")
	local skill = {
		techniques = {},
		notables = {},
		runway = written.runway or 0,
		heatedRunway = written.heated_runway or 0,
		ballRunway = written.ball_runway or 0,
		chargeSpared = written.charge_spared or 0,
		energyShare = written.energy_share or 0,
		phantoon = written.phantoon or 0,
		draygon = written.draygon or 0,
		ridley = written.ridley or 0,
		botwoon = written.botwoon or 0,
		motherBrain = written.mother_brain or 0,
		escapeTimerMultiplier = written.escape_timer_multiplier or 0,
	}
	for _, technique in written.techniques or {} do
		skill.techniques[technique] = true
	end
	for _, notable in written.notables or {} do
		skill.notables[notable] = true
	end
	assert(skill.energyShare > 0 and skill.escapeTimerMultiplier > 0, "Its difficulty " .. difficulty .. " gives no share of energy or no escape's multiplier.")
	-- Whether the logic counts on the player running their reserves into their energy as they choose.
	skill.managesReserves = skill.techniques.canManageReserves == true
	return skill
end

-- Whether a difficulty counts on the player knowing a technique.
function Settings.knows(skill, technique: string): boolean
	return skill.techniques[technique] == true
end

-- Whether a difficulty counts on the player doing a strat of a room, "Room|Strat".
function Settings.allows(skill, notable: string): boolean
	return skill.notables[notable] == true
end

local function list(written): { string }
	local copy = {}
	for _, each in written or {} do
		table.insert(copy, each)
	end
	return copy
end

-- The settings the table read from randomizer.json gives.
function Settings.read(written)
	local placement = written.placement or {}
	local settings = {
		items = written.items == true,
		areas = written.areas == true,
		map = written.map == true,
		keptAreas = list(written.kept_areas),
		difficulty = written.difficulty or "easy",
		doors = written.doors or {},
		starting = written.starting or {},
		attempts = written.attempts or 1,
		seconds = written.seconds or 0,
		placement = {
			rate = placement.rate or 0,
			early = list(placement.early),
			late = list(placement.late),
			last = placement.last or "",
			earlyFillers = list(placement.early_fillers),
			fillers = list(placement.fillers),
			inOrder = list(placement.in_order),
			traded = list(placement.traded),
			ammunitionCounted = placement.ammunition_counted or 0,
		},
		skills = {},
	}
	assert(settings.attempts >= 1 and settings.seconds > 0, "It gives no attempts or no seconds for the randomizer to work with.")
	local p = settings.placement
	assert(p.rate > 0 and p.ammunitionCounted > 0 and #p.last > 0 and #p.inOrder == 2 and #p.traded == 2,
		"It does not say how the items are placed: a rate, the share of ammunition counted, the last item, and the two pairs of them.")
	assert(not (settings.map and settings.areas), "The randomizer's settings (" .. Settings.File .. ") begin with both MAP and AREAS, which are one choice.")
	for _, difficulty in Settings.Difficulties do
		settings.skills[difficulty] = skillOf((written.difficulties or {})[difficulty], difficulty)
	end
	return settings
end

-- How the page of features begins laying out the rooms: "map", "areas" or "none".
function Settings.roomsAtFirst(settings): string
	return if settings.map then "map" elseif settings.areas then "areas" else "none"
end

return Settings
