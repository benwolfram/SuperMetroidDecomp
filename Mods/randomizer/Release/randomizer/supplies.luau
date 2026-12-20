-- What the player has left at a place of the world, as Map Rando's logic reckons it (LocalState of its maprando-logic).
-- Walked forwards, it is what they have left as they come there; walked backwards from where they are to the end, what
-- they must have left there to get to the end: what is spent going forwards is added going backwards, and what cannot be
-- had is more than they can carry.
--
-- A level of one thing is how much is spent of all that can be carried (0 and up), or how much is left (written -1 and
-- down: so much left is -so much - 1). The first holds as the player comes to carry more; the second does not.
--
-- Supplies are tables of levels: e (energy), r (reserves), m (missiles), s (super missiles), p (power bombs), the best
-- of each had on this way (be, br, bm, bs, bp), which a place to farm fills up from anew, cycle (the updates a round of
-- farming has taken so far, from 1; 0 outside one) and charge (the updates left of a shinecharge). What changes them
-- changes them in place: whoever keeps one copies it first.
local Supplies = {}

local floor, max, min = math.floor, math.max, math.min

-- The most anyone carries of anything: so much asked is more than any can carry.
Supplies.Endless = 2147483647

local function used(amount: number): number
	return amount
end

local function left(amount: number): number
	return -amount - 1
end

local function isLeft(level: number): boolean
	return level < 0
end

local function amountOf(level: number): number
	return if level < 0 then -level - 1 else level
end

-- How much is left of the most, and how much is gone.
local function remaining(level: number, most: number): number
	return if level < 0 then -level - 1 else most - level
end

local function missing(level: number, most: number): number
	return if level < 0 then most - (-level - 1) else level
end

local function clamp(value: number, least: number, greatest: number): number
	assert(least <= greatest, "a range whose least is above its greatest")
	return if value < least then least elseif value > greatest then greatest else value
end

Supplies.used, Supplies.left, Supplies.isLeft, Supplies.remaining, Supplies.missing = used, left, isLeft, remaining, missing

-- The most the player can carry of each thing a way spends.
function Supplies.limits(energy: number, reserves: number, missiles: number, superMissiles: number, powerBombs: number)
	return { energy = energy, reserves = reserves, missiles = missiles, supers = superMissiles, bombs = powerBombs }
end

-- All that the world's items give: what refills so much fills whatever is carried.
Supplies.Whole = Supplies.limits(1499, 400, 230, 50, 50)

-- Everything full, or going backwards nothing needed but to be alive.
function Supplies.full(backwards: boolean)
	local none = if backwards then left(0) else used(0)
	local energy = if backwards then left(1) else used(0)
	return { e = energy, r = none, m = none, s = none, p = none, be = energy, br = none, bm = none, bs = none, bp = none, cycle = 0, charge = 0 }
end

function Supplies.copy(s)
	return { e = s.e, r = s.r, m = s.m, s = s.s, p = s.p, be = s.be, br = s.br, bm = s.bm, bs = s.bs, bp = s.bp, cycle = s.cycle, charge = s.charge }
end

-- Has one be what another is.
function Supplies.assign(into, from)
	into.e, into.r, into.m, into.s, into.p = from.e, from.r, from.m, from.s, from.p
	into.be, into.br, into.bm, into.bs, into.bp = from.be, from.br, from.bm, from.bs, from.bp
	into.cycle, into.charge = from.cycle, from.charge
end

function Supplies.equal(a, b): boolean
	return a.e == b.e and a.r == b.r and a.m == b.m and a.s == b.s and a.p == b.p and a.be == b.be and a.br == b.br and a.bm == b.bm
		and a.bs == b.bs and a.bp == b.bp and a.cycle == b.cycle and a.charge == b.charge
end

local function available(level: number, most: number, backwards: boolean): number
	return if backwards then missing(level, most) else remaining(level, most)
end

function Supplies.energyRemaining(s, most, withReserves: boolean): number
	return remaining(s.e, most.energy) + (if withReserves then remaining(s.r, most.reserves) else 0)
end

function Supplies.energyAvailable(s, most, withReserves: boolean, backwards: boolean): number
	return available(s.e, most.energy, backwards) + (if withReserves then available(s.r, most.reserves, backwards) else 0)
