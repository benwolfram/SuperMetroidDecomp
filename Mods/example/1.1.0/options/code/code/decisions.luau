--!strict
-- A question the game asks, answered by code, which is given the answer it would have had without it.
local Decisions = {}

-- Samus keeps her speed as she falls off a floor, but not where an enemy is left to fight.
function Decisions.fall_keeps_speed_off_floor(room, answer)
	return answer or not room:has_live_enemies()
end

return Decisions
