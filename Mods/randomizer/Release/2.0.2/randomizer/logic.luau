-- The randomizer's logic: every room of the world as nodes (its doors, its items, places between) and the ways from one
-- to another, each with what it requires; what leaving by each door requires with its room's own cap, and what opens a
-- cap of each colour; the flags reaching a node gives; where play begins and what finishes the game. It is read from
-- randomizer/logic.json, made from sm-json-data, and names only this game's rooms, exits and items.
--
-- The file's objects come to the code with no order, so a room's nodes are numbered as the code comes to them: its doors,
-- its items, its heated doors, its ways, its locks and where arrivals begin, each object by its keys in order. Its rooms are
-- in the order of their scenes.
local Common = require("randomizer/common.luau")
local Requirements = require("randomizer/requirements.luau")

local Logic = {}
Logic.__index = Logic

local Room = {}
Room.__index = Room

local function newRoom(scene: string)
	return setmetatable({
		scene = scene,
		nodes = {}, -- each node's number by its name
		names = {}, -- each node's name by its number
		links = {}, -- the ways from each node, by its number
		obstacles = {},
		flags = {},
		doors = {}, -- each door's exit, by its node
		items = {}, -- the place of each item whoever comes to its node takes, by the node
		locks = {}, -- what opening each locked door takes, by its node
		heated = {}, -- the doors it is hot at, by their nodes
		spawn = {}, -- the node someone arriving by each door that puts them elsewhere begins at, by the door's node
	}, Room)
end

-- The number of the node the logic names so, given it now if it has none; numbered from 1.
function Room:nodeOf(id: string): number
	local node = self.nodes[id]
	if not node then
		table.insert(self.names, id)
		node = #self.names
		self.nodes[id] = node
		self.links[node] = {}
	end
	return node
end

-- The ways from a node.
function Room:from(node: number)
	return self.links[node] or {}
end

-- The bit of what is cleared of the room that says a flag is raised on the way through it, from 0; nil for a flag
-- nothing in the room raises. They come after the obstacles' own.
function Room:bitOf(flag: string): number?
	local at = table.find(self.flags, flag)
	return if at then #self.obstacles + at - 1 else nil
end

