--!strict
-- What follows things that happen: rules.json says of which, and the function for each is named for the moment.
local Moments = {}

function Moments.on_enemy_died(room, _name, _definition)
	room:record_fact("example_boss_defeated")
end

return Moments
