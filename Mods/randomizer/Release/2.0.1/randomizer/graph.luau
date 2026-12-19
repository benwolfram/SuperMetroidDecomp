-- The logic laid out for one difficulty: every place a player can be at, a node of a room with what of the room is cleared
-- and which of its flags they have just raised, and the ways from each to others, with what is settled already taken out of
-- what they ask. A door opened is a place of its own, beside the door's, from which the player goes on through it or stays.
-- Places and doors are numbered from 1.
local Common = require("randomizer/common.luau")
local Requirements = require("randomizer/requirements.luau")

local Graph = {}

local band, bor, bnot = bit32.band, bit32.bor, bit32.bnot

local function key(room: number, node: number, cleared: number): number
	return (room * 4096 + node) * 256 + cleared
end

-- The logic laid out for a skill.
function Graph.lay(logic, skill)
	local graph = {
		count = 0,
		rooms = {}, -- the room each place is in, by its number in the logic
		onward = {}, -- the ways on from each place: { to, requires, chargedAtStart, chargedAtEnd }
		back = {}, -- the ways to each place, gone backwards
		flags = {}, -- the flags raised on the way through the room to each place
		items = {}, -- the items taken at each place
		doorAt = {}, -- the door opened at each place, by its number; 0 for none
		doors = {}, -- every door of the logic, as an exit
		arrivals = {}, -- the place someone who comes in by each door is at
		doorOf = {}, -- each door's number, by its exit
		opened = {}, -- the places where each door has been opened
	}
	local places, toLay = {}, {}

	local function newPlace(room: number, cleared: number, items)
		graph.count += 1
		local place = graph.count
		graph.rooms[place] = room
		graph.onward[place] = {}
		graph.back[place] = {}
		graph.flags[place] = logic.rooms[room]:flagsIn(cleared)
		graph.items[place] = items
		graph.doorAt[place] = 0
		return place
	end

	local function placeOf(room: number, node: number, cleared: number): number
		local spot = key(room, node, cleared)
		local place = places[spot]
		if place then
			return place
		end
		local item = logic.rooms[room].items[node]
		place = newPlace(room, cleared, if item then { item } else {})
		places[spot] = place
		table.insert(toLay, { room = room, node = node, cleared = cleared, place = place })
		return place
	end

	local function join(from: number, to: number, requires, chargedAtStart: boolean, chargedAtEnd: boolean)
		table.insert(graph.onward[from], { to = to, requires = requires, chargedAtStart = chargedAtStart, chargedAtEnd = chargedAtEnd })
		table.insert(graph.back[to], { to = from, requires = requires, chargedAtStart = chargedAtStart, chargedAtEnd = chargedAtEnd })
	end

	graph.start = placeOf(logic.start.room, logic.start.node, 0)
	for at, room in logic.rooms do
		for node = 1, #room.names do
			local exit = room.doors[node]
			if exit then
				local door = Common.exit(room.scene, exit)
				table.insert(graph.doors, door)
				graph.doorOf[door] = #graph.doors
				table.insert(graph.arrivals, placeOf(at, room.spawn[node] or node, room:openBehind(node)))
				table.insert(graph.opened, {})
			end
		end
	end

	-- Lays the ways from a place, and the places they come to.
	local laid = 1
	while laid <= #toLay do
		local spot = toLay[laid]
		laid += 1
		local room = logic.rooms[spot.room]
		local known = { skill = skill, room = room, cleared = spot.cleared }
		for _, link in room:from(spot.node) do
			local requires = link.requires:knowing(known)
			local cleared = band(bor(spot.cleared, link.clears), bnot(link.resets))
			local stays = link.to == spot.node and cleared == spot.cleared
			if requires.kind ~= "never" and not (stays and #link.takes == 0 and requires.kind == "free") then
				local to = placeOf(spot.room, link.to, cleared)
				if #link.takes > 0 then
					local taking = newPlace(spot.room, cleared, link.takes)
					join(taking, to, Requirements.Free, link.chargedAtEnd, link.chargedAtEnd)
					to = taking
				end
				join(spot.place, to, requires, link.chargedAtStart, link.chargedAtEnd)
			end
		end
		local exit = room.doors[spot.node]
		if exit then
			local opens = Requirements.doorOpened(spot.node, false):knowing(known)
			local opened = newPlace(spot.room, spot.cleared, {})
			local door = graph.doorOf[Common.exit(room.scene, exit)]
			graph.doorAt[opened] = door
			table.insert(graph.opened[door], opened)
			join(spot.place, opened, opens, false, false)
			join(opened, spot.place, Requirements.Free, false, false)
		end
	end
	return graph
end

return Graph
