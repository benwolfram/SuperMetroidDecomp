-- Shuffles the doors between areas, as VARIA's area randomizer does: the pairs of doors VARIA has between its areas are
-- parted, and each door is joined anew to another of its kind, a door Samus leaves by going right to one she leaves by
-- going left, one up to one down. It shuffles the authored world, as ROOM RANDOMIZE's AREAS; never a world of MAP, whose
-- doors between areas are those laid touching the room they lead to (#4930). The doors of the areas the settings keep as
-- they are, and every door within an area, stay as they were; a further block of a door's own doorway follows the door.
--
-- While a player holding everything does not reach every room, two pairs of a kind trade partners, a door reached taking
-- one that is not, as the maps of the pool are repaired as they are made: many doors between areas are passable one way
-- alone, and a pairing at random may leave rooms no player reaches.
local Common = require("randomizer/common.luau")
local World = require("randomizer/world.luau")
local Traversal = require("randomizer/traversal.luau")

local Areas = {}

-- The pairs of doors between areas, VARIA's own (its vanillaTransitions, #5051), as they lead in the authored world. Its
-- areas are parted by how the world plays and not by the maps: both doors of a pair may be on one map, as the Green
-- Pirates Shaft's to the hallway before Tourian is, and an elevator from one map to another is in none.
local Crossings = {
	{ "crateria/lower_mushrooms|ToGreenBrinstarElevator", "crateria/green_brinstar_elevator|ToLowerMushrooms" },
	{ "brinstar/morph_ball|ToGreenHillZone", "brinstar/green_hill_zone|ToMorphBall" },
	{ "crateria/moat|ToWestOcean", "crateria/west_ocean|ToMoat" },
	{ "crateria/crateria_kihunter|ToRedBrinstarElevator", "crateria/red_brinstar_elevator|ToCrateriaKihunter" },
	{ "brinstar/noob_bridge|ToRedTower", "brinstar/red_tower|ToNoobBridge" },
	{ "crateria/crab_maze|ToForgottenHighwayElbow", "crateria/forgotten_highway_elbow|ToCrabMaze" },
	{ "norfair/kronic_boost|ToLavaDive", "norfair/lava_dive|ToKronicBoost" },
	{ "norfair/crocomire_speedway|ToCrocomire", "norfair/crocomire|ToCrocomireSpeedway" },
	{ "norfair/three_musketeers|ToSingleChamber", "norfair/single_chamber|ToThreeMusketeers" },
	{ "brinstar/warehouse_entrance|ToEastTunnel", "maridia/east_tunnel|ToWarehouseEntrance" },
	{ "maridia/east_tunnel|ToCrabHole", "maridia/crab_hole|ToEastTunnel" },
	{ "brinstar/caterpillar|ToRedFish", "maridia/red_fish|ToCaterpillar" },
	{ "maridia/glass_tunnel|ToMainStreet", "maridia/main_street|ToGlassTunnel" },
	{ "crateria/green_pirates_shaft|ToStatuesHallway", "crateria/statues_hallway|ToGreenPiratesShaft" },
	{ "brinstar/warehouse_entrance|ToWarehouseZeela", "brinstar/warehouse_zeela|ToWarehouseEntrance" },
	{ "maridia/crab_shaft|ToAqueduct", "maridia/aqueduct|ToCrabShaft" },
}
Areas.Crossings = {}
local CrossingDoors = {}
for _, pair in Crossings do
	table.insert(Areas.Crossings, { Common.mapExit(pair[1]), Common.mapExit(pair[2]) })
	CrossingDoors[Common.mapExit(pair[1])] = true
	CrossingDoors[Common.mapExit(pair[2])] = true
end

-- How many trades of partners are tried for each room more reached, before the shuffle is left as it is.
local TradesTried = 40

-- The kind of door a door is: across, or up and down.
local function kindOf(door): string
	return if door.way == "right" or door.way == "left" then "across" else "up and down"
end

-- Where every exit of the world (mode:world()) leads once the doors between its areas are shuffled by random: the world
-- in which the exits lead as "leads" says (to an exit, or false for nowhere) and each room is in the area areaOf gives,
-- repaired toward a player holding everything reaching every room of the logic.
function Areas.leads(logic, world, worldLeads, areaOf: (string) -> string, settings, everything, random)
	local leads = table.clone(worldLeads)
	local kept = Common.set(settings.keptAreas)
	local shuffled, moved = {}, {}
	for _, exit in world.exits do
		local door = Common.exit(exit.room, exit.name)
		local to = worldLeads[door]
		if exit.way and CrossingDoors[door] and to and not kept[areaOf(exit.room)] and not kept[areaOf((Common.parts(to)))] then
			table.insert(shuffled, { exit = door, room = exit.room, way = exit.way })
			moved[door] = true
		end
	end
	table.sort(shuffled, function(one, other)
		return one.exit < other.exit
	end)

	-- Each pair is a door leaving right or down and the one it meets, of one kind; the kinds in the order their first door comes.
	local joined, kinds, byKind = {}, {}, {}
	for _, door in shuffled do
		local kind = kindOf(door)
		if not byKind[kind] then
			byKind[kind] = { leaving = {}, meeting = {} }
			table.insert(kinds, kind)
		end
		table.insert(if door.way == "right" or door.way == "down" then byKind[kind].leaving else byKind[kind].meeting, door)
	end
	for _, kind in kinds do
		local leaving, meeting = byKind[kind].leaving, byKind[kind].meeting
		Common.shuffle(meeting, random)
		assert(#leaving == #meeting, "The doors between areas of the kind " .. kind .. " do not pair: " .. #leaving .. " one way, " .. #meeting .. " the other.")
		for at = 1, #leaving do
			table.insert(joined, { kind = kind, leaving = leaving[at], meeting = meeting[at] })
		end
	end

	-- A further block of a door's own doorway leads where the door leads.
	local follows = {}
	for _, exit in world.exits do
		local block = Common.exit(exit.room, exit.name)
		local was = worldLeads[block]
		if not moved[block] and was then
			for _, door in shuffled do
				if door.room == exit.room and worldLeads[door.exit] == was then
					table.insert(follows, { block = block, door = door.exit })
					break
				end
			end
		end
	end

	local roomOf = {}
	for at, room in logic.rooms do
		roomOf[room.scene] = at
	end

	local function lay()
		for _, pair in joined do
			leads[pair.leaving.exit] = pair.meeting.exit
			leads[pair.meeting.exit] = pair.leaving.exit
		end
		for _, follow in follows do
			leads[follow.block] = leads[follow.door]
		end
	end

	local function reach()
		return Traversal.of(World.ofLeads(logic, leads), everything, settings)
	end

	local function trade(one: number, other: number)
		joined[one].meeting, joined[other].meeting = joined[other].meeting, joined[one].meeting
	end

	lay()
	local reached = reach()
	local function isReached(door): boolean
		local room = roomOf[door.room]
		return room ~= nil and reached.rooms[room] == true
	end
	local function canLeave(door): boolean
		return reached.left[door.exit] == true
	end
	while Common.count(reached.rooms) < #logic.rooms do
		-- Two joined of a kind trade partners where a door the player can leave by would take one of a room not reached.
		local trades = {}
		for one = 1, #joined do
			for other = 1, #joined do
				if one ~= other and joined[one].kind == joined[other].kind
					and ((canLeave(joined[one].leaving) and not isReached(joined[other].meeting)) or (canLeave(joined[one].meeting) and not isReached(joined[other].leaving))) then
					table.insert(trades, { one, other })
				end
			end
		end
		Common.shuffle(trades, random)
		local better = false
		for at = 1, math.min(#trades, TradesTried) do
			local one, other = trades[at][1], trades[at][2]
			trade(one, other)
			lay()
			local after = reach()
			if Common.count(after.rooms) > Common.count(reached.rooms) then
				reached = after
				better = true
				break
			end
			trade(one, other)
		end
		if not better then
			break
		end
	end
	lay()
	return leads
end

return Areas
