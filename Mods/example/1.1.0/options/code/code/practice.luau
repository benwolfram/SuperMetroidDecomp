--!strict
-- A way to play of its own: the boss alone, with the missiles chosen here.
local Practice = {}

local function show(self)
	self:write("missiles", string.format("MISSILES  %d", self.missiles), 80, 96)
end

function Practice.enter(self)
	self.missiles = 10
	self:write("heading", "EXAMPLE BOSS", 80, 48)
	self:write("change", "LEFT AND RIGHT CHANGE THEM", 24, 112)
	self:write("fight", "CONFIRM TO FIGHT", 64, 168)
	self:write("leave", "CANCEL TO LEAVE", 64, 180)
	show(self)
end

function Practice.step(self)
	if self:pressed("menu_right") and self.missiles < 50 then
		self.missiles += 5
		show(self)
	elseif self:pressed("menu_left") and self.missiles > 0 then
		self.missiles -= 5
		show(self)
	elseif self:pressed("cancel") then
		self:go_to_title()
	elseif self:pressed("confirm") then
		self:grant("morph_ball")
		self:expand("missiles", self.missiles)
		self:begin_game("rooms/crateria/example_arena.room", "InExampleArena")
	end
end

return Practice
