-- Makes a randomized world for a new game, once, as it is begun, as a job off the game's own thread: the rooms laid out on
-- a map drawn from the pool, the doors between areas shuffled and the items placed as the features chosen say, proven
-- finishable by the logic. As VARIA does, it tries again with a map drawn or the doors shuffled anew while a world will not
-- do, up to the settings' attempts; with the rooms and doors as authored it has one layout, and places the items again
-- while a fill will not do; and it stops at the settings' seconds of the processor's time whatever it is doing. It has its
-- own random numbers, and gives the game the world as a layout, which is all play reads of it.
local Common = require("randomizer/common.luau")
local Settings = require("randomizer/settings.luau")
local Logic = require("randomizer/logic.luau")
local Holdings = require("randomizer/holdings.luau")
local World = require("randomizer/world.luau")
local Traversal = require("randomizer/traversal.luau")
local Filler = require("randomizer/filler.luau")
local Objectives = require("randomizer/objectives.luau")
local Doors = require("randomizer/doors.luau")
local Escape = require("randomizer/escape.luau")
local Maps = require("randomizer/maps.luau")
local Areas = require("randomizer/areas.luau")

local Generate = {}

-- The settings of randomizer.json, at the difficulty chosen.
function Generate.settings(worker, difficulty: string)
	local settings = Settings.read(worker:read_data(Settings.File))
	assert(settings.skills[difficulty], "\"" .. tostring(difficulty) .. "\" is no difficulty.")
	settings.difficulty = difficulty
	settings.skill = settings.skills[difficulty]
	return settings
end

-- The world as authored: where each exit leads (to an exit, or false for nowhere), where each room lies, and the item
-- type at each place.
function Generate.authored(world)
	local leads, places, items = {}, {}, {}
	for _, exit in world.exits do
		leads[Common.exit(exit.room, exit.name)] = if exit.leads_to_room then Common.exit(exit.leads_to_room, exit.leads_to_exit) else false
	end
	for _, room in world.rooms do
		places[room.scene] = { area = room.area, x = room.map_x, y = room.map_y }
	end
	for _, item in world.item_places do
		items[item.place] = item.type
	end
	return leads, places, items
end

-- What each item type gives, by its data file, as a function.
function Generate.typeOf(world)
	local types = {}
	for _, type in world.item_types do
		types[type.file] = type
	end
	return function(file: string)
		local type = types[file]
		assert(type, "No item type of the world is " .. tostring(file) .. ".")
		return type
	end
end

-- The holdings of a player who holds every item of the world.
function Generate.everything(settings, items, typeOf)
	local all = {}
	for _, place in Common.keys(items) do
		table.insert(all, typeOf(items[place]))
	end
	return Holdings.starting(settings):with(all)
end

-- The world laid out as the game's layout writes it (mode:begin_game).
local function layout(world, leads, items, places, joinedAt, shapes, heads, clamps, objectives, escape)
	local laid = { leads = {}, items = {}, places = {}, joined_at = {}, shapes = {}, heads = heads, clamps = clamps, objectives = objectives, escape = escape }
	for _, exit in world.exits do
		local to = leads[Common.exit(exit.room, exit.name)]
		local toRoom, toExit
		if to then
			toRoom, toExit = Common.parts(to)
		end
		table.insert(laid.leads, { room = exit.room, exit = exit.name, to_room = toRoom, to_exit = toExit })
	end
	for _, place in Common.keys(items) do
		table.insert(laid.items, { place = place, type = items[place] })
	end
	for _, room in Common.keys(places) do
		local place = places[room]
		table.insert(laid.places, { room = room, area = place.area, map_x = place.x, map_y = place.y })
	end
	for _, area in Common.keys(joinedAt) do
		table.insert(laid.joined_at, { area = area, x = joinedAt[area].x, y = joinedAt[area].y })
	end
	for _, room in Common.keys(shapes) do
		table.insert(laid.shapes, { room = room, cells = shapes[room] })
	end
	return laid
end

