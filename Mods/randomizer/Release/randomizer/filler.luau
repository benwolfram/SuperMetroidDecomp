-- Places the world's items at its item places so that the game can be finished, as Map Rando's randomizer places its own
-- (randomize and what it calls, of its randomize.rs, with its default settings' Neutral placement). It goes step by step.
-- At each, every place the player has come to fills: first with the items chosen to open more of the world, taken in an
-- order drawn for the world, where the player can take them and come back, and then with items to fill the rest, a place
-- reached one way only among them. The last of those chosen to open more is changed for the next in the order until a
-- place is opened that was not come to before. The items are the world's own, as its scenes lay them, moved about.
-- Items are named by their types' data files.
local Common = require("randomizer/common.luau")
local Holdings = require("randomizer/holdings.luau")
local Traversal = require("randomizer/traversal.luau")

local Filler = {}

-- With fewer items left than would fill the places at hand and so many more, every one not placed before is placed at
-- once (KEY_ITEM_FINISH_THRESHOLD).
local Finishing = 20

-- With so many places come to with no way back from them, a choice of items is not taken (one_way_reachable_limit).
local MostTrapped = 20

-- The flag of the boss whose ship a map may lock away, who must be beaten with the rest.
local PhantoonBeaten = "f_DefeatedPhantoon"

-- Has the two items of a pair change places in a list.
local function trade(items: { string }, pair: { string })
	local one, other = table.find(items, pair[1]), table.find(items, pair[2])
	if one and other then
		items[one], items[other] = items[other], items[one]
	end
end

-- Where each item lies, by the name its place is remembered by, the items of "authored" (each place's item type) placed
-- about the world; nil when no choice of items opened more of the world, when the game cannot be finished with every kind
-- of item found and Phantoon beaten, or when spent says the time is up. typeOf gives what each type gives.
function Filler.fill(world, authored, typeOf, settings, random, spent: () -> boolean)
	local placement = settings.placement
	local places = world.logic:itemPlaces()

	-- How many of each item the world has, and the kinds in order.
	local all, kinds = {}, {}
	for _, place in places do
		local item = authored[place]
		assert(item, "The logic has an item at \"" .. place .. "\", which the world has not.")
		all[item] = (all[item] or 0) + 1
	end
	kinds = Common.keys(all)

	local early, late = Common.set(placement.early), Common.set(placement.late)
	local earlyFillers, fillers = Common.set(placement.earlyFillers), Common.set(placement.fillers)

	-- Has the first of the items in order stand where the second does, where that stands sooner.
	local function putInOrder(items: { string })
		local first, second = table.find(items, placement.inOrder[1]), table.find(items, placement.inOrder[2])
		if first and second and second < first then
			trade(items, placement.inOrder)
		end
	end

	-- The order the world's items are chosen in, drawn anew (get_item_precedence, of Moderate strength): each early one the
	-- sooner of two draws, each late one the later, and the last after all.
	local order = {}
	do
		local drawn = {}
		for _, kind in kinds do
			if kind ~= placement.last then
				for _ = 1, if early[kind] or late[kind] then 2 else 1 do
					table.insert(drawn, kind)
				end
			end
		end
		Common.shuffle(drawn, random)
		local firstAt, lastAt = {}, {}
		for at, kind in drawn do
			firstAt[kind] = firstAt[kind] or at
			lastAt[kind] = at
		end
		for at, kind in drawn do
			if not (early[kind] and firstAt[kind] < at) and not (late[kind] and lastAt[kind] > at) then
				table.insert(order, kind)
			end
		end
		table.insert(order, placement.last)
		putInOrder(order)
	end

	local function drawnOf(set): { string }
		local list = Common.sorted(set)
		Common.shuffle(list, random)
		return list
	end

	-- How many of the places at hand are given items chosen to open more (determine_item_split).
	local function keysToPlace(left, open: number, trapped: number): number
		local unplaced, items = 0, 0
		for _, kind in order do
			if left[kind] == all[kind] then
				unplaced += 1
			end
		end
		for _, count in left do
			items += count
		end
		local keys = if items == 0 then 0 else math.max(1, math.floor(placement.rate * unplaced / items * open + 0.5))
		if items < open + trapped + Finishing then
			keys = unplaced
		end
		return math.min(keys, math.min(open, unplaced))
	end

	-- The items that fill so many places, "open" of them with a way back (select_filler_items): one of each early filler
	-- not found yet, the fillers mixed, and then, with none of those left, whatever comes next in the order.
	local function fillersFor(left, found, open: number, count: number): { string }
		local first, mixed, tanks, rest = {}, {}, {}, {}
		for _ = 1, left[placement.last] or 0 do
			table.insert(mixed, placement.last)
		end
		for _, kind in order do
			if kind ~= placement.last and left[kind] > 0 then
				local isEarly = earlyFillers[kind] == true
				local more = left[kind]
				if isEarly and not found[kind] and #first < open then
					table.insert(first, kind)
					more -= 1
				end
				local among = if isEarly or fillers[kind] then mixed elseif #typeOf(kind).grants_equipment == 0 then tanks else rest
				for _ = 1, more do
					table.insert(among, kind)
				end
			end
		end
		Common.shuffle(mixed, random)
		local chosen = {}
		for _, list in { first, mixed, tanks, rest } do
			table.move(list, 1, #list, #chosen + 1, chosen)
		end
		putInOrder(chosen)
		assert(count >= 0 and count <= #chosen, "The fillers are fewer than the places they fill.")
		return table.move(chosen, 1, count, 1, {})
	end

	-- The items chosen to open more, so many, at the try given (from 0): those not placed before in their order, then those
	-- that were, the last of them changed at each try; nil once there is no other (select_key_items).
	local function keyItems(left, count: number, attempt: number): { string }?
		if count == 0 then
			return if attempt == 0 then {} else nil
		end
		local present = {}
		for _, kind in order do
			if left[kind] > 0 then
				table.insert(present, kind)
			end
		end
		local candidates = {}
		for _, kind in present do
			if left[kind] == all[kind] then
				table.insert(candidates, kind)
			end
		end
		for _, kind in present do
			if left[kind] < all[kind] then
				table.insert(candidates, kind)
			end
		end
		for _, kind in present do
			for _ = 1, left[kind] - 1 do
				table.insert(candidates, kind)
			end
		end
		local last = count - 1 + attempt
		if attempt > 0 and last >= #present then
			return nil
		end
		local chosen = table.move(candidates, 1, count - 1, 1, {})
		table.insert(chosen, candidates[last + 1])
		return chosen
	end

	local function typesOf(items: { string }, upTo: number?)
		local types = {}
		for at, item in items do
			if upTo and at > upTo then
				break
			end
			table.insert(types, typeOf(item))
		end
		return types
	end

	-- Chooses the items of a step for "open" places there is a way back from and "trapped" there is none from; nil where no
	-- choice opens more (multi_attempt_select_items).
	local function choose(left, held, found, reached, uncovered: { string }, open: number, trapped: number)
		local keys = keysToPlace(left, open, trapped)
		local filling = fillersFor(left, found, open - keys, open + trapped - keys)
		local after = table.clone(left)
		for _, item in filling do
			after[item] -= 1
		end
		local attempt = 0
		while true do
			local chosen = keyItems(after, keys, attempt)
			if not chosen then
				return nil
			end
			local items = table.clone(chosen)
			table.move(filling, 1, #filling, #items + 1, items)
			local now = table.clone(after)
			for _, item in chosen do
				now[item] -= 1
			end
			local taking = typesOf(uncovered)
			table.move(typesOf(items, open), 1, math.min(open, #items), #taking + 1, taking)
			local holding = held:with(taking)
			local beyond = Traversal.pass(world, holding, settings, reached)
			local opens = true
			for _, kind in kinds do
				if not (now[kind] < all[kind]) then
					opens = false
				end
			end
			if not opens then
				for place in beyond.places do
					if not reached.places[place] and not reached.trapped[place] then
						opens = true
						break
					end
				end
			end
			if Common.count(beyond.trapped) < MostTrapped and opens then
				return { items = items, left = now, held = holding, reached = beyond }
			end
			attempt += 1
		end
	end

	local placed, taken, found = {}, {}, {}
	local left = table.clone(all)
	local held = Holdings.starting(settings)
	local reached = Traversal.pass(world, held, settings, nil)
	if next(reached.places) == nil then
		return nil
	end
	while true do
		if spent() then
			return nil
		end
		if random:below(2) == 1 then
			trade(order, placement.traded)
		end

		-- What the flags raised open is come to before any more is placed.
		local placesBefore, flagsBefore = Common.count(reached.places), Common.count(reached.flags)
		reached = Traversal.onward(world, held, settings, reached)
		local uncovered = {}
		for _, place in Common.keys(placed) do
			if not taken[place] and reached.places[place] then
				table.insert(uncovered, place)
			end
		end
		local openSet, trappedSet = {}, {}
		for place in reached.places do
			if not placed[place] then
				openSet[place] = true
			end
		end
		for place in reached.trapped do
			if not placed[place] then
				trappedSet[place] = true
			end
		end
		local open, trapped = drawnOf(openSet), drawnOf(trappedSet)
		local uncoveredItems = {}
		for _, place in uncovered do
			table.insert(uncoveredItems, placed[place])
		end
		local chosen = choose(left, held, found, reached, uncoveredItems, #open, #trapped)
		if not chosen then
			return nil
		end
		left, held, reached = chosen.left, chosen.held, chosen.reached
		local filled = table.clone(open)
		table.move(trapped, 1, #trapped, #filled + 1, filled)
		for at = 1, math.min(#filled, #chosen.items) do
			placed[filled[at]] = chosen.items[at]
		end
		for _, place in uncovered do
			taken[place] = true
			found[placed[place]] = true
		end
		for _, place in open do
			taken[place] = true
			found[placed[place]] = true
		end
		if not (Common.count(reached.places) > placesBefore or Common.count(reached.flags) > flagsBefore) then
			if not reached.finishes or Common.count(found) ~= #kinds or not reached.flags[PhantoonBeaten] then
				return nil
			end
			local rest = {}
			for _, kind in kinds do
				for _ = 1, left[kind] do
					table.insert(rest, kind)
				end
			end
			Common.shuffle(rest, random)
			local at = 1
			for _, place in places do
				if not placed[place] and at <= #rest then
					placed[place] = rest[at]
					at += 1
				end
			end
			return placed
		end
	end
end

return Filler
