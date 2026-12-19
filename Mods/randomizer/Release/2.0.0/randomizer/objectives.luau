-- The things that must be done before the way to Mother Brain opens, Map Rando's (Objective of its settings.rs, #5068), in
-- the order its pause screen lists them; what each choice of OBJECTIVES gives; and each as the logic and the game's layout
-- know it.
local Common = require("randomizer/common.luau")

local Objectives = {}

-- Every objective, in the order they are listed, each with the flag the logic raises as it is done (get_flag_name), the
-- fact play records as it is done, its words and its kind's on the page that lists them, the room whose map an X marks
-- for it with the cells so marked (get_objective_tiles of Map Rando's map_tiles.rs: left, top, across, down), and the
-- room whose doors are dealt no colour where it is one of the game's (get_randomizable_doors).
local All = {
	{ name = "kraid", flag = "f_DefeatedKraid", fact = "kraid_defeated", kind = "objectives_bosses", room = "brinstar/kraid", cells = { 0, 0, 2, 2 } },
	{ name = "phantoon", flag = "f_DefeatedPhantoon", fact = "phantoon_defeated", kind = "objectives_bosses", room = "wrecked_ship/phantoon", cells = { 0, 0, 1, 1 } },
	{ name = "draygon", flag = "f_DefeatedDraygon", fact = "draygon_defeated", kind = "objectives_bosses", room = "maridia/draygon", cells = { 0, 0, 2, 2 } },
	{ name = "ridley", flag = "f_DefeatedRidley", fact = "ridley_defeated", kind = "objectives_bosses", room = "norfair/ridley", cells = { 0, 0, 1, 2 } },
	{ name = "spore_spawn", flag = "f_DefeatedSporeSpawn", fact = "spore_spawn_defeated", kind = "objectives_minibosses", room = "brinstar/spore_spawn", cells = { 0, 0, 1, 3 }, undealt = true },
	-- Its last cell, and Golden Torizo's upper ones, are left for their items to be seen on.
	{ name = "crocomire", flag = "f_DefeatedCrocomire", fact = "crocomire_defeated", kind = "objectives_minibosses", room = "norfair/crocomire", cells = { 0, 0, 7, 1 }, undealt = true },
	{ name = "botwoon", flag = "f_DefeatedBotwoon", fact = "botwoon_defeated", kind = "objectives_minibosses", room = "maridia/botwoon", cells = { 0, 0, 2, 1 }, undealt = true },
	{ name = "golden_torizo", flag = "f_DefeatedGoldenTorizo", fact = "golden_torizo_defeated", kind = "objectives_minibosses", room = "norfair/golden_torizo", cells = { 0, 1, 2, 1 }, undealt = true },
	{ name = "bomb_torizo", flag = "f_DefeatedBombTorizo", fact = "bomb_torizo_defeated", kind = "objectives_chozos", room = "crateria/bomb_torizo", cells = { 0, 0, 1, 1 } },
	{ name = "bowling_statue", flag = "f_UsedBowlingStatue", fact = "bowling_statue_used", kind = "objectives_chozos", room = "wrecked_ship/bowling_alley", cells = { 4, 1, 1, 1 } },
	{ name = "acid_statue", flag = "f_UsedAcidChozoStatue", fact = "lower_norfair_acid_lowered", kind = "objectives_chozos", room = "norfair/acid_statue", cells = { 0, 0, 1, 1 } },
	{ name = "pit_room", flag = "f_ClearedPitRoom", fact = "pit_cleared", kind = "objectives_pirates", room = "crateria/pit", cells = { 0, 0, 3, 1 } },
	{ name = "mini_kraid_room", flag = "f_ClearedBabyKraidRoom", fact = "mini_kraid_cleared", kind = "objectives_pirates", room = "brinstar/mini_kraid", cells = { 0, 0, 6, 1 } },
	{ name = "plasma_room", flag = "f_ClearedPlasmaRoom", fact = "plasma_cleared", kind = "objectives_pirates", room = "maridia/plasma", cells = { 0, 0, 2, 1 } },
	{ name = "metal_pirates_room", flag = "f_ClearedMetalPiratesRoom", fact = "metal_pirates_cleared", kind = "objectives_pirates", room = "norfair/metal_pirates", cells = { 0, 0, 3, 1 } },
	{ name = "metroid_room_1", flag = "f_KilledMetroidRoom1", fact = "first_metroid_hall_cleared", kind = "objectives_metroids", room = "tourian/metroids1", cells = { 0, 0, 6, 1 }, undealt = true },
	{ name = "metroid_room_2", flag = "f_KilledMetroidRoom2", fact = "first_metroid_shaft_cleared", kind = "objectives_metroids", room = "tourian/metroids2", cells = { 0, 0, 1, 2 }, undealt = true },
	{ name = "metroid_room_3", flag = "f_KilledMetroidRoom3", fact = "second_metroid_hall_cleared", kind = "objectives_metroids", room = "tourian/metroids3", cells = { 0, 0, 6, 1 }, undealt = true },
	{ name = "metroid_room_4", flag = "f_KilledMetroidRoom4", fact = "second_metroid_shaft_cleared", kind = "objectives_metroids", room = "tourian/metroids4", cells = { 0, 0, 1, 2 }, undealt = true },
}
local ByName = {}
-- Every objective, by name, in the order they are listed.
Objectives.Names = {}
for at, objective in All do
	objective.order = at
	ByName[objective.name] = objective
	table.insert(Objectives.Names, objective.name)
end

-- What OBJECTIVES chooses from, in the order it steps through them: Map Rando's presets (data/presets/objectives).
Objectives.Choices = { "none", "bosses", "minibosses", "metroids", "chozos", "pirates", "random" }

local Presets = {
	none = {},
	bosses = { "kraid", "phantoon", "draygon", "ridley" },
	minibosses = { "spore_spawn", "crocomire", "botwoon", "golden_torizo" },
	metroids = { "metroid_room_1", "metroid_room_2", "metroid_room_3", "metroid_room_4" },
	chozos = { "golden_torizo", "bomb_torizo", "bowling_statue", "acid_statue" },
	pirates = { "pit_room", "mini_kraid_room", "plasma_room", "metal_pirates_room" },
}

-- How many objectives a game has whose choice gives any.
local InAGame = 4

-- The objectives a game of the choice has, by name, in the order they are listed; RANDOM's drawn by random.
function Objectives.of(choice: string, random): { string }
	if choice == "random" then
		local names = {}
		for _, objective in All do
			table.insert(names, objective.name)
		end
		Common.shuffle(names, random)
		local chosen = table.move(names, 1, InAGame, 1, {})
		table.sort(chosen, function(one, other)
			return ByName[one].order < ByName[other].order
		end)
		return chosen
	end
	local preset = Presets[choice]
	assert(preset, "\"" .. tostring(choice) .. "\" is no choice of objectives.")
	return table.clone(preset)
end

-- The flag of the world the logic raises as an objective is done.
function Objectives.flagOf(name: string): string
	return ByName[name].flag
end

-- The rooms, by their scenes, whose doors are dealt no colour where the objectives given are the game's.
function Objectives.undealtRooms(names: { string }): { [string]: boolean }
	local rooms = {}
	for _, name in names do
		if ByName[name].undealt then
			rooms[Common.sceneOf(ByName[name].room)] = true
		end
	end
	return rooms
end

-- The objectives given as the game's layout holds them, in their order: each done once play has recorded its fact.
function Objectives.laid(names: { string })
	local laid = {}
	for _, name in names do
		local objective = ByName[name]
		local left, top, across, down = table.unpack(objective.cells)
		local cells = {}
		for row = top, top + down - 1 do
			for column = left, left + across - 1 do
				table.insert(cells, Common.cell(column, row))
			end
		end
		table.insert(laid, { done = objective.fact, words = "objective_" .. name, kind = objective.kind, room = Common.sceneOf(objective.room), cells = cells })
	end
	return laid
end

return Objectives
