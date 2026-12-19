using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Rebirth.Scripting;

/// <summary>
/// The Luau code of one mod, apart from every other mod's. It reaches no file, network or clock, and no source of chance
/// but what the game offers it (<see cref="Offer"/>). Used on one thread, but for <see cref="Stop"/>.
/// </summary>
public sealed unsafe partial class LuauMod : IDisposable
{
    /// <summary>The most values one call gives or takes.</summary>
    public const int MostValues = 16;

    private const int ErrorSize = 1024;

    private readonly List<ModFunction> _offered = [];
    private readonly Action<LuauMod, long?> _goesOn;
    private readonly Func<string, string> _source;

    /// <summary>The text of the file <c>require</c> was last given, which Luau has compiled by the time it next asks.</summary>
    private byte* _required;

    /// <summary>The file each table of functions is of, by its number.</summary>
    private readonly Dictionary<int, string> _files = [];

    /// <summary>When the call of the code now under way began; null while none is. One the code brought about within another is the other's.</summary>
    private long? _began;

    /// <summary>Whether the game was told the call now under way goes on.</summary>
    private bool _told;

    /// <summary>The values last given the code as results, which Luau has copied by the time it next calls the game.</summary>
    private readonly List<Crossed> _given = [];
    private readonly int* _stop;
    private GCHandle _self;
    private nint _native;

    /// <summary>The exception one of the game's functions threw, kept while Luau returns from the code that called it.</summary>
    private Exception? _failure;

    /// <summary>Opens a mod's code, with none loaded.</summary>
    /// <param name="mod">What the mod is called, which its errors name.</param>
    /// <param name="goesOn">
    /// Told, now and then, that a call of the code goes on, and for how many milliseconds it has; and once such a call is
    /// over, with null. It may ask the code to <see cref="Stop"/>.
    /// </param>
    /// <param name="source">The text of the mod's file of code a path names, as <c>require</c> asks for it (#5242); it throws for one there is not.</param>
    public LuauMod(string mod, Action<LuauMod, long?> goesOn, Func<string, string> source)
    {
        Mod = mod;
        _goesOn = goesOn;
        _source = source;
        _stop = (int*)NativeMemory.AllocZeroed(sizeof(int));
        _self = GCHandle.Alloc(this, GCHandleType.Weak);
        byte* error = stackalloc byte[ErrorSize];
        _native = ModOpen(&Called, &Goes, &Sourced, GCHandle.ToIntPtr(_self), _stop, error, ErrorSize);
        if (_native == 0)
        {
            ModCodeException failed = Failed(error);
            Dispose();
            throw failed;
        }
    }

    /// <summary>What the mod is called.</summary>
    public string Mod { get; }

    /// <summary>Has the code know things of a kind that the game offers no function of.</summary>
    public void Know(string kind)
    {
        byte* error = stackalloc byte[ErrorSize];
        if (ModOffer(_native, kind, null, 0, error, ErrorSize) == 0)
            throw Failed(error);
    }

    /// <summary>Offers the mod's code one of the game's functions, as a method of things of a kind.</summary>
    public void Offer(string kind, string name, ModFunction function)
    {
        byte* error = stackalloc byte[ErrorSize];
        _offered.Add(function);
        if (ModOffer(_native, kind, name, _offered.Count - 1, error, ErrorSize) == 0)
            throw Failed(error);
    }

    /// <summary>Runs a file of code, and gives the number of the table of functions it returns.</summary>
    /// <param name="file">The file's name, which errors in it name.</param>
    /// <param name="source">Its text.</param>
    public int Load(string file, string source)
    {
        byte* error = stackalloc byte[ErrorSize];
        byte[] text = Encoding.UTF8.GetBytes(source);
        fixed (byte* start = text)
        {
            // It is the module of its name, which require gives again.
            bool outermost = Begin();
            int module = ModLoad(_native, file, start, text.Length, error, ErrorSize);
            End(outermost);
            if (module == 0)
                throw Failed(error);
            _files[module] = file;
            return module;
        }
    }