end

function Supplies.missilesAvailable(s, most, backwards: boolean): number
	return available(s.m, most.missiles, backwards)
end

function Supplies.superMissilesAvailable(s, most, backwards: boolean): number
	return available(s.s, most.supers, backwards)
end

function Supplies.powerBombsAvailable(s, most, backwards: boolean): number
	return available(s.p, most.bombs, backwards)
end

-- Spends so much of one thing: whether there was as much, and the level after.
local function use(level: number, amount: number, most: number, backwards: boolean): (boolean, number)
	local more = isLeft(level) == backwards
	local now = amountOf(level) + (if more then amount else -amount)
	if (more and now > most) or (not more and now < 0) then
		return false, level
	end
	return true, if isLeft(level) then left(now) else used(now)
end

local function refill(level: number, amount: number, most: number, backwards: boolean): number
	local now = clamp(amountOf(level) + (if isLeft(level) == backwards then -amount else amount), 0, most)
	return if isLeft(level) then left(now) else used(now)
end

function Supplies.useMissiles(s, amount: number, most, backwards: boolean): boolean
	local ok
	ok, s.m = use(s.m, amount, most.missiles, backwards)
	return ok
end

function Supplies.useSuperMissiles(s, amount: number, most, backwards: boolean): boolean
	local ok
	ok, s.s = use(s.s, amount, most.supers, backwards)
	return ok
end

function Supplies.usePowerBombs(s, amount: number, most, backwards: boolean): boolean
	local ok
	ok, s.p = use(s.p, amount, most.bombs, backwards)
	return ok
end

function Supplies.useReserves(s, amount: number, most, backwards: boolean): boolean
	local ok
	ok, s.r = use(s.r, amount, most.reserves, backwards)
	return ok
end

-- Spends energy, and what it lacks from the reserves where they may be used; whether the player lives.
function Supplies.useEnergy(s, amount: number, most, backwards: boolean, fromReserves: boolean?): boolean
	-- Energy runs down to 1 and no further: from all but 1 of it used, or 1 left.
	local least, greatest
	if isLeft(s.e) then
		least, greatest = 1, most.energy
	else
		least, greatest = 0, most.energy - 1
	end
	local rises = isLeft(s.e) == backwards
	local now = amountOf(s.e) + (if rises then amount else -amount)
	local beyond = if rises then now - greatest else least - now
	local kept = clamp(now, least, greatest)
	s.e = if isLeft(s.e) then left(kept) else used(kept)
	return beyond <= 0 or (fromReserves ~= false and Supplies.useReserves(s, beyond, most, backwards))
end

-- Gains energy, and what there is no room for into the reserves.
function Supplies.refillEnergy(s, amount: number, most, backwards: boolean)
	local least, greatest
	if isLeft(s.e) then
		least, greatest = if backwards then 1 else 0, most.energy
	else
		least, greatest = 0, most.energy - 1
	end
	local rises = isLeft(s.e) ~= backwards
	local now = amountOf(s.e) + (if rises then amount else -amount)
	local beyond = if rises then now - greatest else least - now
	local kept = clamp(now, least, greatest)
	s.e = if isLeft(s.e) then left(kept) else used(kept)
	if beyond > 0 then
		s.r = refill(s.r, beyond, most.reserves, backwards)
	end
end

-- Whether there is at least so much of one thing, or going backwards has there be; and the level after.
local function has(level: number, amount: number, most: number, backwards: boolean): (boolean, number)
	if not backwards then
		return remaining(level, most) >= amount, level
	end
	local needed = max(remaining(level, most), amount)
	if needed > most then
		return false, level
	end
	return true, if isLeft(level) then left(needed) else used(most - needed)
end

-- Whether there is at least so much energy, the reserves with it where it says.
function Supplies.hasEnergy(s, amount: number, withReserves: boolean, most, backwards: boolean): boolean
	if not backwards then
		return Supplies.energyRemaining(s, most, withReserves) >= amount
	end
	local own = if withReserves then max(0, amount - remaining(s.r, most.reserves)) else amount
	local ok
	if own > most.energy then
		ok, s.e = has(s.e, most.energy, most.energy, true)
		if not ok then
			return false
		end
		ok, s.r = has(s.r, own - most.energy, most.reserves, true)
		return ok
	end
	ok, s.e = has(s.e, own, most.energy, true)
	return ok
