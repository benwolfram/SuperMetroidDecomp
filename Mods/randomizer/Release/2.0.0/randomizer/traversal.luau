-- Where the player can get to in a world, holding what they hold, and from where of it they can come back, as Map Rando's
-- randomizer finds it (Traverser of its traverse.rs). The world is walked twice: onwards from where play begins, each place
-- with what the player has left as they come there, and backwards to it, each place with what they must have left there
-- to get back (supplies.luau). A room's obstacles cleared are its own and are forgotten as it is left.
--
-- What a player gets is theirs only where the two meet (its "bireachable" places and flags): an item's place counts as
-- reached, a flag of the world as raised and a door as opened for good, only where what is left coming there is enough for
-- a way back. What ends the game needs no way back. Anything else the player can come to lies where they would be trapped.
--
-- What a traversal reached: onward and back, the best ways to each place and from each back to where play begins; places,
-- the places of the items the player can take and come back with; trapped, those they can take but not come back with;
-- flags, the flags of the world raised where they can come back from; opened, the doors opened for good there, by what
-- their opening is remembered by; raises, whether the last pass raised any flag or opened any door, so that another may go
-- further; rooms, the rooms reached by their number in the logic, whether there is a way back or not; left, the exits the
-- player can leave by; finishes, whether what finishes the game was reached. Each set is a table of keys set true.
local Common = require("randomizer/common.luau")
local Supplies = require("randomizer/supplies.luau")
local Requirements = require("randomizer/requirements.luau")
local World = require("randomizer/world.luau")
local Holdings = require("randomizer/holdings.luau")

local Traversal = {}

local add, way, copy = Supplies.add, Supplies.way, Supplies.copy

-- The ways given with no shinecharge held: going onwards it is lost, going backwards there is no way where one was needed.
local function discharged(ways, most, backwards: boolean)
	local charged = false
	for at = 1, ways.count do
		if way(ways, at).charge ~= 0 then
			charged = true
		end
	end
	if not charged then
		return ways
	end
	local result = Supplies.ways()
	for at = 1, ways.count do
		local each = way(ways, at)
		if not (backwards and each.charge > 0) then
			local uncharged = copy(each)
			uncharged.charge = 0
			add(result, uncharged, most, backwards)
		end
	end
	return result
end

-- The ways given gone on along a path, a shinecharge held only where it says one may be.
local function along(path, ways, here)
	local before = if here.backwards then path.chargedAtEnd else path.chargedAtStart
	local after = if here.backwards then path.chargedAtStart else path.chargedAtEnd
	local result = path.requires:through(if before then ways else discharged(ways, here.most, here.backwards), here)
	return if after then result else discharged(result, here.most, here.backwards)
end

local Empty = Supplies.ways()

-- Walks everywhere there is a way to from where play begins, or going backwards from everywhere there is a way from to
-- it; the best ways to each place (nil for none).
local function walk(laid, here, from)
	local graph = laid.graph
	local most, backwards = here.most, here.backwards
	local rooms = here.world.logic.rooms
	local ways = {}
	local now, nextUp = {}, {}
	if from == nil then
		ways[graph.start] = Supplies.ways()
		add(ways[graph.start], Supplies.full(backwards), most, backwards)
		now[graph.start] = true
	else
		for place = 1, graph.count do
			local was = from[place]
			if was and was.count > 0 then
				local again = Supplies.waysFor(was, most, backwards)
				ways[place] = again
				now[place] = again.count > 0
			end
		end
	end

	local any = true
	local function come(to: number, by)
		local better = false
		local there = ways[to]
		for at = 1, by.count do
			if not there then
				there = Supplies.ways()
				ways[to] = there
			end
			if add(there, way(by, at), most, backwards) then
				better = true
			end
		end
		if better then
			nextUp[to] = true
			any = true
		end
	end

	-- Each place come to anew, or better than before, is gone on from again, in the order of their numbers.
	while any do
		any = false
		for place = 1, graph.count do
			if now[place] then
				now[place] = false
				local at = ways[place] or Empty
				here.room = rooms[graph.rooms[place]]
				for _, path in (if backwards then graph.back[place] else graph.onward[place]) do
					come(path.to, along(path, at, here))
				end
				if backwards then
					for _, door in laid.into[place] or {} do
						for _, opened in graph.opened[door] do
							come(opened, discharged(at, most, true))
						end
					end
				else
					local door = graph.doorAt[place]
					if door > 0 then
						local beyond = laid.through[door]
						if beyond > 0 then
							come(beyond, at)
						end
					end
				end
			end
		end
		now, nextUp = nextUp, now
	end
	here.room = nil
	return ways
