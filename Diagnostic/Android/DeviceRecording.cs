using System.Globalization;
using System.Text;
using Godot;

namespace Engine.Core;

/// <summary>
/// Records the device while the demos play, once a second (#4942): how hot Android says it is, its battery's warmth and
/// the speed of every core, which tell a game that is slow from a device that slowed itself down. It stands where the
/// Windows diagnostic's recording of the processor does, which Android lets no app make. A value the device does not tell
/// is left empty.
/// </summary>
public sealed partial class DeviceRecording : Node
{
    /// <summary>The file it is written to, beside the run's frame times.</summary>
    public const string File = "device.csv";

    /// <summary>The folder of the cores, and the file of a core's speed now, in kilohertz.</summary>
    private const string Cores = "/sys/devices/system/cpu", Speed = "cpufreq/scaling_cur_freq";

    /// <summary>The intent Android keeps of the battery's last state, and its warmth in it, in tenths of a degree.</summary>
    private const string BatteryChanged = "android.intent.action.BATTERY_CHANGED", Temperature = "temperature";

    private readonly StringBuilder _rows = new();
    private readonly int[] _cores = [.. Directory.GetDirectories(Cores, "cpu*")
        .Select(Path.GetFileName)
        .Where(name => name!.Length > 3 && name[3..].All(char.IsAsciiDigit))
        .Select(name => int.Parse(name![3..], CultureInfo.InvariantCulture))
        .Order()];

    private GodotObject? _activity, _power, _battery;

    /// <summary>The seconds since the last row.</summary>
    private double _sinceRow;

    /// <summary>Whether Android tells how hot it says it is: from Android 10, its API level 29, which Godot gives first of its version.</summary>
    private readonly bool _tellsHeat = int.Parse(OS.GetVersion().Split('.')[0], CultureInfo.InvariantCulture) >= 29;

    /// <inheritdoc/>
    public override void _Ready()
    {
        Name = nameof(DeviceRecording);
        _activity = Godot.Engine.GetSingleton("AndroidRuntime").Call("getActivity").AsGodotObject()
            ?? throw new InvalidOperationException("Android runs the diagnostic in no activity.");
        _power = _activity.Call("getSystemService", "power").AsGodotObject()
            ?? throw new InvalidOperationException("Android gives no power service.");
        _battery = JavaClassWrapper.Wrap("android.content.IntentFilter").Call("IntentFilter", BatteryChanged).AsGodotObject()
            ?? throw new InvalidOperationException("Android makes no filter for the battery's state.");

        _rows.Append(CultureInfo.InvariantCulture, $"# {OS.GetModelName()}, {OS.GetProcessorName()}, Android {OS.GetVersion()}\n");
        _rows.Append("time,thermal_status,battery_c");
        foreach (int core in _cores)
            _rows.Append(CultureInfo.InvariantCulture, $",cpu{core}_mhz");
        _rows.Append('\n');

        Sample();
    }

    /// <summary>
    /// A row each second, counted by the frames' own time: the game's Android engine is built without Godot's timer,
    /// which the game does not use (Tools/AndroidEngine/rebirth.gdbuild). A frame longer than a second gives one row.
    /// </summary>
    public override void _Process(double delta)
    {
        _sinceRow += delta;
        if (_sinceRow < 1)
            return;
        _sinceRow %= 1;
        Sample();
    }

    /// <summary>Writes what it recorded into <paramref name="folder"/>, the run's own.</summary>
    public void WriteInto(string folder) => System.IO.File.WriteAllText(Path.Combine(folder, File), _rows.ToString());

    /// <summary>One row.</summary>
    private void Sample()
    {
        _rows.Append(DateTime.Now.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture)).Append(',');
        if (_tellsHeat)
            _rows.Append(_power!.Call("getCurrentThermalStatus").AsInt32().ToString(CultureInfo.InvariantCulture));
        _rows.Append(',');
        if (_activity!.Call("registerReceiver", default(Variant), _battery!).AsGodotObject() is { } state
            && state.Call("hasExtra", Temperature).AsBool())
        {
            _rows.Append((state.Call("getIntExtra", Temperature, 0).AsInt32() / 10.0).ToString(CultureInfo.InvariantCulture));
        }

        foreach (int core in _cores)
            _rows.Append(',').Append(Megahertz(core));
        _rows.Append('\n');
    }

    /// <summary>A core's speed now, empty for one that is off or that the maker lets no app read, as Android keeps it.</summary>
    private static string Megahertz(int core)
    {
        string file = Path.Combine(Cores, $"cpu{core}", Speed);
        try
        {
            return (long.Parse(System.IO.File.ReadAllText(file).Trim(), CultureInfo.InvariantCulture) / 1000).ToString(CultureInfo.InvariantCulture);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return "";
        }
    }
}
