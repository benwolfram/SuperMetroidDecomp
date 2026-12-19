-- Checks of the page of features (page.luau), played on a mode that keeps what the page shows and asks of it: the rows it
-- adds, each row's value, the words it says, and what it begins.
local Expect = require("tests/expect.luau")
local Page = require("randomizer/page.luau")

local Checks = {}

-- A mode for the page given the worker's data files: each of its words is its name, and nothing is pressed.
local function mode(worker)
	local shown = { names = {}, values = {}, said = "", begun = nil }
	function shown:read_data(path)
		return worker:read_data(path)
	end
	function shown:words(name)
		return name
	end
	function shown:add_row(name)
		table.insert(self.names, name)
		return #self.names
	end
	function shown:set_value(row, value)
		self.values[row] = value
	end
	function shown:say(words)
		self.said = words
	end
	function shown:pressed(_action)
		return false
	end
	function shown:play_sound(_sound) end
	function shown:begin_new_game()
		self.begun = "the game itself"
	end
	function shown:random()
		return { below = function(_, count)
			return count - 1
		end }
	end
	function shown:run_job(_function, chosen)
		self.begun = chosen
		return { is_done = function()
			return false
		end }
	end
	return shown
end

-- With the rooms laid out anew the items are placed anew: choosing MAP or AREAS turns ITEMS on, and turning ITEMS off has
-- ROOM RANDOMIZE be NONE, of which START begins the game itself (#5270).
function Checks.the_rooms_are_laid_out_anew_only_with_the_items_placed_anew(worker)
	local page = mode(worker)
	Page.enter(page)
	local items, rooms, start = page.rows.items, page.rows.rooms, page.rows.start
	Expect.equal("menu_off", page.values[items], "ITEMS as the page opens")
	Expect.equal("menu_none", page.values[rooms], "ROOM RANDOMIZE as the page opens")

	Page.on_moved_to(page, rooms)
	Page.on_chosen(page, rooms)
	Expect.equal("randomizer_map", page.values[rooms], "ROOM RANDOMIZE stepped on once")
	Expect.equal("menu_on", page.values[items], "ITEMS with MAP chosen")

	Page.on_chosen(page, rooms)
	Expect.equal("randomizer_areas", page.values[rooms], "ROOM RANDOMIZE stepped on again")
	Expect.equal("menu_on", page.values[items], "ITEMS with AREAS chosen")

	Page.on_moved_to(page, items)
	Page.on_chosen(page, items)
	Expect.equal("menu_off", page.values[items], "ITEMS turned off")
	Expect.equal("menu_none", page.values[rooms], "ROOM RANDOMIZE with ITEMS turned off")

	Page.on_moved_to(page, start)
	Page.on_chosen(page, start)
	Expect.equal("the game itself", page.begun, "what START begins with nothing randomized")
end

-- With ITEMS on and ROOM RANDOMIZE stepped round to NONE again, ITEMS stays on, and START makes a world of the items alone.
function Checks.items_stay_on_as_room_randomize_comes_round_to_none(worker)
	local page = mode(worker)
	Page.enter(page)
	Page.on_moved_to(page, page.rows.rooms)
	for _ = 1, 3 do
		Page.on_chosen(page, page.rows.rooms)
	end
	Expect.equal("menu_none", page.values[page.rows.rooms], "ROOM RANDOMIZE come round")
	Expect.equal("menu_on", page.values[page.rows.items], "ITEMS once MAP and AREAS were chosen")
	Page.on_moved_to(page, page.rows.start)
	Page.on_chosen(page, page.rows.start)
	Expect.isTrue(type(page.begun) == "table" and page.begun.items == true and page.begun.rooms == "none", "START makes a world of the items alone")
end

return Checks
