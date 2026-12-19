-- Checks that the randomizer's logic carries what a player has spent along a way, there and back, as Map Rando's does
-- (#5008): on a room made up for it, with 99 energy to begin with, at EASY, where each update of heat takes one.
local Expect = require("tests/expect.luau")
local Generate = require("randomizer/generate.luau")
local Logic = require("randomizer/logic.luau")
local World = require("randomizer/world.luau")
local Holdings = require("randomizer/holdings.luau")
local Traversal = require("randomizer/traversal.luau")

local Checks = {}

-- What becomes of the item at the end of a way through the made-up room: "kept", "trapped", or "none" for one not come to.
local function item(worker, there, on, back, more): string
	local room = "rooms/crateria/landing_site.room"
	local links = {
		{ from = "1", to = "2", requires = there },
		{ from = "2", to = "3", requires = on },
		{ from = "3", to = "1", requires = back },
	}
	if more then
		table.insert(links, more)
	end
	local logic = Logic.read({
		start = { room = room, node = "1" },
		goal = "never",
		rooms = { [room] = { name = "Made up", doors = {}, items = { ["3"] = "it" }, obstacles = {}, links = links } },
	})
	local settings = Generate.settings(worker, "easy")
	local reached = Traversal.of(World.new(logic, function()
		return nil
	end), Holdings.starting(settings), settings)
	return if reached.places.it then "kept" elseif reached.trapped.it then "trapped" else "none"
end

-- One hot way is crossed, and two that each take less than she has but together more are not.
function Checks.hazards_on_a_way_add_up(worker)
	Expect.equal("kept", item(worker, { heat = 60 }, "free", "free"), "one hot way")
	Expect.equal("none", item(worker, { heat = 60 }, { heat = 60 }, "free"), "two that together take too much")
	Expect.equal("kept", item(worker, { heat = 49 }, { heat = 49 }, "free"), "two that together take less than she has")
	Expect.equal("none", item(worker, { heat = 49 }, { heat = 50 }, "free"), "two that together take all she has")
end

-- The way back is paid from what the way there leaves: an item she can take and not come back with lies where she is trapped.
function Checks.the_way_back_is_paid_from_what_the_way_there_leaves(worker)
	Expect.equal("kept", item(worker, { heat = 49 }, "free", { heat = 49 }), "a way back she has the energy for")
	Expect.equal("trapped", item(worker, { heat = 49 }, "free", { heat = 50 }), "a way back she has not")
end

-- What refills her on the way is hers to spend again, there and back.
function Checks.a_refill_on_the_way_is_spent_again(worker)
	local hotThenFull = { ["and"] = { { heat = 90 }, { refill = { "energy", 9999 } } } }
	Expect.equal("kept", item(worker, hotThenFull, { heat = 45 }, { heat = 45 }), "a refill spent again")
	Expect.equal("trapped", item(worker, hotThenFull, { heat = 60 }, { heat = 60 }), "more than a refill gives")
end

-- Farming in the room an item lies in gives back what the way there took.
function Checks.farming_gives_back_what_the_way_took(worker)
	Expect.equal("kept", item(worker, { heat = 90 }, "free", { heat = 90 }, { from = "2", to = "2", requires = { cycle_plain = 120 }, drops = { { 1, 0, 1, 0, 0, 0, 0 } } }),
		"farming on the way")
end

return Checks