-- The world the features chosen make of the authored one, its random numbers from the seed; nil when none could be made.
-- The features: items, whether the items are placed anew; rooms, how the rooms are laid out ("none", "map" or "areas");
-- objectives, what must be done before the way to Mother Brain opens (objectives.luau's choices); difficulty. It gives
-- { layout, rounds }: the world as the game's layout writes it, and the places of the items taken round by round in proving
-- it finishable.
function Generate.run(worker, chosen)
	local settings = Generate.settings(worker, chosen.difficulty)
	-- Its seconds are counted from here, as it begins, whatever else the worker has done.
	local began = worker:seconds_spent()
	local function spent(): boolean
		return worker:seconds_spent() - began > settings.seconds
	end
	local world = worker:world()
	local logic = Logic.read(worker:read_data(Settings.LogicFile))
	local rooms = chosen.rooms
	local pool = if rooms == "map" then Maps.read(worker:read_data(Settings.MapsFile)) else Maps.None
	assert(rooms ~= "map" or #pool.maps > 0, "MAP is chosen with no maps to draw from.")
	local times = Escape.read(worker:read_data(Settings.EscapeFile))
	local typeOf = Generate.typeOf(world)
	local random = worker:random(chosen.seed)
	local authoredLeads, authoredPlaces, authoredItems = Generate.authored(world)
	local everything = Generate.everything(settings, authoredItems, typeOf)
	local reachedAuthored = Traversal.of(World.ofLeads(logic, authoredLeads), everything, settings).places
	local objectives = Objectives.of(chosen.objectives, random)
	local laidAnew = rooms ~= "none"
	local rules = if rooms == "map" then Doors.rules(world) else nil
	local exits = {}
	for _, exit in world.exits do
		table.insert(exits, Common.exit(exit.room, exit.name))
	end
	local attempts = if laidAnew then settings.attempts else 1
	for _ = 1, attempts do
		if spent() then
			return nil
		end
		local map = if rooms == "map" then Maps.map(pool, random:below(#pool.maps) + 1) else nil
		local worldLeads = if map then Maps.leadsIn(map, exits) else authoredLeads
		local places = if map then Maps.placesOf(map) else authoredPlaces
		local leads = if rooms == "areas"
			then Areas.leads(logic, world, worldLeads, function(room)
				return places[room].area
			end, settings, everything, random)
			else worldLeads
		local function leadsTo(exit: string): string?
			return leads[exit] or nil
		end
		-- A world of MAP is dealt its doors' colours anew with each attempt, as Map Rando deals them (#4956).
		local dealt = if rules then Doors.deal(rules, leadsTo, settings.doors, random, Objectives.undealtRooms(objectives)) else nil
		local judged = World.ofLeads(logic, leads, dealt, objectives)
		local fits = true

		-- With the doors between areas shuffled on the authored map, every place a player holding everything reaches in the
		-- authored world must be reached in the one laid anew too, which must be finishable then. A world of MAP is held to
		-- what Map Rando holds its own to, its items placed, and may have rooms no player comes to.
		if rooms == "areas" then
			local reached = Traversal.of(judged, everything, settings)
			for place in reachedAuthored do
				if not reached.places[place] then
					fits = false
				end
			end
			fits = fits and reached.finishes
		end

		-- A world of MAP is given the time of its own escape, as Map Rando gives it; one whose ship Mother Brain's room does
		-- not lead to will not do.
		local escapeTime = nil
		if fits and rooms == "map" then
			escapeTime = Escape.hundredths(times, leadsTo, settings.skill)
			fits = escapeTime ~= nil
		end

		local items = authoredItems
		if fits and chosen.items then
			-- A world laid out anew gets one fill and the next attempt lays one out anew; the authored one is filled again.
			repeat
				items = Filler.fill(judged, authoredItems, typeOf, settings, random, spent)
			until items or laidAnew or spent()
		end

		if fits and items then
			local laid = table.clone(authoredItems)
			for place, type in items do
				laid[place] = type
			end
			local rounds = Traversal.rounds(judged, laid, typeOf, settings)
			if rounds then
				-- A world of MAP lies on one map, and is shown as one (#4928), and holds Samus across her screen as she
				-- comes in through a sand entry, as Map Rando does (#4948).
				local joinedAt = if rooms == "map" then Maps.offsets(world, leads, places, pool.shapes) else {}
				return {
					layout = layout(world, leads, laid, places, joinedAt, pool.shapes, if dealt then Doors.heads(world, dealt) else nil,
						if rooms == "map" then Maps.sandClamps() else nil, Objectives.laid(objectives), Escape.laid(escapeTime)),
					rounds = rounds,
				}
			end
		end
	end
	return nil
end

return Generate