    /// <summary>Runs the mod's file of code <paramref name="file"/> as <c>require</c> does, once, and gives the number of the table of functions it returns.</summary>
    /// <exception cref="ModCodeException">It cannot be run.</exception>
    public int Require(string file)
    {
        ObjectDisposedException.ThrowIf(_native == 0, this);
        byte* error = stackalloc byte[ErrorSize];
        bool outermost = Begin();
        int module;
        try
        {
            module = ModRequire(_native, file, error, ErrorSize);
        }
        finally
        {
            End(outermost);
        }

        if (module == 0)
            throw Failed(error);
        _files[module] = file;
        return module;
    }

    /// <summary>The number of a function of a file's table, or null where it has none of that name.</summary>
    public int? Find(int module, string name)
    {
        byte* error = stackalloc byte[ErrorSize];
        int found = ModFind(_native, module, name, error, ErrorSize);
        return found switch { > 0 => found, 0 => null, _ => throw Failed(error, _files[module] + ":1: ") };
    }

    /// <summary>Makes the code's side of one of the game's things, whose functions are a file's, or none's where that is 0, and those offered its kind.</summary>
    public ModHandle Make(int module, string kind)
    {
        byte* error = stackalloc byte[ErrorSize];
        int thing = ModMake(_native, module, kind, error, ErrorSize);
        return thing != 0 ? new(thing) : throw Failed(error);
    }

    /// <summary>Forgets a thing that is gone; code that kept it fails when it next gives it to the game.</summary>
    public void Forget(ModHandle thing)
    {
        byte* error = stackalloc byte[ErrorSize];
        if (ModForget(_native, thing.Number, error, ErrorSize) == 0)
            throw Failed(error);
    }

    /// <summary>Calls a function of the mod's, and gives how many results it wrote.</summary>
    /// <exception cref="ModCodeException">The code, or a function of the game's it called, failed.</exception>
    public int Call(int function, ReadOnlySpan<ModValue> arguments, Span<ModValue> results)
    {
        ObjectDisposedException.ThrowIf(_native == 0, this);
        if (arguments.Length > MostValues)
            throw new ArgumentException($"At most {MostValues} values are given in one call.", nameof(arguments));
        byte* error = stackalloc byte[ErrorSize];
        Crossed* given = stackalloc Crossed[MostValues];
        Crossed* taken = stackalloc Crossed[MostValues];
        int count;
        bool outermost = Begin();
        try
        {
            for (int at = 0; at < arguments.Length; at++)
                given[at] = Crossed.From(arguments[at]);
            count = ModCall(_native, function, given, arguments.Length, taken, error, ErrorSize);
            GC.KeepAlive(this);
        }
        finally
        {
            for (int at = 0; at < arguments.Length; at++)
                given[at].Free();
            End(outermost);
        }

        if (count < 0)
            throw Failed(error);
        if (count > results.Length)
            throw new ModCodeException(Mod, $"a function gave {count} values where at most {results.Length} are wanted");
        try
        {
            for (int at = 0; at < count; at++)
                results[at] = taken[at].Value;
        }
        finally
        {
            ModRelease(taken, count);
        }

        return count;
    }

    /// <summary>Stops the code where it is, as the player asks when it hangs; it fails there, its line named. Called from any thread.</summary>
    public void Stop() => Volatile.Write(ref *_stop, 1);

    /// <summary>A call of the code begins; whether it is one the game makes, and not one within another.</summary>
    private bool Begin()
    {
        if (_began is not null)
            return false;
        (_began, _told) = (Environment.TickCount64, false);
        return true;
    }

    /// <summary>A call of the code is over. One that was stopped is stopped no more: the next runs.</summary>
    private void End(bool outermost)
    {
        if (!outermost)
            return;
        _began = null;
        Volatile.Write(ref *_stop, 0);
        if (_told)
            _goesOn(this, null);
    }

