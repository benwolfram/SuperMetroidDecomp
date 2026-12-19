// The bridge between the game and Luau (#4973). Only numbers, booleans, text, handles and tables of them cross it, so
// that another language can stand behind the same boundary, and no error does: Luau raises its errors as C++ exceptions, which must
// never unwind through the game's frames, nor the game's through Luau's.
#include "lua.h"
#include "lualib.h"
#include "luacode.h"

#include <cstdio>
#include <cstdlib>
#include <cstring>
#include <initializer_list>

#if defined(_WIN32)
#define BRIDGE extern "C" __declspec(dllexport)
#else
#define BRIDGE extern "C" __attribute__((visibility("default")))
#endif

// A table crosses as its entries, each a key and a value (#5242): the game's typed values are laid out as tables of
// these, field by field, and read back the same way, with nothing written as text between.
// A function crosses from the code to the game as the file it is in and its name there, a line between them (#5242): what
// another state of the same code finds it by again (ModRequire, ModFind). It never crosses back.
enum Kind : int { KindNil = 0, KindBoolean = 1, KindNumber = 2, KindText = 3, KindHandle = 4, KindTable = 5, KindFunction = 6 };

struct Value
{
    int kind;
    int length; // the text's length; a table's count of entries
    double number; // a number; a boolean as 0 or 1; a handle's number, which a double holds exactly
    const char* text; // the text; a table's entries, an array of Entry
};

struct Entry
{
    Value key;
    Value value;
};

constexpr int MostValues = 16;

// Calls the game's function: how many results it wrote, or -1 with the error written.
typedef int (*CallGame)(void* context, int function, const Value* arguments, int count, Value* results, char* error, int errorSize);

// Tells the game the code goes on, every so many of its loops and calls: it never ends it, but the game may ask it to stop.
typedef void (*Goes)(void* context);

// Gives the text of the mod's file of code named, for require (#5242): 1, with the text, which stays the game's and lives
// until it is next asked; or 0 with the error written.
typedef int (*Source)(void* context, const char* name, const char** text, int* length, char* error, int errorSize);

constexpr unsigned TellsEvery = 1u << 16;

struct Mod
{
    lua_State* L;
    CallGame call;
    Goes goes;
    Source source;
    void* context;
    const volatile int* stop;
    unsigned turns;
};

static Mod* modOf(lua_State* L) { return static_cast<Mod*>(lua_callbacks(L)->userdata); }

static void put(lua_State* L, const Value& value)
{
    switch (value.kind)
    {
    case KindTable:
    {
        const Entry* entries = reinterpret_cast<const Entry*>(value.text);
        luaL_checkstack(L, 3, "a table from the game");
        lua_createtable(L, 0, value.length);
        for (int at = 0; at < value.length; at++)
        {
            put(L, entries[at].key);
            put(L, entries[at].value);
            lua_rawset(L, -3);
        }
        break;
    }
    case KindBoolean: lua_pushboolean(L, value.number != 0); break;
    case KindNumber: lua_pushnumber(L, value.number); break;
    case KindText: lua_pushlstring(L, value.text, size_t(value.length)); break;
    case KindHandle: lua_rawgeti(L, LUA_REGISTRYINDEX, int(value.number)); break;
    default: lua_pushnil(L); break;
    }
}

// Lets go of what reading a table out of Luau made (take): the game has copied it by now.
static void release(Value& value)
{
    if (value.kind != KindTable)
        return;
    Entry* entries = reinterpret_cast<Entry*>(const_cast<char*>(value.text));
    for (int at = 0; at < value.length; at++)
    {
        release(entries[at].key);
        release(entries[at].value);
    }
    free(entries);
    value = {};
}

static bool take(lua_State* L, int index, Value& value, int depth);

// Reads a table of the script's own, not a thing, as its entries; false where an entry does not cross.
static bool takeTable(lua_State* L, int index, Value& value, int depth)
{
    if (depth > 100)
        return false;
    luaL_checkstack(L, 3, "a table for the game");
    int count = 0;
    lua_pushnil(L);
    while (lua_next(L, index) != 0)
    {
        count++;
        lua_pop(L, 1);
    }
    Entry* entries = static_cast<Entry*>(calloc(size_t(count > 0 ? count : 1), sizeof(Entry)));
    value.kind = KindTable;
    value.length = 0;
    value.text = reinterpret_cast<const char*>(entries);
    lua_pushnil(L);
    while (lua_next(L, index) != 0)
    {
        int key = lua_type(L, -2);
        bool crosses = (key == LUA_TSTRING || key == LUA_TNUMBER) && value.length < count
            && take(L, lua_absindex(L, -2), entries[value.length].key, depth + 1)
            && take(L, lua_absindex(L, -1), entries[value.length].value, depth + 1);
        lua_pop(L, 1);
        if (!crosses)
        {
            lua_pop(L, 1);
            release(entries[value.length].key);
            release(entries[value.length].value);
            release(value);
            return false;
        }
        value.length++;
    }
    return true;
}

