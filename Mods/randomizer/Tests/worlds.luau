-- Checks of the worlds the randomizer makes (generate.luau): each finishable, holding the world's own items, and laid as the
-- game reads a layout.
local Expect = require("tests/expect.luau")
local Common = require("randomizer/common.luau")
local Settings = require("randomizer/settings.luau")
local Generate = require("randomizer/generate.luau")
local Logic = require("randomizer/logic.luau")
local World = require("randomizer/world.luau")
local Traversal = require("randomizer/traversal.luau")
local Filler = require("randomizer/filler.luau")
local Areas = require("randomizer/areas.luau")
local Doors = require("randomizer/doors.luau")
local Maps = require("randomizer/maps.luau")
local Escape = require("randomizer/escape.luau")

local Checks = {}

-- How many of each item type places and their items hold.
local function counted(items): { [string]: number }
	local counts = {}
	for _, item in items do
		counts[item.type] = (counts[item.type] or 0) + 1
	end
	return counts
end

-- Where each exit leads in a layout: to the exit, or false for nowhere.
local function leadsOf(layout)
	local leads = {}
	for _, lead in layout.leads do
		leads[Common.exit(lead.room, lead.exit)] = if lead.to_room then Common.exit(lead.to_room, lead.to_exit) else false
	end
	return leads
end

-- The item type at each place of a layout.
local function itemsOf(layout)
	local items = {}
	for _, item in layout.items do
		items[item.place] = item.type
	end
	return items
end