end

local function unknown(thing: string)
	error("The logic spends \"" .. thing .. "\", which is nothing a way spends.")
end

-- Whether there is at least so much of the thing named.
function Supplies.has(s, thing: string, amount: number, most, backwards: boolean): boolean
	local ok
	if thing == "energy" then
		return Supplies.hasEnergy(s, amount, false, most, backwards)
	elseif thing == "all_energy" then
		return Supplies.hasEnergy(s, amount, true, most, backwards)
	elseif thing == "reserve_energy" then
		ok, s.r = has(s.r, amount, most.reserves, backwards)
	elseif thing == "missiles" then
		ok, s.m = has(s.m, amount, most.missiles, backwards)
	elseif thing == "super_missiles" then
		ok, s.s = has(s.s, amount, most.supers, backwards)
	elseif thing == "power_bombs" then
		ok, s.p = has(s.p, amount, most.bombs, backwards)
	else
		unknown(thing)
	end
	return ok
end

-- Spends so much of the thing named; whether there was as much.
function Supplies.use(s, thing: string, amount: number, most, backwards: boolean): boolean
	if thing == "energy" or thing == "all_energy" then
		return Supplies.useEnergy(s, amount, most, backwards)
	elseif thing == "reserve_energy" then
		return Supplies.useReserves(s, amount, most, backwards)
	elseif thing == "missiles" then
		return Supplies.useMissiles(s, amount, most, backwards)
	elseif thing == "super_missiles" then
		return Supplies.useSuperMissiles(s, amount, most, backwards)
	elseif thing == "power_bombs" then
		return Supplies.usePowerBombs(s, amount, most, backwards)
	end
	unknown(thing)
	return false
end

local function lacks(level: number, amount: number, most: number, backwards: boolean): (boolean, number)
	local gone = missing(level, most)
	if not backwards then
		return gone <= amount, level
	end
	return true, used(min(gone, amount))
end

-- Whether no more than so much of the thing named is gone, or going backwards has it be so.
function Supplies.lacks(s, thing: string, amount: number, most, backwards: boolean): boolean
	local ok
	if thing == "energy" or thing == "all_energy" then
		local gone = most.energy - remaining(s.e, most.energy) + (if thing == "all_energy" then missing(s.r, most.reserves) else 0)
		if not backwards then
			return gone <= amount
		end
		local own = min(min(gone, amount), most.energy - 1)
		s.e = used(own)
		if thing == "all_energy" then
			s.r = used(min(missing(s.r, most.reserves), amount - own))
		end
		return true
	elseif thing == "reserve_energy" then
		ok, s.r = lacks(s.r, amount, most.reserves, backwards)
	elseif thing == "missiles" then
		ok, s.m = lacks(s.m, amount, most.missiles, backwards)
	elseif thing == "super_missiles" then
		ok, s.s = lacks(s.s, amount, most.supers, backwards)
	elseif thing == "power_bombs" then
		ok, s.p = lacks(s.p, amount, most.bombs, backwards)
	else
		unknown(thing)
	end
	return ok
end

local function drain(level: number, amount: number, most: number, backwards: boolean): (boolean, number)
	local have = remaining(level, most)
	if backwards then
		return have <= amount, level
	end
	return true, left(min(amount, have))
end

-- Runs the thing named down to so much.
function Supplies.drain(s, thing: string, amount: number, most, backwards: boolean): boolean
	local ok
	if thing == "energy" then
		local energy = remaining(s.e, most.energy)
		if backwards then
			return Supplies.useReserves(s, max(0, energy - amount), most, true)
		end
		s.e = left(min(amount, energy))
		return true
	elseif thing == "reserve_energy" then
		ok, s.r = drain(s.r, amount, most.reserves, backwards)
	elseif thing == "missiles" then
		ok, s.m = drain(s.m, amount, most.missiles, backwards)
	else
		unknown(thing)
	end
	return ok
end

