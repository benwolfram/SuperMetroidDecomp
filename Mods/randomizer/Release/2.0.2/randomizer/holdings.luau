-- What the player holds as the randomizer's logic judges it: the equipment owned and how much of each amount can be
-- carried, from what they begin with and the items they have taken. Of the ammunition found only a share is counted on,
-- in whole tanks, as Map Rando does, so that a player may miss some. It never changes; taking an item makes another.
local Supplies = require("randomizer/supplies.luau")

local Holdings = {}
Holdings.__index = Holdings

-- The amounts whose capacities are the player's energy and the reserves'.
local Energy, ReserveEnergy = "energy", "reserve_energy"

-- The tanks found are kept by their amount and by how much each raises it, "amount:by", each with how many were found.
local function make(owned, starting, tanks, ammunitionCounted: number)
	local capacities = {}
	for amount, capacity in starting do
		capacities[amount] = capacity
	end
	for _, tank in tanks do
		local counted = if tank.amount == Energy or tank.amount == ReserveEnergy then tank.found else math.floor(ammunitionCounted * tank.found + 0.5)
		capacities[tank.amount] = (capacities[tank.amount] or 0) + counted * tank.by
	end
	return setmetatable({ owned = owned, starting = starting, tanks = tanks, ammunitionCounted = ammunitionCounted, capacities = capacities }, Holdings)
end

-- What a player begins with by the settings: no equipment, and the capacities they give.
function Holdings.starting(settings)
	return make({}, settings.starting, {}, settings.placement.ammunitionCounted)
end

-- These holdings with every item of the types given taken besides, each a type as the world gives it.
function Holdings:with(types)
	local owned, tanks = {}, {}
	for equipment in self.owned do
		owned[equipment] = true
	end
	for key, tank in self.tanks do
		tanks[key] = { amount = tank.amount, by = tank.by, found = tank.found }
	end
	for _, type in types do
		if #type.grants_equipment > 0 then
			owned[type.grants_equipment] = true
		end
		if #type.expands > 0 then
			local key = type.expands .. ":" .. type.expands_by
			local tank = tanks[key]
			if tank then
				tank.found += 1
			else
				tanks[key] = { amount = type.expands, by = type.expands_by, found = 1 }
			end
		end
	end
	return make(owned, self.starting, tanks, self.ammunitionCounted)
end

function Holdings:owns(equipment: string): boolean
	return self.owned[equipment] == true
end

function Holdings:capacity(amount: string): number
	return self.capacities[amount] or 0
end

-- The most that can be carried of each thing a way spends. Of one the difficulty does not have manage their reserves,
-- no more of those count than of their own energy, which is all that runs into it at once.
function Holdings:limits(skill)
	local energy, reserves = self:capacity(Energy), self:capacity(ReserveEnergy)
	return Supplies.limits(energy, if skill.managesReserves then reserves else math.min(reserves, energy), self:capacity("missiles"),
		self:capacity("super_missiles"), self:capacity("power_bombs"))
end

return Holdings
