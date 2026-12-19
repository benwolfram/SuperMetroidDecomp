-- Runs a file of the Randomizer's checks: every function the file returns, in the order of their names, each given the
-- worker a job of the mod's is given. What it gives is every failure, each named for its check, with its line.
local Run = {}

function Run.run(worker, file: string): { string }
	local checks = require(file)
	local names = {}
	for name, check in checks do
		if type(check) == "function" then
			table.insert(names, name)
		end
	end
	table.sort(names)
	local failures = {}
	for _, name in names do
		local ok, problem = pcall(checks[name], worker)
		if not ok then
			table.insert(failures, name .. ": " .. tostring(problem))
		end
	end
	return failures
end

return Run
