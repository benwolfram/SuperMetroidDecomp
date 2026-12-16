--!strict
-- A page of the mod's own, opened from its page among the mods.
local Hints = {}

local hints = {
	{ "THE BOSS", "IT IS FASTER ONCE HALF ITS ENERGY IS GONE." },
	{ "THE FLAMES", "THEY FALL: STAND FURTHER OFF, OR JUMP THEM." },
	{ "THE LIFT", "IT CARRIES SAMUS UP, OUT OF THE FLAMES' WAY." },
}

function Hints.enter(self)
	self.read = {}
	for _, hint in hints do
		self:add_row(hint[1])
	end
end

function Hints.on_moved_to(self, _row)
	self:say("")
end

function Hints.on_chosen(self, row)
	self.read[row] = true
	self:set_value(row, "READ")
	self:say(hints[row][2])
end

return Hints
