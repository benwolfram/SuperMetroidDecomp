-- Checks of the doors of a world of MAP (#4956, #5007): the colours dealt, the caps kept, and what stands at the doors,
-- the grey ones their scenes hold among them.
local Expect = require("tests/expect.luau")
local Common = require("randomizer/common.luau")
local Generate = require("randomizer/generate.luau")
local Settings = require("randomizer/settings.luau")
local Doors = require("randomizer/doors.luau")
local Maps = require("randomizer/maps.luau")

local Checks = {}

-- The caps dealt over a map of the pool: so many pairs of each colour at most as the settings say, both doors of a pair the
-- same colour and remembered as one, no door that keeps its own cap dealt one, and none of a room an objective marks.
function Checks.the_doors_dealt_are_pairs_of_one_colour(worker)
	local world = worker:world()
	local settings = Generate.settings(worker, "easy")
	local pool = Maps.read(worker:read_data(Settings.MapsFile))
	local exits = {}
	for _, exit in world.exits do
		table.insert(exits, Common.exit(exit.room, exit.name))
	end
	local leads = Maps.leadsIn(Maps.map(pool, 1), exits)
	local function leadsTo(exit)
		return leads[exit] or nil
	end
	local undealt = { [Common.sceneOf("brinstar/spore_spawn")] = true }
	local caps = Doors.deal(Doors.rules(world), leadsTo, settings.doors, worker:random(5), undealt)
	local dealt = {}
	for door, cap in caps do
		Expect.isFalse(Doors.keeps(door), door .. " keeps its own cap and is dealt one")
		if cap.colour ~= "blue" then
			local other = caps[leadsTo(door) :: string]
			Expect.isTrue(other ~= nil and other.colour == cap.colour and other.rememberedAs == cap.rememberedAs, door .. " and the door it leads to are one")
			Expect.isFalse(undealt[(Common.parts(door))] == true, door .. " is of a room an objective marks")
			dealt[cap.rememberedAs] = cap.colour
		end
	end
	local counts = {}
	for _, colour in dealt do
		counts[colour] = (counts[colour] or 0) + 1
	end
	for colour, count in counts do
		Expect.isTrue(count <= (settings.doors[colour] or 0), colour .. ": " .. count .. " pairs dealt")
	end
	Expect.isTrue(Common.count(dealt) > 0, "some pairs are dealt a colour")
end

-- What stands at the doors dealt is a cap of the colour dealt facing the door's own way, opened in the escape; a blue one
-- only where the door's own cap was another colour; and the doors grey in a randomizer game alone stand as their scenes
-- hold them, the maps drawing them grey until they open.
function Checks.what_stands_at_the_doors_dealt_and_the_grey_ones_their_scenes_hold(worker)
	local world = worker:world()
	local settings = Generate.settings(worker, "easy")
	local pool = Maps.read(worker:read_data(Settings.MapsFile))
	local exits = {}
	for _, exit in world.exits do
		table.insert(exits, Common.exit(exit.room, exit.name))
	end
	local leads = Maps.leadsIn(Maps.map(pool, 1), exits)
	local caps = Doors.deal(Doors.rules(world), function(exit)
		return leads[exit] or nil
	end, settings.doors, worker:random(5), {})
	local heads = Doors.heads(world, caps)
	local grey = 0
	for _, head in heads do
		local door = Common.exit(head.room, head.exit)
		if head.scene_holds then
			grey += 1
			Expect.equal(Doors.MadeGrey[door], head.remembered_as, door .. ": what its opening is remembered by")
			Expect.equal("grey", Doors.colourOf(head.data_file), door .. ": its colour on the maps")
		else
			local cap = caps[door]
			Expect.equal(cap.colour, Doors.colourOf(head.data_file), door .. ": the colour of its cap")
			Expect.equal(if cap.colour == "blue" then "" else "escape_started", head.plain_once, door .. ": what opens it for good")
		end
	end
	Expect.equal(Common.count(Doors.MadeGrey), grey, "the grey doors their scenes hold")
end

return Checks