    /// <summary>The code goes on.</summary>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void Goes(nint context)
    {
        var mod = (LuauMod)GCHandle.FromIntPtr(context).Target!;
        try
        {
            mod._told = true;
            mod._goesOn(mod, Environment.TickCount64 - (mod._began ?? Environment.TickCount64));
        }
        catch (Exception exception)
        {
            // The boundary: nothing is thrown through Luau. The code is stopped, and fails with what the game did.
            mod._failure = exception;
            mod.Stop();
        }
    }

    /// <summary>The text of a file of the mod's code is asked for by <c>require</c>.</summary>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static int Sourced(nint context, byte* name, byte** text, int* length, byte* error, int errorSize)
    {
        var mod = (LuauMod)GCHandle.FromIntPtr(context).Target!;
        try
        {
            NativeMemory.Free(mod._required);
            mod._required = null;
            byte[] source = Encoding.UTF8.GetBytes(mod._source(Marshal.PtrToStringUTF8((nint)name)!));
            mod._required = (byte*)NativeMemory.Alloc((nuint)Math.Max(1, source.Length));
            source.CopyTo(new Span<byte>(mod._required, source.Length));
            *text = mod._required;
            *length = source.Length;
            return 1;
        }
        catch (Exception exception)
        {
            // The boundary: told to Luau as the error of the require that asked, and thrown again by what called the mod.
            mod._failure = exception;
            int written = Encoding.UTF8.GetBytes(exception.Message.AsSpan()[..Math.Min(exception.Message.Length, errorSize / 4)], new Span<byte>(error, errorSize - 1));
            error[written] = 0;
            return 0;
        }
    }

    /// <summary>Lets go of the code once nothing made from it is left.</summary>
    ~LuauMod() => Close();

    /// <inheritdoc/>
    public void Dispose()
    {
        Close();
        GC.SuppressFinalize(this);
    }

    private void Close()
    {
        if (_native != 0)
            ModClose(_native);
        _native = 0;
        if (!_self.IsAllocated)
            return;
        _self.Free();
        NativeMemory.Free(_stop);
        NativeMemory.Free(_required);
        _required = null;
        FreeGiven();
    }

    private void FreeGiven()
    {
        foreach (Crossed value in _given)
            value.Free();
        _given.Clear();
    }

    private ModCodeException Failed(byte* error, string at = "")
    {
        Exception? cause = _failure;
        _failure = null;
        return new(Mod, at + Marshal.PtrToStringUTF8((nint)error), cause);
    }

    /// <summary>One of the game's functions is called by the mod's code.</summary>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static int Called(nint context, int function, Crossed* arguments, int count, Crossed* results, byte* error, int errorSize)
    {
        var mod = (LuauMod)GCHandle.FromIntPtr(context).Target!;
        try
        {
            mod._failure = null;
            var given = new ValueBuffer();
            var written = new ValueBuffer();
            for (int at = 0; at < count; at++)
                given[at] = arguments[at].Value;
            int wrote = mod._offered[function](((ReadOnlySpan<ModValue>)given)[..count], written);
            mod.FreeGiven();
            for (int at = 0; at < wrote; at++)
            {
                results[at] = Crossed.From(written[at]);
                mod._given.Add(results[at]);
            }

            return wrote;
        }
        catch (Exception exception)
        {
            // The boundary: kept, told to Luau as an error at the line that called, and thrown again by what called the mod.
            mod._failure = exception;
            int length = Encoding.UTF8.GetBytes(exception.Message.AsSpan()[..Math.Min(exception.Message.Length, errorSize / 4)], new Span<byte>(error, errorSize - 1));
            error[length] = 0;
            return -1;
        }
    }

    [InlineArray(MostValues)]
    private struct ValueBuffer
    {
        private ModValue _first;
    }

    /// <summary>A value as the bridge lays it out.</summary>
    [StructLayout(LayoutKind.Sequential)]
    private struct Crossed
    {
        private int _kind;
        private int _length;
        private double _number;
        private byte* _text;