// Reads the value at an index; false where it is of a type that does not cross. A thing is the table the bridge made
// for it, known by its place in the table of things rather than by a field, which a script could write; any other table
// crosses as its entries, which release lets go of.
static bool take(lua_State* L, int index, Value& value)
{
    return take(L, index, value, 0);
}

static bool take(lua_State* L, int index, Value& value, int depth)
{
    value = {};
    index = lua_absindex(L, index);
    switch (lua_type(L, index))
    {
    case LUA_TNIL: case LUA_TNONE: return true;
    case LUA_TBOOLEAN: value.kind = KindBoolean; value.number = lua_toboolean(L, index); return true;
    case LUA_TNUMBER: value.kind = KindNumber; value.number = lua_tonumber(L, index); return true;
    case LUA_TSTRING:
    {
        size_t length = 0;
        value.kind = KindText;
        value.text = lua_tolstring(L, index, &length);
        value.length = int(length);
        return true;
    }
    case LUA_TTABLE:
    {
        index = lua_absindex(L, index);
        lua_getfield(L, LUA_REGISTRYINDEX, "things");
        lua_pushvalue(L, index);
        lua_rawget(L, -2);
        bool known = lua_isnumber(L, -1) != 0;
        double handle = lua_tonumber(L, -1);
        lua_pop(L, 2);
        if (!known)
            return takeTable(L, index, value, depth);
        value.kind = KindHandle;
        value.number = handle;
        return true;
    }
    case LUA_TFUNCTION:
    {
        // Its file and its name, kept on the stack in its place for as long as the call is under way: only a function given
        // itself crosses, none within a table.
        if (depth > 0)
            return false;
        lua_Debug ar;
        lua_pushvalue(L, index);
        if (!lua_getinfo(L, -1, "sn", &ar) || !ar.source || !ar.name || ar.source[0] != '=')
        {
            lua_pop(L, 1);
            return false;
        }
        lua_pop(L, 1);
        lua_pushfstring(L, "%s\n%s", ar.source + 1, ar.name);
        size_t length = 0;
        value.kind = KindFunction;
        value.text = lua_tolstring(L, -1, &length);
        value.length = int(length);
        lua_replace(L, index);
        return true;
    }
    default: return false;
    }
}

static int callGame(lua_State* L)
{
    Mod* mod = modOf(L);
    int function = lua_tointeger(L, lua_upvalueindex(1));
    int count = lua_gettop(L);
    if (count > MostValues)
        luaL_error(L, "%d values given where at most %d can be", count, MostValues);
    Value arguments[MostValues] = {};
    for (int at = 0; at < count; at++)
        if (!take(L, at + 1, arguments[at]))
        {
            for (int done = 0; done < at; done++)
                release(arguments[done]);
            luaL_error(L, "argument %d is a %s, which cannot be given to the game", at + 1, luaL_typename(L, at + 1));
        }
    Value results[MostValues] = {};
    char error[1024] = {};
    int given = mod->call(mod->context, function, arguments, count, results, error, int(sizeof(error)));
    for (int at = 0; at < count; at++)
        release(arguments[at]);
    if (given < 0)
        luaL_error(L, "%s", error);
    luaL_checkstack(L, given, "results");
    for (int at = 0; at < given; at++)
        put(L, results[at]);
    return given;
}

// Asked by Luau at every loop and call: the player has asked for the script to stop (#4973). Nothing else stops one.
static void interrupt(lua_State* L, int gc)
{
    if (gc >= 0)
        return;
    Mod* mod = modOf(L);
    if (++mod->turns % TellsEvery == 0)
        mod->goes(mod->context);
    if (*mod->stop == 0)
        return;
    luaL_where(L, 0);
    lua_pushstring(L, "stopped by the player");
    lua_concat(L, 2);
    lua_error(L);
}

