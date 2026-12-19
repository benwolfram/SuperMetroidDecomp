-- What becomes of each door's cap in a world of MAP, by Map Rando's rules (get_randomizable_doors and randomize_doors of
-- its randomize.rs, remove_non_blue_doors of its patch.rs): the cartridge's caps go, all but the grey ones its bosses'
-- rooms and a few more are held shut by, and the colours are dealt anew among the doors of the map as it is laid, both
-- doors of a pair the same, so that no door is another colour from within than it was from without (#4956). And what
-- stands at the doors so dealt, as the world's layout says it (its heads), and as its maps draw them.
local Common = require("randomizer/common.luau")

local Doors = {}

local CapFile, Blue = "objects/door_cap_", "blue"

local function doors(written: { string })
	local set = {}
	for _, door in written do
		set[Common.mapExit(door)] = true
	end
	return set
end

-- The doors whose own cap stays, held shut as the room holds it: the bosses', and the rooms' whose enemies hold them shut.
local Kept = doors({
	"brinstar/kraid|ToKraidEyeDoor", "brinstar/kraid|ToVariaSuit", "brinstar/mini_kraid|ToKraidEyeDoor", "brinstar/mini_kraid|ToWarehouseKihunter",
	"brinstar/spore_spawn|ToSporeSpawnKihunters", "crateria/bomb_torizo|ToFlyway", "crateria/pit|ToClimb", "crateria/pit|ToElevatorToBlueBrinstar",
	"maridia/botwoon|ToBotwoonHallway", "maridia/draygon|ToSpaceJump", "maridia/draygon|ToThePrecious", "maridia/plasma|ToPlasmaTutorial",
	"norfair/crocomire|ToCrocomireSpeedway", "norfair/golden_torizo|ToScrewAttack", "norfair/metal_pirates|ToPlowerhouse", "norfair/metal_pirates|ToWasteland",
	"norfair/ridley|ToLowerNorfairFarming", "norfair/ridley|ToRidleyEnergyTank", "tourian/mother_brain|ToRinkaShaft", "tourian/mother_brain|ToTourianEscape1",
	"wrecked_ship/phantoon|ToBasement",
})

-- The doors always blue: those of the stations, those beside an item, the Metroids' rooms' grey ones that Map Rando takes
-- away, and the doors within the Pants Room, whose halves are rooms of their own here.
local PlainList = {
	"brinstar/big_pink_save_room|ToBigPink", "brinstar/billy_mays|ToBlueBrinstarBoulders", "brinstar/brinstar_reserve_tank|ToEarlySupers",
	"brinstar/dachora_energy_refill|ToDachora", "brinstar/etecoon_energy_tank|ToEtecoonSuper", "brinstar/etecoon_save|ToEtecoonEnergyTank",
	"brinstar/etecoon_super|ToEtecoonEnergyTank", "brinstar/first_missile|ToConstructionZone", "brinstar/green_brinstar_map|ToBrinstarPreMap",
	"brinstar/green_brinstar_missile_refill|ToGreenBrinstarFirefleas", "brinstar/green_brinstar_save|ToGreenBrinstarMainShaft",
	"brinstar/hopper_energy_tank|ToPinkBrinstarHoppers", "brinstar/kraid_refill|ToKraidEyeDoor", "brinstar/red_brinstar_save|ToCaterpillar",
	"brinstar/red_tower_refill|ToRedTower", "brinstar/spazer|ToBelowSpazer", "brinstar/varia_suit|ToKraid", "brinstar/warehouse_energy_tank|ToWarehouseZeela",
	"brinstar/warehouse_save|ToWarehouseKihunter", "crateria/crateria_map|ToPreMapFlyway", "crateria/crateria_save|ToParlor",
	"crateria/final_missile|ToFinalMissileBombway", "crateria/gauntlet_energy_tank|ToGauntletEntrance", "crateria/moat|ToCrateriaKihunter",
	"crateria/terminator|ToGreenPiratesShaft", "maridia/aqueduct_save|ToAqueduct", "maridia/draygon_save|ToColosseum", "maridia/draygon_save|ToMaridiaEnergyRefill",
	"maridia/east_pants|ToPants", "maridia/east_pants|ToShaktool", "maridia/forgotten_highway_save|ToMaridiaElevator", "maridia/glass_tunnel_save|ToGlassTunnel",
	"maridia/maridia_energy_refill|ToDraygonSave", "maridia/maridia_map|ToCrabHole", "maridia/maridia_missile_refill|ToHalfieClimb", "maridia/pants|ToEastPants",
	"maridia/pants|ToPants", "maridia/space_jump|ToDraygon", "norfair/bubble_mountain_save|ToBubbleMountain", "norfair/cathedral|ToRisingTide",
	"norfair/crocomire_escape|ToBusinessCenter", "norfair/crocomire_save|ToCrocomireSpeedway", "norfair/crumble_shaft|ToIceBeamGate",
	"norfair/frog_save|ToBusinessCenter", "norfair/frog_save|ToFrogSpeedway", "norfair/golden_torizo_energy_refill|ToScrewAttack",
	"norfair/golden_torizo|ToAcidStatue", "norfair/grapple_beam|ToPostCrocomireJump", "norfair/green_bubbles_missiles|ToBubbleMountain",
	"norfair/hi_jump_boots|ToHiJumpEnergyTank", "norfair/hi_jump_energy_tank|ToBusinessCenter", "norfair/ice_beam|ToIceBeamSnake",
	"norfair/lower_norfair_elevator_save|ToLowerNorfairElevator", "norfair/lower_norfair_escape_power_bombs|ToLowerNorfairFireflea",
	"norfair/lower_norfair_escape_power_bombs|ToLowerNorfairSpringBallMaze", "norfair/lower_norfair_save|ToRedKihunterShaft", "norfair/norfair_map|ToBusinessCenter",
	"norfair/post_crocomire_power_bombs|ToPostCrocomireFarming", "norfair/post_crocomire_save|ToPostCrocomireFarming", "norfair/ridley_energy_tank|ToRidley",
	"norfair/screw_attack|ToGoldenTorizo", "norfair/speed_booster_hall|ToSpeedBooster", "norfair/speed_booster|ToSpeedBoosterHall",
	"norfair/upper_norfair_refill|ToAcidSnakesTunnel", "norfair/upper_norfair_refill|ToSpikyAcidSnakesTunnel", "norfair/wave_beam|ToDoubleChamber",
	"tourian/mother_brain_save|ToRinkaShaft", "tourian/tourian_recharge|ToSeaweed", "tourian/upper_tourian_save|ToTourianFirst", "wrecked_ship/gravity_suit|ToBowlingAlley",
	"wrecked_ship/gravity_suit|ToWestOcean", "wrecked_ship/wrecked_ship_map|ToBasement", "wrecked_ship/wrecked_ship_save|ToWreckedShipMainShaft",
	"wrecked_ship/wrecked_ship_west_super|ToWreckedShipMainShaft",
}
local Plain = doors(PlainList)

-- The doors that are another's over again, as the bridge through the West Ocean has the doors at its ends once more, each
-- with the door whose cap it has.
local Follows = {
	[Common.mapExit("crateria/west_ocean|ToMoatAt80x38")] = Common.mapExit("crateria/west_ocean|ToMoat"),
	[Common.mapExit("crateria/west_ocean|ToWreckedShipEntranceAt95x38")] = Common.mapExit("crateria/west_ocean|ToWreckedShipEntrance"),
}

-- The doors of those that are grey in a randomizer game alone, as Map Rando's patches make them (#5007), each with what
-- its opening is remembered by: green on the cartridge, Spore Spawn's, and blue, the Metal Pirates'. Their scenes hold
-- them grey once every item is there (all_items_spawn), and open them as their rooms do.
Doors.MadeGrey = {
	[Common.mapExit("brinstar/spore_spawn|ToSporeSpawnKihunters")] = "spore_spawn_grey_door_facing_up",
	[Common.mapExit("norfair/metal_pirates|ToWasteland")] = "metal_pirates_grey_door_facing_left",
}

-- The doors shut behind an eye, which Map Rando takes away: the fact that each of them is beaten, recorded as a game of MAP begins.
Doors.EyesBeaten = {
	"lower_norfair_farming_eye_door_facing_right", "kraid_eye_door_eye_door_facing_left", "basement_eye_door_facing_left",
	"tourian_eye_door_eye_door_facing_left", "the_precious_eye_door_facing_right",
}

-- The colours a door is dealt, in the order they are dealt: what opens each.
Doors.Colours = { "red", "green", "yellow" }

-- Whether a door keeps its own cap.
function Doors.keeps(door: string): boolean
	return Kept[door] == true
end

local function startsWith(text: string, start: string): boolean
	return string.sub(text, 1, #start) == start
end

-- The colour of the cap of a data file, as the file names it.
function Doors.colourOf(file: string): string
	assert(startsWith(file, CapFile), file .. " is no door's cap.")
	local way = string.find(file, "_[^_]*$")
	return string.sub(file, #CapFile + 1, (way :: number) - 1)
end

-- The rules for the world given (mode:world()): its doors that have a cap, each with the cell of its room's map it is
-- left from. It fails where a door the rules name has no cap.
function Doors.rules(world)
	local capped = {}
	for _, exit in world.exits do
		local hasCap = false
		for _, cap in exit.caps do
			if startsWith(cap, CapFile) then
				hasCap = true
			end
		end
		if hasCap then
			capped[Common.exit(exit.room, exit.name)] = exit.left_from.x .. "," .. exit.left_from.y
		end
	end
	local missing = {}
	for _, set in { Kept, Plain, Follows } do
		for door in set do
			if not capped[door] then
				table.insert(missing, door)
			end
		end
	end
	for _, door in Follows do
		if not capped[door] then
			table.insert(missing, door)
		end
	end
	assert(#missing == 0, "No cap stands at the doors " .. table.concat(missing, ", ") .. ", which the rules of doors name.")
	local dealt = {}
	for door, cell in capped do
		if not Kept[door] and not Plain[door] and not Follows[door] then
			dealt[door] = cell
		end
	end
	local plain = {}
	for _, door in PlainList do
		table.insert(plain, Common.mapExit(door))
	end
	return { plain = plain, dealt = dealt }
end

-- The caps of the world whose exits lead as leadsTo says: so many pairs of doors dealt each colour as counts gives (by the
-- colour's name), drawn by random from the pairs that lead to each other and may both be dealt one, and every other door
-- blue. A pair drawn one of whose doors stands in a cell of its room another colour was dealt in stays blue, as Map Rando
-- leaves it, so that the map shows one colour a cell. No door of a room one of the objectives is marked in on the map is
-- dealt a colour. Each cap is { colour, rememberedAs }, rememberedAs empty for a blue one.
function Doors.deal(rules, leadsTo: (string) -> string?, counts, random, undealtRooms: { [string]: boolean })
	local caps = {}
	local blue = { colour = Blue, rememberedAs = "" }
	for _, door in rules.plain do
		if leadsTo(door) then
			caps[door] = blue
		end
	end
	for door in rules.dealt do
		if leadsTo(door) then
			caps[door] = blue
		end
	end
	local candidates = {}
	for _, one in Common.keys(rules.dealt) do
		local other = leadsTo(one)
		local oneRoom = Common.parts(one)
		if other and rules.dealt[other] and leadsTo(other) == one and one < other and not undealtRooms[oneRoom] and not undealtRooms[(Common.parts(other))] then
			table.insert(candidates, { one, other })
		end
	end
	local colours = {}
	for _, colour in Doors.Colours do
		for _ = 1, counts[colour] or 0 do
			table.insert(colours, colour)
		end
	end
	for colour in counts do
		assert(table.find(Doors.Colours, colour), "\"" .. colour .. "\" is no colour a door is dealt: red, green and yellow are.")
	end
	if #colours > #candidates then
		Common.shuffle(colours, random)
		colours = table.move(colours, 1, #candidates, 1, {})
	end
	local drawn = table.clone(candidates)
	Common.shuffle(drawn, random)
	local coloured = {}
	for at = 1, #colours do
		local one, other = drawn[at][1], drawn[at][2]
		local here = (Common.parts(one)) .. "@" .. rules.dealt[one]
		local there = (Common.parts(other)) .. "@" .. rules.dealt[other]
		if not coloured[here] and not coloured[there] then
			coloured[here], coloured[there] = true, true
			local cap = { colour = colours[at], rememberedAs = "door opened: " .. one }
			caps[one], caps[other] = cap, cap
		end
	end
	for door, main in Follows do
		if caps[main] then
			caps[door] = caps[main]
		end
	end
	return caps
end

-- What stands at the doors dealt the caps given, as the layout writes it (its heads): of those blue, only where a cap of
-- another colour stands as authored; and the doors grey in a randomizer game alone, which their scenes hold.
function Doors.heads(world, caps)
	local exits = {}
	for _, exit in world.exits do
		exits[Common.exit(exit.room, exit.name)] = exit
	end
	local heads = {}
	for _, door in Common.keys(caps) do
		local cap = caps[door]
		local exit = exits[door]
		local allBlue = true
		for _, file in exit.caps do
			if Doors.colourOf(file) ~= Blue then
				allBlue = false
			end
		end
		if not (cap.colour == Blue and allBlue) then
			local first = exit.caps[1]
			local way = string.sub(first, (string.find(first, "_[^_]*$") :: number) + 1)
			-- In the escape, Map Rando's Hyper Beam opens a door of any colour.
			table.insert(heads, {
				room = exit.room, exit = exit.name, data_file = CapFile .. cap.colour .. "_" .. way, remembered_as = cap.rememberedAs,
				plain_once = if cap.colour == Blue then "" else "escape_started", scene_holds = false,
			})
		end
	end
	for _, door in Common.keys(Doors.MadeGrey) do
		local exit = exits[door]
		local grey
		for _, file in exit.caps do
			if startsWith(file, CapFile .. "grey_") then
				grey = file
			end
		end
		assert(grey, "No grey cap stands at " .. door .. ", which a randomizer game makes grey.")
		table.insert(heads, { room = exit.room, exit = exit.name, data_file = grey, remembered_as = Doors.MadeGrey[door], plain_once = "", scene_holds = true })
	end
	return heads
end

return Doors