        /// <summary><paramref name="value"/> laid out for the bridge: its text, or a table's entries, made here, which <see cref="Free"/> lets go of.</summary>
        public static Crossed From(ModValue value)
        {
            var crossed = new Crossed { _kind = (int)value.Kind, _number = value.Crossing };
            if (value.Kind == ModValueKind.Table)
            {
                IReadOnlyList<KeyValuePair<ModValue, ModValue>> entries = value.Entries;
                var laid = (Crossed*)NativeMemory.AllocZeroed((nuint)Math.Max(1, entries.Count * 2), (nuint)sizeof(Crossed));
                crossed._text = (byte*)laid;
                for (int at = 0; at < entries.Count; at++)
                {
                    laid[at * 2] = From(entries[at].Key);
                    laid[at * 2 + 1] = From(entries[at].Value);
                    crossed._length = at + 1;
                }

                return crossed;
            }

            if (value.Kind != ModValueKind.Text)
                return crossed;
            int length = Encoding.UTF8.GetByteCount(value.Text);
            crossed._text = (byte*)NativeMemory.Alloc((nuint)length + 1);
            crossed._length = Encoding.UTF8.GetBytes(value.Text, new Span<byte>(crossed._text, length));
            return crossed;
        }

        public readonly ModValue Value => (ModValueKind)_kind switch
        {
            ModValueKind.Nil => ModValue.Nil,
            ModValueKind.Boolean => ModValue.Of(_number != 0),
            ModValueKind.Number => ModValue.Of(_number),
            ModValueKind.Text => ModValue.Of(Encoding.UTF8.GetString(_text, _length)),
            ModValueKind.Thing => ModValue.Of(new ModHandle((int)_number)),
            ModValueKind.Table => ModValue.Of(Entries()),
            ModValueKind.Function => ModValue.OfFunction(Encoding.UTF8.GetString(_text, _length)),
            _ => throw new InvalidOperationException($"The bridge gave a value of kind {_kind}."),
        };

        /// <summary>A table's entries as the bridge laid them, each a key and a value.</summary>
        private readonly List<KeyValuePair<ModValue, ModValue>> Entries()
        {
            var laid = (Crossed*)_text;
            var entries = new List<KeyValuePair<ModValue, ModValue>>(_length);
            for (int at = 0; at < _length; at++)
                entries.Add(new(laid[at * 2].Value, laid[at * 2 + 1].Value));
            return entries;
        }

        /// <summary>Lets go of what <see cref="From"/> made for it: its text, or a table's entries and what they hold.</summary>
        public readonly void Free()
        {
            if (_kind == (int)ModValueKind.Table && _text is not null)
            {
                var laid = (Crossed*)_text;
                for (int at = 0; at < _length * 2; at++)
                    laid[at].Free();
            }

            NativeMemory.Free(_text);
        }
    }

    private const string Library = "rebirth_luau";

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    private static partial nint ModOpen(delegate* unmanaged[Cdecl]<nint, int, Crossed*, int, Crossed*, byte*, int, int> call, delegate* unmanaged[Cdecl]<nint, void> goes,
        delegate* unmanaged[Cdecl]<nint, byte*, byte**, int*, byte*, int, int> source, nint context, int* stop, byte* error, int errorSize);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    private static partial void ModClose(nint mod);

    [LibraryImport(Library, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    private static partial int ModOffer(nint mod, string kind, string? name, int function, byte* error, int errorSize);

    [LibraryImport(Library, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    private static partial int ModLoad(nint mod, string name, byte* source, int length, byte* error, int errorSize);

    [LibraryImport(Library, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    private static partial int ModRequire(nint mod, string name, byte* error, int errorSize);

    [LibraryImport(Library, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    private static partial int ModFind(nint mod, int module, string name, byte* error, int errorSize);

    [LibraryImport(Library, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    private static partial int ModMake(nint mod, int module, string kind, byte* error, int errorSize);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    private static partial int ModForget(nint mod, int thing, byte* error, int errorSize);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    private static partial int ModCall(nint mod, int function, Crossed* arguments, int count, Crossed* results, byte* error, int errorSize);

    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    private static partial void ModRelease(Crossed* values, int count);
}
