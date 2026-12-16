--!strict
-- A flame that falls: every update its speed is a little further down.
local Flame = {}

function Flame.before_travel(self, _room)
	local across, down = self:velocity()
	self:set_velocity(across, down + 0.0625)
end

return Flame
