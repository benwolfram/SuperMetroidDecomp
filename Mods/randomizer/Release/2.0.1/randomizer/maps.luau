-- The maps MAP draws from (#4886), randomizer/maps.json, made ahead of time by the map maker (Mods/randomizer/Tools/MapMaker)
-- as Map Rando makes its own: each puts every room of the world on the map of an area, any area, and says where every
-- exit leads; a door it joins to none leads nowhere, and the room walls it up. Rooms are named short in it, by their
-- scenes' paths within the rooms' folder without ".room" ("crateria/landing_site"). And where each area of a world of MAP
-- lies on the one map its rooms were laid on (#4928), and the sand entries a world of MAP holds Samus across (#4948).
--
-- The file names every room, area and exit once (rooms, areas, exits) and writes each map as one line of text that numbers
-- them by where they stand in those, from 0 (the map maker's MapPool says how): only the map drawn is read out of its line.
local Common = require("randomizer/common.luau")

local Maps = {}

-- The pool the table read from randomizer/maps.json gives: its maps, each still its line of text (Maps.map reads one),
-- the rooms, areas and exits they number, and the cells each room takes on them that takes others than its scene gives
-- it, by the room's scene.
function Maps.read(written)
	assert(written.maps and #written.maps > 0, "It gives no maps for MAP to draw from.")
	local shapes = {}
	for room, cells in written.shapes or {} do
		shapes[Common.sceneOf(room)] = Common.readCells(cells)
	end
	return { maps = written.maps, rooms = written.rooms, areas = written.areas, exits = written.exits, shapes = shapes }
end

-- No pool: the shapes of none.
Maps.None = { maps = {}, rooms = {}, areas = {}, exits = {}, shapes = {} }

-- The map numbered so (from 1) of the pool: where every room lies, each written as the game writes a room's place
-- ("area|column|row"), by its name (places); and where every exit that leads anywhere leads, by its name, each an exit
-- named as its room's name and its own parted by "|" (leads).
function Maps.map(pool, at: number)
	local written = pool.maps[at]
	assert(written, "The pool has no map " .. tostring(at) .. ".")
	local placesWritten, leadsWritten = string.match(written, "^([^;]*);([^;]*)$")
	assert(placesWritten, "A map of the pool is not its places and its leads parted by \";\".")
	local placed, led = string.split(placesWritten, "/"), string.split(leadsWritten, "/")
	assert(#placed == #pool.rooms and #led == #pool.exits,
		"A map of the pool places " .. #placed .. " rooms of " .. #pool.rooms .. " and leads " .. #led .. " exits of " .. #pool.exits .. ".")
	local places, leads = {}, {}
	for room, place in placed do
		if #place > 0 then
			local area, x, y = string.match(place, "^(%d+),(-?%d+),(-?%d+)$")
			assert(area, "\"" .. place .. "\" is not a room's area, column and row parted by \",\".")
			places[pool.rooms[room]] = pool.areas[(tonumber(area) :: number) + 1] .. "|" .. x .. "|" .. y
		end
	end
	for exit, to in led do
		if #to > 0 then
			leads[pool.exits[exit]] = pool.exits[(tonumber(to) :: number) + 1]
		end
	end
	return { places = places, leads = leads }
end

-- Where every exit of the world leads on a map of the pool: to the exit, or false for nowhere.
function Maps.leadsIn(map, exits: { string })
	local leads = {}
	for _, exit in exits do
		leads[exit] = false
	end
	for from, to in map.leads do
		local exit = Common.mapExit(from)
		assert(leads[exit] ~= nil, "A map of the pool names the exit " .. exit .. ", which the world has not.")
		leads[exit] = Common.mapExit(to)
	end
	return leads
end

-- Where every room lies on a map of the pool, by its scene: { area, x, y }, as the game writes a room's place
-- ("area|column|row").
function Maps.placesOf(map)
	local places = {}
	for room, written in map.places do
		local area, x, y = string.match(written, "^([^|]*)|(-?%d+)|(-?%d+)$")
		assert(area, "\"" .. written .. "\" is not a room's place written as its area, column and row with bars between them.")
		places[Common.sceneOf(room)] = { area = area, x = tonumber(x) :: number, y = tonumber(y) :: number }
	end
	return places
end

-- Where the whole map's cells begin, as each area's own map leaves room for the HUD's map about its edges.
local FirstX, FirstY = 2, 1

-- The room the gunship stands in, whose area the one map is begun from, and Ceres, laid apart, which is not joined.
local GunshipRoom, Ceres = "rooms/crateria/landing_site.room", "ceres"

local Steps = { right = { 1, 0 }, left = { -1, 0 }, down = { 0, 1 }, up = { 0, -1 } }

-- The cells a room takes in a world of the shapes given: its own where they say nothing of it.
local function shapeOf(rooms, shapes, room: string)
	return shapes[room] or rooms[room].cells
end

-- Where each area of Zebes lies on the one map of the world (mode:world()) whose exits lead as leads says and whose rooms
-- lie as places says, taking the cells shapes says: how far its own map's cells are moved there, { x, y }. The pool's maps
-- lay every room of Zebes on one map, part it into the six areas, and keep each area's rooms where they lie on its own
-- area's map; where each area lay on the whole is found again from the doors joined across areas: two doors joined lead
-- to each other, and each lies at the cell of the map one step the way it leaves from the other's. A door's cell is the
-- one it is left from where the pool gives shapes, and otherwise the one its place is in; an elevator's, the end of its
-- room's shaft. Doors that do not lead to each other join nothing here.
function Maps.offsets(world, leads, places, shapes)
	local rooms, doors = {}, {}
	for _, room in world.rooms do
		rooms[room.scene] = room
	end
	for _, exit in world.exits do
		if exit.way then
			doors[Common.exit(exit.room, exit.name)] = exit
		end
	end
	local shaped = next(shapes) ~= nil

	-- The cell of its room's map, from the room's top-left one, that a door joins the next room at.
	local function endCell(door, elevator: boolean): (number, number)
		local cell = if shaped then door.left_from else door.cell_at
		if not elevator then
			return cell.x, cell.y
		end
		local least, most
		for _, own in shapeOf(rooms, shapes, door.room) do
			if own.x == cell.x then
				least = if least then math.min(least, own.y) else own.y
				most = if most then math.max(most, own.y) else own.y
			end
		end
		assert(least, "The elevator " .. door.room .. "|" .. door.name .. "'s room has no cell of its map in its column " .. cell.x .. ".")
		return cell.x, if door.way == "down" then most else least
	end

	-- Each pair of doors joined across areas says how far the one area lies from the other.
	local apart = {}
	for _, from in Common.keys(leads) do
		local partner = leads[from]
		local door, other = doors[from], partner and doors[partner]
		if door and other and leads[partner] == from then
			local here, there = places[door.room], places[other.room]
			if here.area ~= there.area and #here.area > 0 and #there.area > 0 then
				local elevator = (door.way == "down" or door.way == "up") and (door.samus_step == 0 or other.samus_step == 0)
				local hx, hy = endCell(door, elevator)
				local tx, ty = endCell(other, elevator)
				local step = Steps[door.way]
				table.insert(apart, { from = here.area, to = there.area, x = here.x + hx + step[1] - there.x - tx, y = here.y + hy + step[2] - there.y - ty, door = from })
			end
		end
	end

	local first = places[GunshipRoom].area
	local offsets = { [first] = { x = 0, y = 0 } }
	local reached = { first }
	local at = 1
	while at <= #reached do
		local area = reached[at]
		at += 1
		for _, each in apart do
			if each.from == area then
				local x, y = offsets[area].x + each.x, offsets[area].y + each.y
				local placed = offsets[each.to]
				if placed then
					assert(placed.x == x and placed.y == y, "The door " .. each.door .. " places the area " .. each.to .. " at " .. x .. "," .. y
						.. " on the one map, where another door joined to it placed it at " .. placed.x .. "," .. placed.y .. ".")
				else
					offsets[each.to] = { x = x, y = y }
					table.insert(reached, each.to)
				end
			end
		end
	end

	local zebes = {}
	for _, place in places do
		if #place.area > 0 and place.area ~= Ceres then
			zebes[place.area] = true
		end
	end
	for _, area in Common.sorted(zebes) do
		assert(offsets[area], "The area " .. area .. " is joined by no door to the map of the area " .. first .. ".")
	end

	-- The whole begins where an area's own map's cells do.
	local leastX, leastY = math.huge, math.huge
	for room, place in places do
		local offset = offsets[place.area]
		if offset then
			for _, cell in shapeOf(rooms, shapes, room) do
				leastX = math.min(leastX, place.x + cell.x + offset.x)
				leastY = math.min(leastY, place.y + cell.y + offset.y)
			end
		end
	end
	local joined = {}
	for area in zebes do
		joined[area] = { x = offsets[area].x + FirstX - leastX, y = offsets[area].y + FirstY - leastY }
	end
	return joined
end

-- Each sand entry, with the least and most X Map Rando lets Samus arrive at through it, in its room's pixels
-- (clamp_samus_position of rust/maprando/src/patch.rs; its door ASM, clamp_sand of patches/src/sand_clamp.asm, clamps the
-- low byte of her X, her place within her screen, into them, and touches none of her subpixels). The doors are Map Rando's,
-- named by the room geometry's door pointers (room_geometry.json).
local SandEntries = {
	{ "east_sand_hole", "FromEastAqueductQuicksandToEastSandHole", 0x65, 0x9B },
	{ "west_sand_hole", "FromWestAqueductQuicksandToWestSandHole", 0x165, 0x19B },
	{ "west_sand_hall", "FromWestSandHoleToWestSandHall", 0x265, 0x29B },
	{ "east_sand_hall", "FromEastSandHoleToEastSandHall", 0x165, 0x19B },
	{ "plasma_beach_quicksand", "FromBugSandHoleToPlasmaBeachQuicksand", 0x45, 0xBB },
	{ "butterfly", "FromPlasmaBeachQuicksandToButterfly", 0x65, 0x9B },
	{ "botwoon_quicksand", "FromBotwoonEnergyTankToBotwoonQuicksandLeft", 0x85, 0xDB },
	{ "botwoon_quicksand", "FromBotwoonEnergyTankToBotwoonQuicksandRight", 0x125, 0x19B },
	{ "below_botwoon_energy_tank", "FromBotwoonQuicksandToBelowBotwoonEnergyTankLeft", 0x265, 0x2BB },
	{ "below_botwoon_energy_tank", "FromBotwoonQuicksandToBelowBotwoonEnergyTankRight", 0x345, 0x3BB },
}

-- Each sand entry, as the layout holds Samus arriving through it: the low bytes of its least and most X, as clamp_sand
-- compares them. A world of MAP lays them.
function Maps.sandClamps()
	local clamps = {}
	for _, entry in SandEntries do
		table.insert(clamps, { room = Common.sceneOf("maridia/" .. entry[1]), exit = entry[2], least = bit32.band(entry[3], 0xFF), most = bit32.band(entry[4], 0xFF) })
	end
	return clamps
end

return Maps