end

-- Whether any way to a place leaves enough for any way on from it.
local function meet(there, on, most): boolean
	if not there or not on then
		return false
	end
	for one = 1, there.count do
		for other = 1, on.count do
			if Supplies.meet(way(there, one), way(on, other), most) then
				return true
			end
		end
	end
	return false
end

-- What a player holding the holdings given reaches in one pass through the world, the flags raised and doors opened by
-- the player of "from" held as they are: every place those let them come to, with the flags they find and can come back
-- from raised only for the next pass. "from" is what a player of the same world holding no more than this one reached;
-- nil to begin anew.
function Traversal.pass(world, holdings, settings, from)
	local skill = settings.skill
	local laid = world:graphFor(skill)
	local graph = laid.graph
	local most = holdings:limits(skill)
	local flags = if from then from.flags else World.RaisedFromTheStart
	local opened = if from then from.opened else {}
	local here = Requirements.situation(holdings, most, flags, opened, skill, world, false)
	local onward = walk(laid, here, if from then from.onward else nil)
	local back = walk(laid, Requirements.with(here, "backwards", true), if from then from.back else nil)

	local kept, trapped, rooms, left = {}, {}, {}, {}
	local raised, open, found = Common.copy(flags), Common.copy(opened), Common.copy(flags)
	for place = 1, graph.count do
		local there = onward[place]
		if there and there.count > 0 then
			rooms[graph.rooms[place]] = true
			local door = graph.doorAt[place]
			if door > 0 then
				left[graph.doors[door]] = true
			end
			local items, raises = graph.items[place], graph.flags[place]
			for _, flag in raises do
				found[flag] = true
			end
			local nothingNew = #items == 0 and door == 0
			if nothingNew then
				for _, flag in raises do
					if not raised[flag] then
						nothingNew = false
					end
				end
			end
			if nothingNew or not meet(there, back[place], most) then
				for _, item in items do
					trapped[item] = true
				end
			else
				for _, item in items do
					kept[item] = true
				end
				for _, flag in raises do
					raised[flag] = true
				end
				if door > 0 and laid.remembered[door] then
					open[laid.remembered[door]] = true
				end
			end
		end
	end
	for item in kept do
		trapped[item] = nil
	end
	local finishing = Requirements.with(here, "flags", found)
	local ended = Supplies.full(false)
	return {
		onward = onward, back = back, places = kept, trapped = trapped, flags = raised, opened = open, rooms = rooms, left = left,
		raises = Common.count(raised) > Common.count(flags) or Common.count(open) > Common.count(opened),
		finishes = world.logic.goal:pay(ended, finishing),
	}
end

-- What the player of "from" reaches in all, going on with the flags they raised until they raise no more.
function Traversal.onward(world, holdings, settings, from)
	local reached = from
	while reached.raises do
		reached = Traversal.pass(world, holdings, settings, reached)
	end
	return reached
end

-- What a player holding the holdings given reaches in the world, raising every flag they can; "from" as for pass.
function Traversal.of(world, holdings, settings, from)
	return Traversal.onward(world, holdings, settings, Traversal.pass(world, holdings, settings, from))
end

-- Proves a world can be finished: from where play begins, holding nothing, the player takes every item they can reach and
-- come back with, and again with what those give, until what finishes the game is reached or nothing more can be. The
-- items taken, round by round, in the world whose items lie as given (each place's item type), what each type gives by
-- typeOf; nil when the game cannot be finished.
function Traversal.rounds(world, items, typeOf, settings)
	local holdings = Holdings.starting(settings)
	local taken, rounds = {}, {}
	local reached = nil
	while true do
		reached = Traversal.of(world, holdings, settings, reached)
		if reached.finishes then
			return rounds
		end
		local round = {}
		for _, place in Common.sorted(reached.places) do
			if not taken[place] then
				table.insert(round, place)
			end
		end
		if #round == 0 then
			return nil
		end
		local types = {}
		for _, place in round do
			taken[place] = true
			table.insert(types, typeOf(items[place]))
		end
		holdings = holdings:with(types)
		table.insert(rounds, round)
	end
end

return Traversal
