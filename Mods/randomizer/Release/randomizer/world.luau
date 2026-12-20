-- A world as the logic is walked in it: where its exits lead, and what opening each of its doors takes. With its rooms'
-- own caps a door takes what the logic gives as its lock; with caps dealt (doors.luau) it takes what its colour does, but
-- where it keeps its own.
local Common = require("randomizer/common.luau")
local Requirements = require("randomizer/requirements.luau")
local Graph = require("randomizer/graph.luau")
local Doors = require("randomizer/doors.luau")
local Objectives = require("randomizer/objectives.luau")

local World = {}
World.__index = World

-- The flags of the world raised as play begins: that the way through the Tourian statues' room is open, as Map Rando
-- has it (get_initial_flag_vec of its randomize.rs, #5067).
World.RaisedFromTheStart = { f_TourianOpen = true }

-- A world of the logic whose exits lead as leadsTo says (an exit to the exit it leads to, nil for nowhere), whose doors
-- were dealt caps (nil where each room's are its own), and whose objectives are given (nil or none for nothing).
function World.new(logic, leadsTo: (string) -> string?, dealt, objectives)
	local flags = {}
	for _, objective in objectives or {} do
		table.insert(flags, Objectives.flagOf(objective))
	end
	return setmetatable({ logic = logic, leadsTo = function(_, exit: string)
		return leadsTo(exit)
	end, dealt = dealt, objectiveFlags = flags, laid = nil, laidFor = nil }, World)
end

-- A world of the logic whose exits lead as the table given says: each exit to the exit it leads to, or false for nowhere.
function World.ofLeads(logic, leads, dealt, objectives)
	return World.new(logic, function(exit)
		return leads[exit] or nil
	end, dealt, objectives)
end

-- Whether a player who has raised the flags given has done every objective of the world.
function World:objectivesDone(flags): boolean
	for _, flag in self.objectiveFlags do
		if not flags[flag] then
			return false
		end
	end
	return true
end

-- What opening a door once for good is remembered by: both doors of a dealt pair by one thing. Nil for a door nothing shuts.
function World:rememberedAs(door: string, locked: boolean): string?
	if not self.dealt or Doors.keeps(door) then
		return if locked then "door opened: " .. door else nil
	end
	local cap = self.dealt[door]
	return if cap and cap.colour ~= "blue" then cap.rememberedAs else nil
end

-- What opening a door takes of a player who has opened the doors given for good, its own lock being as given.
function World:toOpen(door: string, ownLock, opened)
	local remembered = self:rememberedAs(door, ownLock ~= nil)
	if not remembered or opened[remembered] then
		return Requirements.Free
	end
	if not self.dealt or Doors.keeps(door) then
		return ownLock
	end
	return self.logic:opening(self.dealt[door].colour, self.logic:isHeatedAt(door))
end

-- The door on the far side of the Toilet from one of its ends; nil where that leads nowhere.
function World:acrossToilet(endExit: string): string?
	local _, name = Common.parts(endExit)
	local toilet = self.logic:room(Requirements.Toilet)
	local across
	for _, exit in toilet.doors do
		if exit ~= name then
			assert(across == nil, "The Toilet has more than two doors.")
			across = exit
		end
	end
	return self:leadsTo(Common.exit(Requirements.Toilet, across))
end

-- Whether it is hot where one who comes in by a door can go straight back out by it; nil where they cannot.
function World:comesStraightBack(door: string): boolean?
	if not self.logic:comesStraightBack(door) then
		return nil
	end
	return self.logic:isHeatedAt(door)
end

-- The logic laid out for a skill (graph.luau) with this world's doors joined in it: where going through each door comes
-- to (through, 0 for nowhere), the doors that come to each place (into), and what opening each door is remembered by.
function World:graphFor(skill)
	if self.laid and self.laidFor == skill then
		return self.laid
	end
	local logic = self.logic
	local graph = logic.graphs[skill]
	if not graph then
		graph = Graph.lay(logic, skill)
		logic.graphs[skill] = graph
	end
	local laid = { graph = graph, through = {}, into = {}, remembered = {} }
	for door, exit in graph.doors do
		local leads = self:leadsTo(exit)
		local to = if leads then graph.doorOf[leads] else nil
		laid.through[door] = if to then graph.arrivals[to] else 0
		laid.remembered[door] = self:rememberedAs(exit, logic:isLocked(exit))
		if to then
			local place = graph.arrivals[to]
			local into = laid.into[place]
			if not into then
				into = {}
				laid.into[place] = into
			end
			table.insert(into, door)
		end
	end
	self.laid, self.laidFor = laid, skill
	return laid
end

return World
