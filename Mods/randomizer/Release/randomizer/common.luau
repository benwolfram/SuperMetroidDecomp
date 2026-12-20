-- What the randomizer's files share: sets, keys in order, exits written as text, and chance drawn from the game's random.
local Common = {}

-- An exit, written as its room's scene and its name with a bar between them, as the game writes one.
function Common.exit(room: string, name: string): string
	return room .. "|" .. name
end

-- The room and the name of an exit written as Common.exit writes it.
function Common.parts(exit: string): (string, string)
	local bar = string.find(exit, "|", 1, true)
	assert(bar, exit .. " is no exit: a room and an exit's name, parted by \"|\"")
	return string.sub(exit, 1, bar - 1), string.sub(exit, bar + 1)
end

-- The folder the rooms' scenes are in and the ending of one, which the maps' names of rooms leave out.
local RoomsFolder, SceneEnding = "rooms/", ".room"

-- The scene of the room the maps name so ("crateria/landing_site").
function Common.sceneOf(room: string): string
	return RoomsFolder .. room .. SceneEnding
end

-- The name the maps give the room of a scene.
function Common.nameOf(scene: string): string
	assert(string.sub(scene, 1, #RoomsFolder) == RoomsFolder and string.sub(scene, -#SceneEnding) == SceneEnding, scene .. " is no room of the rooms' folder")
	return string.sub(scene, #RoomsFolder + 1, -#SceneEnding - 1)
end

-- The exit the maps write as "room|exit", the room by its short name.
function Common.mapExit(written: string): string
	local room, name = Common.parts(written)
	assert(#room > 0 and #name > 0, "\"" .. written .. "\" is not a room's name and an exit's, parted by \"|\"")
	return Common.exit(Common.sceneOf(room), name)
end

-- A set of the values of a list.
function Common.set(list: { any }): { [any]: boolean }
	local set = {}
	for _, value in list do
		set[value] = true
	end
	return set
end

-- A copy of a set.
function Common.copy(set: { [any]: any }): { [any]: any }
	local copy = {}
	for key, value in set do
		copy[key] = value
	end
	return copy
end

-- How many keys a table has.
function Common.count(set: { [any]: any }): number
	local count = 0
	for _ in set do
		count += 1
	end
	return count
end

-- The keys of a table, in order.
function Common.keys(map: { [any]: any }): { any }
	local keys = {}
	for key in map do
		table.insert(keys, key)
	end
	table.sort(keys)
	return keys
end

-- The keys of a set that are set, in order.
function Common.sorted(set: { [any]: boolean }): { any }
	local list = {}
	for key, on in set do
		if on then
			table.insert(list, key)
		end
	end
	table.sort(list)
	return list
end

-- Shuffles a list in place by the game's random.
function Common.shuffle(list: { any }, random)
	for at = #list, 2, -1 do
		local other = random:below(at) + 1
		list[at], list[other] = list[other], list[at]
	end
end

-- Where the value is in a list; nil where it is not.
function Common.indexOf(list: { any }, value: any): number?
	for at, each in list do
		if each == value then
			return at
		end
	end
	return nil
end

-- A cell of a map, as the game writes one.
function Common.cell(x: number, y: number)
	return { x = x, y = y }
end

-- The cells a room takes, as the maps write them: rows of "#" taken and "." not, parted by "/".
function Common.readCells(written: string)
	local cells = {}
	local y = 0
	for row in string.gmatch(written .. "/", "([^/]*)/") do
		for x = 1, #row do
			local c = string.sub(row, x, x)
			if c == "#" then
				table.insert(cells, Common.cell(x - 1, y))
			else
				assert(c == ".", "\"" .. written .. "\" is not a room's cells, rows of \"#\" and \".\" parted by \"/\"")
			end
		end
		y += 1
	end
	assert(#cells > 0, "\"" .. written .. "\" writes a room that takes no cell")
	return cells
end

return Common
