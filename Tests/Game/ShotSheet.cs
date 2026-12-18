using System.Reflection;
using System.Text.Json;
using Engine.Content;
using Game.Effects;
using Godot;

namespace Game.Tests;

/// <summary>
/// A one-off for #3999, not committed: renders every beam combination's shot pictures, uncharged and charged, facing
/// right, through ShotsInDepth's own building of a shot's 3D body, at four times the game's pixels, and writes each
/// render with a list of what it is for the contact sheet.
/// </summary>
public partial class ShotSheet : Node
{
    private const string Assets = @"C:\Users\Service Account\SuperMetroidDecomp\.worktrees\widescreen\godot\assets";
    private const string Out = @"C:\Users\Service Account\SuperMetroidDecomp\.worktrees\widescreen\test-temp\fx\shot_sheet";
    private const int Scale = 4;

    private readonly List<(string Row, string Picture)> _cells = [];
    private readonly List<string> _manifest = [];
    private SubViewport? _view;
    private MeshInstance3D? _body;
    private int _at = -1;
    private int _wait;

    public override void _Ready()
    {
        try
        {
            Directory.CreateDirectory(Out);
            using JsonDocument beam = JsonDocument.Parse(File.ReadAllText(Path.Combine(Assets, "samus/weapons/beam.json")));
            JsonElement root = beam.RootElement;
            Add("power", root.GetProperty("projectile").GetProperty("timeline").GetString()!);
            foreach (JsonElement shot in root.GetProperty("charged_shots").EnumerateArray())
                Add("power charged", shot.GetProperty("projectile").GetProperty("timeline").GetString()!);
            foreach (JsonProperty named in root.GetProperty("variants").EnumerateObject())
            {
                JsonElement variant = named.Value;
                string name = named.Name;
                foreach ((string kind, string label) in new[] { ("shots", name), ("charged_shots", name + " charged") })
                {
                    if (!variant.TryGetProperty(kind, out JsonElement shots) || shots.ValueKind != JsonValueKind.Array)
                        continue;
                    foreach (JsonElement shot in shots.EnumerateArray())
                        Add(label, shot.GetProperty("projectile").GetProperty("timeline").GetString()!);
                }
            }

            _view = new SubViewport { Size = new Vector2I(58 * Scale, 48 * Scale), OwnWorld3D = true, Msaa3D = Viewport.Msaa.Msaa4X, RenderTargetUpdateMode = SubViewport.UpdateMode.Always };
            var camera = new Camera3D
            {
                Projection = Camera3D.ProjectionType.Orthogonal, Size = 48, Near = 1, Far = 400, Position = new Vector3(0, 0, 100),
                Environment = new Godot.Environment
                {
                    BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = Colors.Black,
                    AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = Colors.White, AmbientLightEnergy = 0.75f,
                },
            };
            _view.AddChild(camera);
            _view.AddChild(new DirectionalLight3D { Rotation = new Vector3(Mathf.DegToRad(-40), Mathf.DegToRad(-35), 0), LightEnergy = 0.6f });
            _body = new MeshInstance3D();
            _view.AddChild(_body);
            AddChild(_view);
            camera.Current = true;
            GD.Print($"[sheet] {_cells.Count} pictures");
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>Every picture of a shot's timeline facing right, under its row.</summary>
    private void Add(string row, string timeline)
    {
        string file = Path.Combine(Assets, timeline.Replace("{direction}", "right"));
        using JsonDocument steps = JsonDocument.Parse(File.ReadAllText(file));
        foreach (JsonElement step in steps.RootElement.GetProperty("steps").EnumerateArray())
        {
            string picture = step.GetProperty("picture").GetString()!;
            if (!_cells.Contains((row, picture)))
                _cells.Add((row, picture));
        }
    }

    public override void _Process(double delta)
    {
        try
        {
            if (_view is null || _body is null)
                return;
            if (_wait-- > 0)
                return;
            if (_at >= 0)
            {
                string saved = Path.Combine(Out, $"{_at:000}.png");
                _view.GetTexture().GetImage().SavePng(saved);
                _manifest.Add(JsonSerializer.Serialize(new { row = _cells[_at].Row, picture = _cells[_at].Picture, render = saved }));
            }

            _at++;
            if (_at >= _cells.Count)
            {
                File.WriteAllLines(Path.Combine(Out, "manifest.jsonl"), _manifest);
                GD.Print("[sheet] done");
                GetTree().Quit(0);
                return;
            }

            ShotModel.Dress(_body, ShotModel.Build(Image.LoadFromFile(Path.Combine(Assets, _cells[_at].Picture))));
            _wait = 3;
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    private void Fail(Exception exception)
    {
        Console.Error.WriteLine(exception.ToString());
        GetTree().Quit(1);
    }
}
