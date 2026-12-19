-- Checks of the randomizer's logic, with the mod's files laid over the game's: its difficulties, the authored world, the
-- doors between areas, the pool of maps and the escape's timings.
local Expect = require("tests/expect.luau")
local Common = require("randomizer/common.luau")
local Settings = require("randomizer/settings.luau")
local Generate = require("randomizer/generate.luau")
local Logic = require("randomizer/logic.luau")
local Holdings = require("randomizer/holdings.luau")
local World = require("randomizer/world.luau")
local Traversal = require("randomizer/traversal.luau")
local Areas = require("randomizer/areas.luau")
local Maps = require("randomizer/maps.luau")
local Escape = require("randomizer/escape.luau")

local Checks = {}

local function logicOf(worker)
	return Logic.read(worker:read_data(Settings.LogicFile))
end

-- DIFFICULTY is one choice, which begins on EASY (#5011): each difficulty counts on everything the one before it does and
-- more, on a shorter runway, and leaves the player less energy and less time to spare.
function Checks.each_difficulty_counts_on_all_the_one_before_it_does_and_more(worker)
	local settings = Settings.read(worker:read_data(Settings.File))
	Expect.equal("easy", settings.difficulty, "the difficulty the page begins on")
	for at = 1, #Settings.Difficulties - 1 do
		local easier, harder = Settings.Difficulties[at], Settings.Difficulties[at + 1]
		local less, more = settings.skills[easier], settings.skills[harder]
		for _, set in { "techniques", "notables" } do
			for name in less[set] do
				Expect.isTrue(more[set][name] == true, harder .. " counts on " .. easier .. "'s " .. name)
			end
			Expect.isTrue(Common.count(more[set]) > Common.count(less[set]), harder .. " counts on more " .. set .. " than " .. easier)
		end
		Expect.isTrue(more.runway < less.runway and more.energyShare < less.energyShare and more.escapeTimerMultiplier < less.escapeTimerMultiplier,
			harder .. " leaves less to spare than " .. easier)
	end
end

-- The difficulty chosen is what the logic judges by (#5011): holding every item but the gravity suit, which EASY never
-- counts on the player doing without in Maridia, the player is counted on to reach more places at MEDIUM, and at HARD no
-- fewer than at MEDIUM.
function Checks.a_harder_difficulty_counts_on_reaching_more_without_the_gravity_suit(worker)
	local world = worker:world()
	local logic = logicOf(worker)
	local leads, _, items = Generate.authored(world)
	local typeOf = Generate.typeOf(world)
	local judged = World.ofLeads(logic, leads)
	local function reached(difficulty: string): number
		local settings = Generate.settings(worker, difficulty)
		local types = {}
		for _, place in Common.keys(items) do
			local type = typeOf(items[place])
			if type.grants_equipment ~= "gravity_suit" then
				table.insert(types, type)
			end
		end
		local held = Holdings.starting(settings):with(types)
		Expect.isFalse(held:owns("gravity_suit"), "the gravity suit is held")
		return Common.count(Traversal.of(judged, held, settings).places)
	end
	local easy, medium, hard = reached("easy"), reached("medium"), reached("hard")
	Expect.isTrue(easy < medium and medium <= hard, "the places reached: " .. easy .. " at EASY, " .. medium .. " at MEDIUM, " .. hard .. " at HARD")
end

-- Holding every item, a player the settings judge reaches every room of the logic and what finishes the game: the ground
-- an assumed fill stands on.
function Checks.holding_every_item_the_player_reaches_every_room_and_the_end(worker)
	local world = worker:world()
	local logic = logicOf(worker)
	local settings = Generate.settings(worker, "easy")
	local leads, _, items = Generate.authored(world)
	local reached = Traversal.of(World.ofLeads(logic, leads), Generate.everything(settings, items, Generate.typeOf(world)), settings)
	Expect.isTrue(reached.finishes, "the end is reached")
	Expect.equal(#logic.rooms, Common.count(reached.rooms), "the rooms reached")
end

-- The doors AREAS shuffles are VARIA's sixteen pairs (#5051), each door of a pair leading to the other as authored.
function Checks.the_doors_between_areas_are_varias_pairs_as_they_lead_as_authored(worker)
	local leads = Generate.authored(worker:world())
	Expect.equal(16, #Areas.Crossings, "the pairs")
	local doors = {}
	for _, pair in Areas.Crossings do
		doors[pair[1]], doors[pair[2]] = true, true
		Expect.equal(pair[2], leads[pair[1]], pair[1] .. " leads to")
		Expect.equal(pair[1], leads[pair[2]], pair[2] .. " leads to")
	end
	Expect.equal(32, Common.count(doors), "the doors of the pairs")
end

-- Every map of the pool fits the world: every exit it names is one of the world's, every room of it is placed, and every
-- door with a cap leads somewhere. Whether a world on it can be finished hangs on the doors and items it is dealt, and is
-- judged as one is made, as Map Rando does.
function Checks.every_map_of_the_pool_fits_the_world(worker)
	local world = worker:world()
	local pool = Maps.read(worker:read_data(Settings.MapsFile))
	Expect.isTrue(#pool.maps > 0, "the pool has maps")
	local exits, capped = {}, {}
	local authored = Generate.authored(world)
	for _, exit in world.exits do
		local door = Common.exit(exit.room, exit.name)
		table.insert(exits, door)
		if #exit.caps > 0 then
			capped[door] = true
		end
	end
	for at = 1, #pool.maps do
		local map = Maps.map(pool, at)
		local leads = Maps.leadsIn(map, exits)
		local places = Maps.placesOf(map)
		for _, room in world.rooms do
			Expect.isTrue(places[room.scene] ~= nil, "on map " .. at .. " the room " .. room.scene .. " is placed")
		end
		for _, door in exits do
			local was = authored[door]
			if was and capped[was] then
				Expect.isTrue(leads[door] ~= false, "on map " .. at .. " the door " .. door .. " leads somewhere")
			end
		end
	end
end

-- The way through the Tourian statues' room is open from the start, as Map Rando has it (get_initial_flag_vec of its
-- randomize.rs, #5067): the logic raises its flag as play begins, and a randomizer game records the fact that opens it.
function Checks.the_statues_room_is_open_from_the_start(worker)
	Expect.isTrue(World.RaisedFromTheStart.f_TourianOpen == true, "the logic has it open")
end

-- The escape's timings time the authored world as Map Rando times its vanilla map at Basic, EASY's: the way from Mother
-- Brain to the ship, 181.4 seconds of Map Rando's timings at its multiplier of 3.6, rounded up to 185.
function Checks.the_authored_worlds_escape_is_timed_as_map_rando_times_its_vanilla_map(worker)
	local leads = Generate.authored(worker:world())
	local times = Escape.read(worker:read_data(Settings.EscapeFile))
	Expect.equal(18500, Escape.hundredths(times, function(exit)
		return leads[exit] or nil
	end, Generate.settings(worker, "easy").skill), "the escape's hundredths of a second")
end

return Checks