local function fillTo(level: number, best: number, limit: number, most: number, whole: number, least: number, backwards: boolean): (number, number)
	local have = remaining(level, most)
	if (backwards and have <= limit) or (not backwards and (limit >= whole or have < limit)) then
		local filled = if backwards then left(least) elseif limit >= whole then used(0) else left(min(limit, most))
		return filled, filled
	end
	return level, best
end

-- Fills the thing named up to so much, as a station or a room's enemies do.
function Supplies.fillTo(s, thing: string, limit: number, most, backwards: boolean)
	local whole = Supplies.Whole
	if thing == "energy" then
		s.e, s.be = fillTo(s.e, s.be, limit, most.energy, whole.energy, 1, backwards)
	elseif thing == "all_energy" then
		-- The reserves are filled with what is over the energy.
		s.e, s.be = fillTo(s.e, s.be, limit, most.energy, whole.energy, 1, backwards)
		s.r, s.br = fillTo(s.r, s.br, max(0, limit - most.energy), most.reserves,
			if limit >= whole.energy + whole.reserves then 0 else Supplies.Endless, 0, backwards)
	elseif thing == "reserve_energy" then
		s.r, s.br = fillTo(s.r, s.br, limit, most.reserves, whole.reserves, 0, backwards)
	elseif thing == "missiles" then
		s.m, s.bm = fillTo(s.m, s.bm, limit, most.missiles, whole.missiles, 0, backwards)
	elseif thing == "super_missiles" then
		s.s, s.bs = fillTo(s.s, s.bs, limit, most.supers, whole.supers, 0, backwards)
	elseif thing == "power_bombs" then
		s.p, s.bp = fillTo(s.p, s.bp, limit, most.bombs, whole.bombs, 0, backwards)
	else
		unknown(thing)
	end
end

-- Has the reserves go into the energy as it runs out, between the least and the greatest of them, a quarter of them
-- lost to heat where it is hot.
function Supplies.triggerReserves(s, least: number, greatest: number, hot: boolean, most, backwards: boolean): boolean
	local reserves = remaining(s.r, most.reserves)
	if backwards then
		local needed = remaining(s.e, most.energy)
		if hot then
			needed = floor((needed * 4 + 2) / 3)
		end
		if needed > most.reserves or needed > greatest or reserves > 0 then
			return false
		end
		s.e, s.r = left(1), left(max(least, needed))
		return true
	end
	if reserves < least then
		return false
	end
	local usable = min(reserves, most.energy)
	s.e, s.r = left(min(if hot then floor(usable * 3 / 4) else usable, greatest)), left(0)
	return true
end

-- Remembers what there is of each thing where it is better than any there was on this way. Spelled as Map Rando's
-- update_farm_baseline has it: the place to farm starts from the less of the two.
function Supplies.keepBest(s, most, backwards: boolean)
	if available(s.be, most.energy, backwards) > available(s.e, most.energy, backwards) then
		s.be = s.e
	end
	if available(s.br, most.reserves, backwards) > available(s.r, most.reserves, backwards) then
		s.br = s.r
	end
	if available(s.bm, most.missiles, backwards) > available(s.m, most.missiles, backwards) then
		s.bm = s.m
	end
	if available(s.bs, most.supers, backwards) > available(s.s, most.supers, backwards) then
		s.bs = s.s
	end
	if available(s.bp, most.bombs, backwards) > available(s.p, most.bombs, backwards) then
		s.bp = s.p
	end
end

-- Goes back to what was remembered, with so much of each gained by farming besides.
function Supplies.farmFromBest(s, energy: number, missiles: number, superMissiles: number, powerBombs: number, most, backwards: boolean)
	s.e, s.r, s.m, s.s, s.p = s.be, s.br, s.bm, s.bs, s.bp
	Supplies.refillEnergy(s, energy, most, backwards)
	s.m = refill(s.m, missiles, most.missiles, backwards)
	s.s = refill(s.s, superMissiles, most.supers, backwards)
	s.p = refill(s.p, powerBombs, most.bombs, backwards)
end