local function expectTheWorldsOwnItems(worker, layout)
	local world = worker:world()
	local authored, laid = counted(world.item_places), counted(layout.items)
	for _, type in Common.keys(authored) do
		Expect.equal(authored[type], laid[type] or 0, type .. ": how many the world holds")
	end
	Expect.equal(#world.item_places, #layout.items, "the places items lie")
end

local function expectFinishable(worker, layout, what: string)
	local settings = Generate.settings(worker, "easy")
	local logic = Logic.read(worker:read_data(Settings.LogicFile))
	local rounds = Traversal.rounds(World.ofLeads(logic, leadsOf(layout)), itemsOf(layout), Generate.typeOf(worker:world()), settings)
	Expect.isTrue(rounds ~= nil, what .. " is finishable")
end

-- A world of items placed anew is made: it holds the world's own items, some of them elsewhere, every door leads as
-- authored, and it is finishable.
function Checks.a_world_of_items_placed_anew_is_finishable_and_holds_the_worlds_own_items(worker)
	local made = Generate.run(worker, { items = true, rooms = "none", objectives = "none", difficulty = "easy", seed = 1 })
	Expect.isTrue(made ~= nil, "a world of items placed anew is made")
	expectTheWorldsOwnItems(worker, made.layout)
	local world = worker:world()
	local authoredLeads, _, authoredItems = Generate.authored(world)
	local moved = false
	for place, type in itemsOf(made.layout) do
		moved = moved or authoredItems[place] ~= type
	end
	Expect.isTrue(moved, "some item lies elsewhere")
	for exit, to in leadsOf(made.layout) do
		Expect.equal(authoredLeads[exit], to, exit .. " leads as authored")
	end
	expectFinishable(worker, made.layout, "the world")
end

-- The doors between areas shuffled, with the items placed anew: only they lead elsewhere, each both ways to another of its
-- kind facing the other way, none of an area kept as it is, and the world is finishable.
function Checks.a_world_of_areas_joins_each_door_between_areas_to_another_of_its_kind_both_ways(worker)
	local made = Generate.run(worker, { items = true, rooms = "areas", objectives = "none", difficulty = "easy", seed = 2 })
	Expect.isTrue(made ~= nil, "a world of shuffled areas is made")
	local world = worker:world()
	local settings = Generate.settings(worker, "easy")
	local authored, places = Generate.authored(world)
	local leads = leadsOf(made.layout)
	local doors, crossings = {}, {}
	for _, exit in world.exits do
		doors[Common.exit(exit.room, exit.name)] = exit
	end
	for _, pair in Areas.Crossings do
		crossings[pair[1]], crossings[pair[2]] = true, true
	end
	local opposite = { right = "left", left = "right", up = "down", down = "up" }
	local kept = Common.set(settings.keptAreas)
	local moved = 0
	for door, exit in doors do
		local was = authored[door]
		if exit.way and leads[door] ~= was and was and authored[was] == door then
			moved += 1
			Expect.isTrue(crossings[door] == true, door .. " leads elsewhere, and is no door between areas")
			local to = leads[door]
			Expect.isTrue(to ~= false, door .. " leads nowhere")
			Expect.equal(door, leads[to], to .. " leads back")
			Expect.equal(opposite[exit.way], doors[to].way, door .. " meets " .. to .. ", which faces the other way")
			Expect.isFalse(kept[places[exit.room].area] == true, door .. " is of an area kept as it is")
		end
	end
	Expect.isTrue(moved > 0, "some door between areas leads elsewhere")
	expectFinishable(worker, made.layout, "the world")
end

-- A world of MAP, with the items placed anew: its rooms lie as a map of the pool puts them, some of them on another area's
-- map than their own, and it is proven finishable. Its doors are dealt Map Rando's colours, both doors of a pair the same
-- and remembered as one (#4956); its escape is timed as Map Rando times it; and it lies on one map, every area of Zebes
-- joined in it (#4928). Samus is held across her screen through the sand entries (#4948).
function Checks.a_world_of_map_lays_the_rooms_as_a_map_of_the_pool_and_is_finishable(worker)
	local made = Generate.run(worker, { items = true, rooms = "map", objectives = "none", difficulty = "easy", seed = 3 })
	Expect.isTrue(made ~= nil, "a world of MAP is made")
	local layout = made.layout
	local world = worker:world()
	local pool = Maps.read(worker:read_data(Settings.MapsFile))
	local laid = {}
	for _, place in layout.places do
		laid[place.room] = place
	end
	local asAMap = false
	for at = 1, #pool.maps do
		local map = Maps.map(pool, at)
		local all = true
		for room, place in Maps.placesOf(map) do
			local there = laid[room]
			if there.area ~= place.area or there.map_x ~= place.x or there.map_y ~= place.y then
				all = false
				break
			end
		end
		if all then
			asAMap = true
			break
		end
	end
	Expect.isTrue(asAMap, "the rooms lie as a map of the pool puts them")
	local elsewhere = false
	for _, room in world.rooms do
		elsewhere = elsewhere or laid[room.scene].area ~= room.area
	end
	Expect.isTrue(elsewhere, "some room lies on another area's map")
	Expect.isTrue(#made.rounds > 0, "the world is proven finishable")
	expectTheWorldsOwnItems(worker, layout)

	local heads, leads = {}, leadsOf(layout)
	for _, head in layout.heads do
		heads[Common.exit(head.room, head.exit)] = head
	end
	local coloured = 0
	for door, head in heads do
		if #head.remembered_as > 0 and not head.scene_holds then
			coloured += 1
			local to = leads[door]
			Expect.isTrue(to ~= false, door .. " is dealt a colour and leads nowhere")
			local other = heads[to]
			Expect.isTrue(other ~= nil, to .. ", across from " .. door .. ", is dealt no cap")
			Expect.equal(head.remembered_as, other.remembered_as, door .. " and " .. to .. " are remembered as one")
			Expect.equal(Doors.colourOf(head.data_file), Doors.colourOf(other.data_file), door .. " and " .. to .. " are one colour")
		end
	end
	Expect.isTrue(coloured > 0, "some doors are dealt a colour")

	local times = Escape.read(worker:read_data(Settings.EscapeFile))
	Expect.equal(Escape.hundredths(times, function(exit)
		return leads[exit] or nil
	end, Generate.settings(worker, "easy").skill), layout.escape.time, "the escape's time")

	local zebes, joined = {}, {}
	for _, room in world.rooms do
		if #room.area > 0 and room.area ~= "ceres" then
			zebes[room.area] = true
		end
	end
	for _, area in layout.joined_at do
		joined[area.area] = true
	end
	Expect.equal(table.concat(Common.sorted(zebes), ","), table.concat(Common.sorted(joined), ","), "the areas joined in one map")
	Expect.equal(10, #layout.clamps, "the sand entries Samus is held across")
end

-- Every map of the pool joins into one map of the world (#4928): its doors joined across areas agree where each area of
-- Zebes lies on it, and every area of Zebes is joined.
function Checks.every_map_of_the_pool_joins_into_one_map_of_the_world(worker)
	local world = worker:world()
	local pool = Maps.read(worker:read_data(Settings.MapsFile))
	local exits, zebes = {}, {}
	for _, exit in world.exits do
		table.insert(exits, Common.exit(exit.room, exit.name))
	end
	for _, room in world.rooms do
		if #room.area > 0 and room.area ~= "ceres" then
			zebes[room.area] = true
		end
	end
	local areas = table.concat(Common.sorted(zebes), ",")
	for at = 1, #pool.maps do
		local map = Maps.map(pool, at)
		local ok, joined = pcall(Maps.offsets, world, Maps.leadsIn(map, exits), Maps.placesOf(map), pool.shapes)
		Expect.isTrue(ok, "map " .. at .. " joins into one map: " .. tostring(joined))
		Expect.equal(areas, table.concat(Common.keys(joined), ","), "on map " .. at .. " the areas joined")
	end
end

-- The first worlds made over the maps of the pool, each with its doors dealt, are whole: every item of the world placed
-- once, and the game finished by a player taking what they come to (#5009). Most tries are thrown away, as Map Rando
-- throws its own: some one in twenty is made.
function Checks.worlds_of_map_are_filled_whole_and_finishable(worker)
	local world = worker:world()
	local settings = Generate.settings(worker, "easy")
	local logic = Logic.read(worker:read_data(Settings.LogicFile))
	local pool = Maps.read(worker:read_data(Settings.MapsFile))
	local rules = Doors.rules(world)
	local typeOf = Generate.typeOf(world)
	local _, _, items = Generate.authored(world)
	local exits = {}
	for _, exit in world.exits do
		table.insert(exits, Common.exit(exit.room, exit.name))
	end
	local wanted, made = 3, 0
	local began = worker:seconds_spent()
	for at = 1, #pool.maps do
		local map = Maps.map(pool, at)
		if made >= wanted then
			break
		end
		local random = worker:random(at)
		local leads = Maps.leadsIn(map, exits)
		local function leadsTo(exit)
			return leads[exit] or nil
		end
		local judged = World.ofLeads(logic, leads, Doors.deal(rules, leadsTo, settings.doors, random, {}))
		local laid = Filler.fill(judged, items, typeOf, settings, random, function()
			return worker:seconds_spent() - began > settings.seconds
		end)
		if laid then
			made += 1
			local placed = {}
			for place, type in laid do
				table.insert(placed, { place = place, type = type })
			end
			local inLogic = {}
			for _, place in logic:itemPlaces() do
				table.insert(inLogic, { place = place, type = items[place] })
			end
			local want, have = counted(inLogic), counted(placed)
			for _, type in Common.keys(want) do
				Expect.equal(want[type], have[type] or 0, "on map " .. at .. ", " .. type .. ": how many are placed")
			end
			Expect.isTrue(Traversal.rounds(judged, laid, typeOf, settings) ~= nil, "the world of map " .. at .. " is finishable")
		end
	end
	Expect.equal(wanted, made, "the worlds filled")
end

return Checks
