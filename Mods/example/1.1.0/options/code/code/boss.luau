--!strict
-- A boss that flies back and forth at the player's height and spits flames, faster once it has lost half its energy.
local Boss = {}

function Boss.on_enter_room(self)
	self.rest = 0
	self:play("flying")
end

function Boss.behave(self)
	local speed = self:number("speed")
	if self:energy() < self:most_energy() / 2 then
		speed *= 2
	end
	local across = if self:facing() == "left" then -speed else speed
	if self:move_across(across) then
		self:turn_round()
	end
	local x, y = self:position()
	local _, player_y = self:player_position()
	self:move_down(math.clamp((player_y - y) / 32, -1, 1))

	self.rest += 1
	if self.rest >= self:number("fires_every") then
		self.rest = 0
		-- Chance is the game's own, so that a recording played again has the same flames.
		self:fire("flame", x, y, across, self:room():random_below(5) / 2 - 2)
	end
end

function Boss.on_hurt(self, _damage, _kinds, _from_x, _from_y, _part)
	self:room():shake(1, 8, "down", "everything")
end

function Boss.on_died(self)
	self:room():tell("ExampleEnd", "start")
end

return Boss
