--!strict
-- A thing in the room that bobs where it stands, and lifts whoever touches it.
local Lift = {}

function Lift.on_enter_room(self)
	self.count = 0
	self:play("shown")
end

function Lift.behave(self)
	self.count += 1
	self:move_down(if self.count % 64 < 32 then 0.125 else -0.125)
	local x, y = self:position()
	local player = self:room():player()
	local player_x, player_y = player:position()
	if math.abs(player_x - x) < 12 and math.abs(player_y - y) < 24 and not self.lifting then
		self.lifting = true
		player:enter_state("code/lifted.luau")
	elseif math.abs(player_y - y) >= 48 then
		self.lifting = false
	end
end

function Lift.on_told(self, what)
	if what == "hum" then
		self:sound("enemy_dachora_cry")
	end
end

return Lift
