--!strict
-- A ball its code moves: it falls, bounces ever lower, flickers near its end and is gone.
local Ball = {}

-- Its code moves it: its speed carries it nowhere of itself.
function Ball.moves_itself(_self)
	return true
end

function Ball.before_travel(self, _room)
	local across, down = self:velocity()
	down += 0.125
	if self:move_across(across) then
		across = -across
	end
	if self:move_down(down) then
		down *= -0.75
	end
	self:set_velocity(across, down)
	self:set_shown(self:age() < 120 or self:age() % 4 < 2)
	if self:age() == 180 then
		self:end_now()
	end
end

return Ball
