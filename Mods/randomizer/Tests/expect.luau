-- What the Randomizer's checks expect: each fails, saying what it expected, where it is not so.
local Expect = {}

local function shown(value): string
	return if type(value) == "string" then "\"" .. value .. "\"" else tostring(value)
end

function Expect.equal(expected, actual, what: string)
	if expected ~= actual then
		error(what .. ": " .. shown(expected) .. " was expected, and it is " .. shown(actual), 2)
	end
end

function Expect.isTrue(value: boolean, what: string)
	if not value then
		error(what, 2)
	end
end

function Expect.isFalse(value: boolean, what: string)
	if value then
		error(what .. ", and it is not so", 2)
	end
end

return Expect
