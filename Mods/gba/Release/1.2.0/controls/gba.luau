--!strict
-- What the GBA scheme's inputs mean. Between updates it keeps the diagonal the AIM button has chosen.
local Gba = {}

function Gba.step(self, inputs)
	-- AIM aims up at first. Down, once pressed, has it aim down, and up has it aim up again, for as long as AIM is held.
	if not inputs.aim.held then
		self.diagonal = nil
	elseif inputs.down.held then
		self.diagonal = "down"
	elseif inputs.up.held or not self.diagonal then
		self.diagonal = "up"
	end

	return {
		up = inputs.up,
		down = inputs.down,
		left = inputs.left,
		right = inputs.right,
		attack = inputs.attack,
		jump = inputs.jump,

		angle_up = self.diagonal == "up",
		angle_down = self.diagonal == "down",
		keep_angle = inputs.aim.held,
		aim_running = true,
		shoot_as_aimed = true,

		ready_ammunition = inputs.ready,
		item_select = inputs.item_select,
		use_xray = inputs.xray,
		use_grapple = inputs.grapple,
		morph = inputs.morph,

		auto_run = not inputs.run.held,
		no_moonwalk = true,
	}
end

return Gba
