--!strict
-- A sequence of the room, told to start as the boss dies: the room shakes, and then the lift hums.
local Ending = {}

function Ending.on_started(self)
	self:room():shake(2, 60, "across", "everything")
end

function Ending.play(self, room, elapsed)
	if elapsed < 60 then
		return false
	end
	room:tell("ExampleLift", "hum")
	return true
end

return Ending