-- Takes from what there was before whatever there was more of, farming having cost it.
function Supplies.keepWhatWasMore(s, before, most, backwards: boolean)
	if available(before.e, most.energy, backwards) > available(s.e, most.energy, backwards) then
		s.e = before.e
	end
	if available(before.r, most.reserves, backwards) > available(s.r, most.reserves, backwards) then
		s.r = before.r
	end
	if available(before.m, most.missiles, backwards) > available(s.m, most.missiles, backwards) then
		s.m = before.m
	end
	if available(before.s, most.supers, backwards) > available(s.s, most.supers, backwards) then
		s.s = before.s
	end
	if available(before.p, most.bombs, backwards) > available(s.p, most.bombs, backwards) then
		s.p = before.p
	end
end

local function enough(there: number, thereUnfarmed: number, on: number, onUnfarmed: number): boolean
	return thereUnfarmed >= on or there >= onUnfarmed
end

local function bestEnergy(s, most): number
	return remaining(s.be, most.energy) + remaining(s.br, most.reserves)
end

-- Whether one who comes to a place with "there" left can go on from it by a way that must have "on" left there
-- (is_bireachable_state): of each thing enough, farming on the one way or on the other but not both.
function Supplies.meet(thereGiven, onGiven, most): boolean
	local there, on = Supplies.copy(thereGiven), Supplies.copy(onGiven)
	Supplies.keepBest(there, most, false)
	Supplies.keepBest(on, most, true)
	return enough(remaining(there.r, most.reserves), remaining(there.br, most.reserves), remaining(on.r, most.reserves), remaining(on.br, most.reserves))
		and enough(Supplies.energyRemaining(there, most, true), bestEnergy(there, most), Supplies.energyRemaining(on, most, true), bestEnergy(on, most))
		and enough(remaining(there.m, most.missiles), remaining(there.bm, most.missiles), remaining(on.m, most.missiles), remaining(on.bm, most.missiles))
		and enough(remaining(there.s, most.supers), remaining(there.bs, most.supers), remaining(on.s, most.supers), remaining(on.bs, most.supers))
		and enough(remaining(there.p, most.bombs), remaining(there.bp, most.bombs), remaining(on.p, most.bombs), remaining(on.bp, most.bombs))
		and on.charge <= there.charge
end

-- What it has cost, by energy first and by ammunition first: the less, the better (compute_cost).
function Supplies.cost(s, most, backwards: boolean): (number, number)
	local sign = if backwards then -1 else 1
	local function of(level: number, carried: number): number
		return (if level < 0 then (carried - (-level - 1)) * 2 + 1 else level * 2) * sign
	end
	local energy, reserves = of(s.e, most.energy), of(s.r, most.reserves)
	local ammunition = of(s.m, most.missiles) + 10 * of(s.s, most.supers) + 20 * of(s.p, most.bombs)
	local charge = if backwards then s.charge else -s.charge
	return 100000 * (energy + reserves) + 100 * reserves + ammunition + charge + s.cycle,
		energy + reserves + 2000 * ammunition + 100000 * charge + s.cycle
end

-- The ways to a place worth keeping: the one that spares energy most (a) and the one that spares ammunition most (b),
-- which may be one; count says how many there are.
function Supplies.ways()
	return { count = 0, a = nil, b = nil, ea = 0, eb = 0 }
end

-- The way at 1 or 2.
function Supplies.way(ways, at: number)
	return if at == 1 then ways.a else ways.b
end

-- Adds a way where it is better than those there are by either measure; whether it is. The way is kept as it is: no
-- one changes it after.
function Supplies.add(ways, way, most, backwards: boolean): boolean
	local byEnergy, byAmmunition = Supplies.cost(way, most, backwards)
	local sparing = ways.count == 0 or byEnergy < ways.ea
	local armed = ways.count == 0 or byAmmunition < ways.eb
	if not sparing and not armed then
		return false
	end
	if ways.count == 1 then
		ways.b, ways.count = ways.a, 2
	end
	if sparing then
		ways.a, ways.ea = way, byEnergy
	end
	if armed then
		ways.b, ways.eb = way, byAmmunition
	end
	ways.count = if Supplies.equal(ways.a, ways.b) then 1 else 2
	return true
end

-- The same ways, their measures taken anew for a player who can carry the most given.
function Supplies.waysFor(ways, most, backwards: boolean)
	local again = Supplies.ways()
	for at = 1, ways.count do
		Supplies.add(again, Supplies.way(ways, at), most, backwards)
	end
	return again
end

return Supplies
