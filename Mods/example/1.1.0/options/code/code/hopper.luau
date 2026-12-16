--!strict
-- An enemy on foot, which walks at the player and leaps. Only its leap hurts, and what it takes heals it.
local Hopper = {}

local function rest(self)
	self.down = 0
	self.count = 0
	self:take_pose("resting")
	self:play("idle")
end

function Hopper.on_enter_room(self)
	self.leaping = false
	rest(self)
end

function Hopper.behave(self)
	self:set_facing(self:toward_player())
	local way = if self:facing() == "left" then -1 else 1
	if self:is_on_ground() and not self.leaping then
		-- A walk keeps to ground that slopes away, where move_across would go off it into the air.
		self:walk(way * self:number("speed"))
		self.count += 1
		if self.count == 60 then
			local x, y = self:position()
			self:fire("ball", x, y, way * 1.5, -2)
		elseif self.count == 120 then
			self.leaping = true
			self.down = -self:number("leap")
			self:take_pose("leaping")
			self:play("bouncing")
		end
		return
	end
	self.down = math.min(self.down + 0.1875, 4)
	if self.leaping then
		self:move_across(way)
	end
	if self:move_down(self.down) and self.down > 0 then
		self.leaping = false
		rest(self)
	end
end

-- What its touch does is the code's to say: without this, it would do the contact_damage of its data.
function Hopper.on_touching_player(self, _part)
	if self.leaping and self:strike_player(self:number("leap_damage")) then
		self:restore_energy(self:number("drinks"))
	end
end

return Hopper