static void drop(lua_State* L, const char* table, const char* name)
{
    if (table)
        lua_getglobal(L, table);
    else
        lua_pushvalue(L, LUA_GLOBALSINDEX);
    lua_pushnil(L);
    lua_setfield(L, -2, name);
    lua_pop(L, 1);
}

static void tell(lua_State* L, char* error, int errorSize);

// Compiles and runs the code of a file in a thread of its own, its globals its own over the libraries, which are closed to
// it, and leaves the table of functions it returns on the stack, kept as the module of its name.
static void run(lua_State* L, const char* name, const char* source, size_t length)
{
    lua_CompileOptions options = {};
    options.optimizationLevel = 1;
    options.debugLevel = 1;
    size_t size = 0;
    char* code = luau_compile(source, length, &options, &size);
    lua_State* thread = lua_newthread(L);
    luaL_sandboxthread(thread);
    lua_pushfstring(L, "=%s", name);
    int status = luau_load(thread, lua_tostring(L, -1), code, size, 0);
    free(code);
    lua_pop(L, 1);
    lua_xmove(thread, L, 1);
    lua_remove(L, -2);
    if (status != 0)
        lua_error(L);
    lua_call(L, 0, 1);
    if (!lua_istable(L, -1))
        luaL_error(L, "%s returns no table of functions", name);
    lua_getfield(L, LUA_REGISTRYINDEX, "modules");
    lua_pushvalue(L, -2);
    lua_setfield(L, -2, name);
    lua_pop(L, 1);
}

// require(file): the table of functions another file of the mod's code returns, run once, by its path among the mod's
// files (#5242). A file that requires itself, by way of others or not, fails as it does.
static int require(lua_State* L)
{
    const char* name = luaL_checkstring(L, 1);
    lua_getfield(L, LUA_REGISTRYINDEX, "modules");
    lua_getfield(L, -1, name);
    if (lua_istable(L, -1))
        return 1;
    if (lua_toboolean(L, -1))
        luaL_error(L, "%s requires itself, by way of the files it requires", name);
    lua_pop(L, 1);
    lua_pushboolean(L, 1);
    lua_setfield(L, -2, name);
    lua_pop(L, 1);
    Mod* mod = modOf(L);
    const char* source = nullptr;
    int length = 0;
    char error[1024] = {};
    if (!mod->source(mod->context, name, &source, &length, error, int(sizeof(error))))
        luaL_error(L, "%s", error);
    run(L, name, source, size_t(length));
    return 1;
}

static int open(lua_State* L)
{
    // Neither os nor debug: a script has no clock, no file and no way out of its own code.
    const luaL_Reg libraries[] = {
        {"", luaopen_base}, {LUA_TABLIBNAME, luaopen_table}, {LUA_STRLIBNAME, luaopen_string}, {LUA_MATHLIBNAME, luaopen_math},
        {LUA_BITLIBNAME, luaopen_bit32}, {LUA_UTF8LIBNAME, luaopen_utf8}, {LUA_COLIBNAME, luaopen_coroutine},
    };
    for (const luaL_Reg& library : libraries)
    {
        lua_pushcfunction(L, library.func, library.name);
        lua_pushstring(L, library.name);
        lua_call(L, 1, 0);
    }
    // What would make one play differ from the next: chance comes from the game alone.
    drop(L, "math", "random");
    drop(L, "math", "randomseed");
    for (const char* name : {"gcinfo", "collectgarbage", "getfenv", "setfenv", "newproxy", "print"})
        drop(L, nullptr, name);
    lua_newtable(L);
    lua_setfield(L, LUA_REGISTRYINDEX, "things");
    lua_newtable(L);
    lua_setfield(L, LUA_REGISTRYINDEX, "kinds");
    lua_newtable(L);
    lua_setfield(L, LUA_REGISTRYINDEX, "modules");
    lua_pushcfunction(L, require, "require");
    lua_setglobal(L, "require");
    return 0;
}

static void tell(lua_State* L, char* error, int errorSize)
{
    const char* text = lua_tostring(L, -1);
    snprintf(error, size_t(errorSize), "%s", text ? text : "an error that is not text");
    lua_pop(L, 1);
}

static void* allocate(void*, void* block, size_t, size_t size)
{
    if (size == 0)
    {
        free(block);
        return nullptr;
    }
    return realloc(block, size);
}

