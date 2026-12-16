--!strict
-- A state of Samus's own: she rises, spinning, until something is in her way or she has risen 64 pixels.
local Lifted = {}

function Lifted.enter(self)
	self.left = 32
	self:set_look("jumping")
end

function Lifted.move(self)
	self.left -= 1
	if self:player():move_down(-2) or self.left == 0 then
		self:finish()
	end
end

return Lifted