-- The flags the bits of what is cleared say are raised.
function Room:flagsIn(cleared: number): { string }
	local raised = {}
	for at, flag in self.flags do
		if bit32.btest(cleared, bit32.lshift(1, #self.obstacles + at - 1)) then
			table.insert(raised, flag)
		end
	end
	return raised
end

-- The bit of the obstacle that is the door at the node standing open behind whoever came in by it, until the fight in the
-- room begins ("door_" and the node's name); nothing for any other door.
function Room:openBehind(node: number): number
	local bit = table.find(self.obstacles, "door_" .. self.names[node])
	return if bit then bit32.lshift(1, bit - 1) else 0
end

-- The place of every item of the room, those taken along a way with those at nodes.
function Room:itemPlaces(into: { [string]: boolean })
	for _, place in self.items do
		into[place] = true
	end
	for _, links in self.links do
		for _, link in links do
			for _, place in link.takes do
				into[place] = true
			end
		end
	end
end

local function fail(scene: string, why: string)
	error("The logic's room " .. scene .. " " .. why, 0)
end

local function readRoom(scene: string, written)
	local room = newRoom(scene)
	local function nodeOf(id: string): number
		return room:nodeOf(id)
	end
	for _, id in Common.keys(written.doors or {}) do
		room.doors[nodeOf(id)] = written.doors[id]
	end
	for _, id in Common.keys(written.items or {}) do
		room.items[nodeOf(id)] = written.items[id]
	end
	for _, obstacle in written.obstacles or {} do
		table.insert(room.obstacles, obstacle)
	end
	for _, id in written.heated or {} do
		room.heated[nodeOf(id)] = true
	end
	local function bits(names): number
		local cleared = 0
		for _, obstacle in names or {} do
			local bit = table.find(room.obstacles, obstacle)
			if not bit then
				fail(scene, "names an obstacle it has not, \"" .. obstacle .. "\"")
			end
			cleared = bit32.bor(cleared, bit32.lshift(1, bit - 1))
		end
		return cleared
	end
	for _, link in written.links or {} do
		if not link.from or not link.to or link.requires == nil then
			fail(scene, "has a way without its from, its to or what it requires")
		end
		local raises = {}
		for _, flag in link.sets or {} do
			table.insert(raises, flag)
			if not table.find(room.flags, flag) then
				table.insert(room.flags, flag)
			end
		end
		local clears = bits(link.clears)
		for _, flag in raises do
			clears = bit32.bor(clears, bit32.lshift(1, room:bitOf(flag) :: number))
		end
		local start = nodeOf(link.from)
		local asked = Requirements.overObjectives(Requirements.read(link.requires, room.obstacles, nodeOf), raises)
		local takes = {}
		for _, place in link.takes or {} do
			table.insert(takes, place)
		end
		table.insert(room.links[start], {
			to = nodeOf(link.to),
			requires = if link.drops then Requirements.farms(asked, Requirements.drops(link.drops)) else asked,
			clears = clears,
			resets = bits(link.resets),
			takes = takes,
			chargedAtStart = link.charged_at_start == true,
			chargedAtEnd = link.charged_at_end == true,
		})
	end
	for _, id in Common.keys(written.locks or {}) do
		room.locks[nodeOf(id)] = Requirements.read(written.locks[id], room.obstacles, nodeOf)
	end
	for _, id in Common.keys(written.spawn or {}) do
		room.spawn[nodeOf(id)] = nodeOf(written.spawn[id])
	end
	return room
end

-- The logic the table read from randomizer/logic.json gives.
function Logic.read(written)
	local rooms, byScene = {}, {}
	for _, scene in Common.keys(written.rooms or {}) do
		local room = readRoom(scene, written.rooms[scene])
		table.insert(rooms, room)
		byScene[scene] = #rooms
	end
	local start = written.start
	assert(start and start.room and start.node, "The logic gives no start: its room and node.")
	local startRoom = byScene[start.room]
	assert(startRoom, "The logic begins in a room it does not give, \"" .. start.room .. "\".")
	assert(written.goal ~= nil, "The logic gives no goal.")
	local openings, heatedOpenings = {}, {}
	for colour, opening in written.openings or {} do
		openings[colour] = Requirements.read(opening, {})
	end
	for colour, opening in written.heated_openings or {} do
		heatedOpenings[colour] = Requirements.read(opening, {})
	end
	local logic = setmetatable({
		rooms = rooms,
		start = { room = startRoom, node = rooms[startRoom]:nodeOf(start.node) },
		goal = Requirements.read(written.goal, {}),
		openings = openings,
		heatedOpenings = heatedOpenings,
		doorNodes = {}, -- each door's room and node, by the exit
		graphs = {}, -- the logic laid out for each difficulty, once
	}, Logic)
	for at, room in rooms do
		for node, exit in room.doors do
			logic.doorNodes[Common.exit(room.scene, exit)] = { room = at, node = node }
		end
	end
	return logic
end

-- What opening a cap of a colour ("red", "green", "yellow", "blue") takes, in a heated room or not: nothing of a blue one.
function Logic:opening(colour: string, heated: boolean)
	if colour == "blue" then
		return Requirements.Free
	end
	local opening = (if heated then self.heatedOpenings else self.openings)[colour]
	assert(opening, "The logic does not say what opens a " .. colour .. " door.")
	return opening
end

-- The room and node of a door, where the logic knows it.
function Logic:nodeOf(door: string)
	return self.doorNodes[door]
end

-- Whether it is hot at a door.
function Logic:isHeatedAt(door: string): boolean
	local at = self.doorNodes[door]
	return at ~= nil and self.rooms[at.room].heated[at.node] == true
end

-- Whether a door has a lock of its own.
function Logic:isLocked(door: string): boolean
	local at = self.doorNodes[door]
	return at ~= nil and self.rooms[at.room].locks[at.node] ~= nil
end

-- Whether someone who comes in by a door is at it, or has nothing to do to come to it.
function Logic:comesStraightBack(door: string): boolean
	local at = self.doorNodes[door]
	if not at then
		return false
	end
	local room = self.rooms[at.room]
	local arrival = room.spawn[at.node]
	if arrival == nil or arrival == at.node then
		return true
	end
	for _, link in room:from(arrival) do
		if link.to == at.node and link.requires.kind == "free" then
			return true
		end
	end
	return false
end

-- The place of every item the logic knows, in order.
function Logic:itemPlaces(): { string }
	local places = {}
	for _, room in self.rooms do
		room:itemPlaces(places)
	end
	return Common.sorted(places)
end

-- The room of the logic of a scene.
function Logic:room(scene: string)
	for _, room in self.rooms do
		if room.scene == scene then
			return room
		end
	end
	return nil
end

return Logic