BRIDGE Mod* ModOpen(CallGame call, Goes goes, Source source, void* context, const int* stop, char* error, int errorSize)
{
    lua_State* L = lua_newstate(allocate, nullptr);
    if (!L)
    {
        snprintf(error, size_t(errorSize), "no memory for a mod's code");
        return nullptr;
    }
    Mod* mod = new Mod{L, call, goes, source, context, stop, 0};
    lua_callbacks(L)->userdata = mod;
    if (lua_cpcall(L, open, nullptr) != 0)
    {
        tell(L, error, errorSize);
        lua_close(L);
        delete mod;
        return nullptr;
    }
    lua_callbacks(L)->interrupt = interrupt;
    return mod;
}

BRIDGE void ModClose(Mod* mod)
{
    lua_close(mod->L);
    delete mod;
}

struct Offer { const char* kind; const char* name; int function; };

// Puts a kind's table of functions on the stack, made if there is none, for a kind offered and for one only known.
static int offer(lua_State* L)
{
    const Offer* offered = static_cast<const Offer*>(lua_tolightuserdata(L, 1));
    lua_getfield(L, LUA_REGISTRYINDEX, "kinds");
    lua_getfield(L, -1, offered->kind);
    if (lua_isnil(L, -1))
    {
        lua_pop(L, 1);
        lua_newtable(L);
        lua_pushvalue(L, -1);
        lua_setfield(L, -3, offered->kind);
    }
    if (!offered->name)
        return 0;
    lua_pushinteger(L, offered->function);
    lua_pushcclosure(L, callGame, offered->name, 1);
    lua_setfield(L, -2, offered->name);
    return 0;
}

// Offers one of the game's functions to the mod, as a method of the things of a kind; with no name, only has it know the kind.
BRIDGE int ModOffer(Mod* mod, const char* kind, const char* name, int function, char* error, int errorSize)
{
    Offer offered{kind, name, function};
    if (lua_cpcall(mod->L, offer, &offered) == 0)
        return 1;
    tell(mod->L, error, errorSize);
    return 0;
}

struct Load { const char* name; const char* code; size_t size; int module; };

static int load(lua_State* L)
{
    Load* loaded = static_cast<Load*>(lua_tolightuserdata(L, 1));
    if (loaded->code)
        run(L, loaded->name, loaded->code, loaded->size);
    else
    {
        lua_pushcfunction(L, require, "require");
        lua_pushstring(L, loaded->name);
        lua_call(L, 1, 1);
    }
    loaded->module = lua_ref(L, -1);
    return 0;
}

// Compiles and runs a file of code, and gives the number of the table of functions it returns; 0 for an error. It is the
// module of its name, which require then gives.
BRIDGE int ModLoad(Mod* mod, const char* name, const char* source, int length, char* error, int errorSize)
{
    luaL_sandbox(mod->L);
    Load loaded{name, source, size_t(length), 0};
    if (lua_cpcall(mod->L, load, &loaded) == 0)
        return loaded.module;
    tell(mod->L, error, errorSize);
    return 0;
}

// The number of the table of functions of the mod's file named, run as require runs it, once (#5242); 0 for an error.
BRIDGE int ModRequire(Mod* mod, const char* name, char* error, int errorSize)
{
    luaL_sandbox(mod->L);
    Load loaded{name, nullptr, 0, 0};
    if (lua_cpcall(mod->L, load, &loaded) == 0)
        return loaded.module;
    tell(mod->L, error, errorSize);
    return 0;
}

struct Find { int module; const char* name; int found; };

static int find(lua_State* L)
{
    Find* wanted = static_cast<Find*>(lua_tolightuserdata(L, 1));
    lua_rawgeti(L, LUA_REGISTRYINDEX, wanted->module);
    lua_rawgetfield(L, -1, wanted->name);
    if (lua_isnil(L, -1))
        return 0;
    if (!lua_isfunction(L, -1))
        luaL_error(L, "\"%s\" is a %s, not a function", wanted->name, luaL_typename(L, -1));
    wanted->found = lua_ref(L, -1);
    return 0;
}

// The number of a module's function; 0 where it has none, and -1 for an error.
BRIDGE int ModFind(Mod* mod, int module, const char* name, char* error, int errorSize)
{
    Find wanted{module, name, 0};
    if (lua_cpcall(mod->L, find, &wanted) == 0)
        return wanted.found;
    tell(mod->L, error, errorSize);
    return -1;
}

