-- Checks of the objectives (#5068): what each choice of OBJECTIVES gives, how the logic finishes a world only by them, and
-- how the game's layout holds them.
local Expect = require("tests/expect.luau")
local Common = require("randomizer/common.luau")
local Settings = require("randomizer/settings.luau")
local Generate = require("randomizer/generate.luau")
local Logic = require("randomizer/logic.luau")
local World = require("randomizer/world.luau")
local Traversal = require("randomizer/traversal.luau")
local Objectives = require("randomizer/objectives.luau")

local Checks = {}

-- The logic counts on no way past the barriers before the objectives are done: with Kraid's room led to by nothing the
-- world is finished with no objectives and cannot be with the bosses', which are all done where it can be.
function Checks.the_logic_finishes_a_world_only_by_its_objectives(worker)
	local world = worker:world()
	local logic = Logic.read(worker:read_data(Settings.LogicFile))
	local settings = Generate.settings(worker, "easy")
	local leads, _, items = Generate.authored(world)
	local everything = Generate.everything(settings, items, Generate.typeOf(world))
	for _, choice in Objectives.Choices do
		local objectives = Objectives.of(choice, worker:random(7))
		local reached = Traversal.of(World.ofLeads(logic, leads, nil, objectives), everything, settings)
		Expect.isTrue(reached.finishes, choice .. ": the world can be finished")
		for _, objective in objectives do
			Expect.isTrue(reached.flags[Objectives.flagOf(objective)] == true, choice .. ": " .. objective .. " is done")
		end
	end
	local kraid = Common.sceneOf("brinstar/kraid")
	local function withoutKraid(exit: string): string?
		local to = leads[exit]
		return if to and (Common.parts(to)) ~= kraid then to else nil
	end
	Expect.isTrue(Traversal.of(World.new(logic, withoutKraid), everything, settings).finishes, "with no objectives Kraid need not be reached")
	Expect.isFalse(Traversal.of(World.new(logic, withoutKraid, nil, { "kraid" }), everything, settings).finishes, "with him an objective he must be reached")
end

-- Each choice gives four objectives but NONE, which gives none, RANDOM's drawn from them all and listed in their order;
-- and the layout holds each by what play records as it is done, its words, its kind's words, its room and the cells of
-- its map marked.
function Checks.each_choice_gives_its_objectives_and_the_layout_holds_them(worker)
	for _, choice in Objectives.Choices do
		Expect.equal(if choice == "none" then 0 else 4, #Objectives.of(choice, worker:random(1)), choice .. ": how many it gives")
	end
	local laid = Objectives.laid({ "kraid", "golden_torizo" })
	Expect.equal("kraid_defeated", laid[1].done, "what Kraid's records")
	Expect.equal("objective_kraid", laid[1].words, "Kraid's words")
	Expect.equal("objectives_bosses", laid[1].kind, "Kraid's kind's words")
	Expect.equal("rooms/brinstar/kraid.room", laid[1].room, "the room marked for Kraid")
	Expect.equal(4, #laid[1].cells, "the cells marked for Kraid")
	-- Golden Torizo's upper cells are left for his items to be seen on.
	Expect.equal(1, laid[2].cells[1].y, "the first row marked for Golden Torizo")
	for _, objective in laid do
		Expect.isTrue(worker:read_data("languages/english.json")[objective.words] ~= nil, objective.words .. " are words of the mod's")
		Expect.isTrue(worker:read_data("languages/english.json")[objective.kind] ~= nil, objective.kind .. " are words of the mod's")
	end
end

return Checks
