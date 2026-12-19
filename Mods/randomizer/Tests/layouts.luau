-- What the game's own checks of a randomizer game ask of the mod (Tests/Game/randomizer): what it lays, read from its own
-- code, so that no check writes the mod's data again.
local Common = require("randomizer/common.luau")
local Settings = require("randomizer/settings.luau")
local Generate = require("randomizer/generate.luau")
local Logic = require("randomizer/logic.luau")
local Objectives = require("randomizer/objectives.luau")
local Escape = require("randomizer/escape.luau")
local Maps = require("randomizer/maps.luau")

local Layouts = {}

-- Every objective, as the layout holds it, in their order.
function Layouts.objectives(_worker)
	return Objectives.laid(Objectives.Names)
end

-- The objectives of a choice of OBJECTIVES, drawn from the seed, as the layout holds them.
function Layouts.objectivesOf(worker, choice: string, seed: number)
	return Objectives.laid(Objectives.of(choice, worker:random(seed)))
end

-- The escape of a randomizer game not of MAP, as the layout holds it.
function Layouts.escape(_worker)
	return Escape.laid(nil)
end

-- The sand entries a world of MAP holds Samus across, as the layout holds them.
function Layouts.sandClamps(_worker)
	return Maps.sandClamps()
end

-- The world laid out as the pool's map numbered so (from 1) lays it, its items as authored, its areas each on a map of its
-- own or, joined, all on one, as the layout writes it.
function Layouts.map(worker, at: number, joined: boolean)
	local world = worker:world()
	local pool = Maps.read(worker:read_data(Settings.MapsFile))
	local exits = {}
	for _, exit in world.exits do
		table.insert(exits, Common.exit(exit.room, exit.name))
	end
	local map = Maps.map(pool, at)
	local leads, places = Maps.leadsIn(map, exits), Maps.placesOf(map)
	local _, _, items = Generate.authored(world)
	local laid = { leads = {}, items = {}, places = {}, shapes = {}, joined_at = {} }
	if joined then
		local offsets = Maps.offsets(world, leads, places, pool.shapes)
		for _, area in Common.keys(offsets) do
			table.insert(laid.joined_at, { area = area, x = offsets[area].x, y = offsets[area].y })
		end
	end
	for _, exit in world.exits do
		local to = leads[Common.exit(exit.room, exit.name)]
		local toRoom, toExit
		if to then
			toRoom, toExit = Common.parts(to)
		end
		table.insert(laid.leads, { room = exit.room, exit = exit.name, to_room = toRoom, to_exit = toExit })
	end
	for place, type in items do
		table.insert(laid.items, { place = place, type = type })
	end
	for room, place in places do
		table.insert(laid.places, { room = room, area = place.area, map_x = place.x, map_y = place.y })
	end
	for room, cells in pool.shapes do
		table.insert(laid.shapes, { room = room, cells = cells })
	end
	return laid
end

-- The places of the items the logic takes only past a lock of their node.
function Layouts.lockedItems(worker)
	local logic = Logic.read(worker:read_data(Settings.LogicFile))
	local locked = {}
	for _, room in logic.rooms do
		for node, place in room.items do
			if room.locks[node] then
				table.insert(locked, place)
			end
		end
	end
	table.sort(locked)
	return locked
end

-- Two numbers drawn by a way to play's chance given no seed, each of its own (mode:random()).
function Layouts.unseeded(_worker, mode)
	return mode:random():below(2147483647), mode:random():below(2147483647)
end

-- The function that makes a world, as the page runs it as a job (generate.luau).
function Layouts.generator(_worker)
	return Generate.run
end

return Layouts