struct Thing { int module; const char* kind; int thing; };

static int make(lua_State* L)
{
    Thing* made = static_cast<Thing*>(lua_tolightuserdata(L, 1));
    // A thing is a table of the script's own to write in. What it lacks is looked for in the script's functions, laid
    // over what the game offers things of its kind.
    lua_newtable(L);
    lua_newtable(L);
    lua_newtable(L);
    lua_getfield(L, LUA_REGISTRYINDEX, "kinds");
    lua_getfield(L, -1, made->kind);
    if (lua_isnil(L, -1))
        luaL_error(L, "the game has no kind of thing named \"%s\"", made->kind);
    lua_pushnil(L);
    while (lua_next(L, -2) != 0)
    {
        lua_pushvalue(L, -2);
        lua_insert(L, -2);
        lua_rawset(L, -6);
    }
    lua_pop(L, 2);
    // One the game made has no functions of the script's.
    if (made->module != 0)
    {
        lua_rawgeti(L, LUA_REGISTRYINDEX, made->module);
        lua_pushnil(L);
        while (lua_next(L, -2) != 0)
        {
            lua_pushvalue(L, -2);
            lua_insert(L, -2);
            lua_rawset(L, -5);
        }
        lua_pop(L, 1);
    }
    lua_setfield(L, -2, "__index");
    lua_pushstring(L, "closed");
    lua_setfield(L, -2, "__metatable");
    lua_setmetatable(L, -2);
    made->thing = lua_ref(L, -1);
    lua_getfield(L, LUA_REGISTRYINDEX, "things");
    lua_pushvalue(L, -2);
    lua_pushinteger(L, made->thing);
    lua_rawset(L, -3);
    return 0;
}

// Makes the script's side of one of the game's things, and gives its handle; 0 for an error.
BRIDGE int ModMake(Mod* mod, int module, const char* kind, char* error, int errorSize)
{
    Thing made{module, kind, 0};
    if (lua_cpcall(mod->L, make, &made) == 0)
        return made.thing;
    tell(mod->L, error, errorSize);
    return 0;
}

static int forget(lua_State* L)
{
    int thing = *static_cast<int*>(lua_tolightuserdata(L, 1));
    lua_getfield(L, LUA_REGISTRYINDEX, "things");
    lua_rawgeti(L, LUA_REGISTRYINDEX, thing);
    lua_pushnil(L);
    lua_rawset(L, -3);
    lua_unref(L, thing);
    return 0;
}

// Forgets a thing that is gone: a script that kept it is told so when it next gives it to the game.
BRIDGE int ModForget(Mod* mod, int thing, char* error, int errorSize)
{
    if (lua_cpcall(mod->L, forget, &thing) == 0)
        return 1;
    tell(mod->L, error, errorSize);
    return 0;
}

// Calls a script's function: how many results it gave, or -1 with the error written. Text among the results is good
// until the mod's code is next called.
BRIDGE int ModCall(Mod* mod, int function, const Value* arguments, int count, Value* results, char* error, int errorSize)
{
    lua_State* L = mod->L;
    int top = lua_gettop(L);
    if (!lua_checkstack(L, count + 4))
    {
        snprintf(error, size_t(errorSize), "the mod's code calls itself too deeply");
        return -1;
    }
    lua_rawgeti(L, LUA_REGISTRYINDEX, function);
    for (int at = 0; at < count; at++)
        put(L, arguments[at]);
    if (lua_pcall(L, count, LUA_MULTRET, 0) != 0)
    {
        tell(L, error, errorSize);
        return -1;
    }
    int given = lua_gettop(L) - top;
    if (given > MostValues)
    {
        snprintf(error, size_t(errorSize), "the function gives %d values where at most %d can be", given, MostValues);
        lua_settop(L, top);
        return -1;
    }
    for (int at = 0; at < given; at++)
    {
        if (!take(L, top + 1 + at, results[at]))
        {
            for (int done = 0; done < at; done++)
                release(results[done]);
            snprintf(error, size_t(errorSize), "result %d is a %s, which cannot be given to the game", at + 1, luaL_typename(L, top + 1 + at));
            lua_settop(L, top);
            return -1;
        }
    }
    lua_settop(L, top);
    return given;
}

// Lets go of the tables among a call's results, once the game has read them.
BRIDGE void ModRelease(Value* values, int count)
{
    for (int at = 0; at < count; at++)
        release(values[at]);
}
