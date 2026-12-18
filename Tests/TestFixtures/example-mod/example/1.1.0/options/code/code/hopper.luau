--!strict
-- An enemy on foot, which walks at the player and leaps. Only its leap hurts, and what it takes heals it. Struck, it is
-- thrown back from the blow, blinks, and bursts into balls.
local Hopper = {}

local function rest(self)
	self.down = 0
	self.count = 0
	self:take_pose("resting")
	self:play("idle")
end

function Hopper.on_enter_room(self)
	self.leaping = false
	self.push = 0
	self.blink = 0
	rest(self)
end

function Hopper.behave(self)
	if self.blink > 0 then
		self.blink -= 1
		self:set_shown(self.blink % 4 < 2)
	end
	if self.push ~= 0 then
		self:move_across(self.push)
		self.push = if math.abs(self.push) > 0.25 then self.push * 0.875 else 0
	end
	self:set_facing(self:toward_player())
	local way = if self:facing() == "left" then -1 else 1
	if self:is_on_ground() and not self.leaping then
		-- A walk keeps to ground that slopes away, where move_across would go off it into the air.
		self:walk(way * self:number("speed"))
		self.count += 1
		if self.count == 60 then
			local x, y = self:position()
			self:fire("ball", x, y, way * 1.5, -2)
			self:sound("example_spit")
		elseif self.count == 120 then
			self.leaping = true
			self.down = -self:number("leap")
			self:take_pose("leaping")
			self:play("bouncing")
			-- A sound of the mod's own: its name begins with none of the game's libraries, so it is heard with any other.
			self:sound("example_hop")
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

-- A hit says where it came from, where it came from anywhere.
function Hopper.on_hurt(self, _damage, _kinds, from_x, _from_y, _part)
	local x, y = self:position()
	self.push = if from_x and from_x > x then -3 else 3
	self.blink = 60
	-- As many as it likes: what a mod's enemy launches takes none of the room's places.
	local balls = self:number("burst")
	for ball = 1, balls do
		local angle = math.pi * ball / (balls + 1)
		self:fire("ball", x, y, math.cos(angle) * 2, -math.sin(angle) * 3)
	end
	self:sound("example_spit")
end

return Hopper
