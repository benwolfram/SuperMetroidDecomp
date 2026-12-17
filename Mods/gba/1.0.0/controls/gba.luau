--!strict
-- What the GBA scheme's inputs mean. It keeps nothing from one update to the next.
local Gba = {}

function Gba.step(self, inputs)
	return {
		up = inputs.up,
		down = inputs.down,
		left = inputs.left,
		right = inputs.right,
		attack = inputs.attack,
		jump = inputs.jump,
		run = inputs.run,
		item_select = inputs.item_select,
		item_cancel = inputs.item_cancel,
		angle_up = inputs.angle_up,
		angle_down = inputs.angle_down,
		choose_missile = inputs.missile,
		choose_super_missile = inputs.super_missile,
		choose_power_bomb = inputs.power_bomb,
		choose_xray = inputs.xray,
		choose_grapple = inputs.grapple,

		-- A scheme that answers this has the chosen item put away but while it is held.
		ready_item = inputs.arm,
	}
end

return Gba
