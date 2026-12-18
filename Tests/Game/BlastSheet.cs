using System.Text.Json;
using Game.Effects;
using Godot;

namespace Game.Tests;

/// <summary>
/// A one-off for #3999, not committed: plays each weapon blast's designed 3D effect (<see cref="BlastInDepth"/>) through
/// its life at the game's sixty updates a second (run with --fixed-fps 60), capturing it at the middle of each of the
/// blast's pictures, four times the game's pixels, for the comparison sheet beside those pictures.
/// </summary>
public partial class BlastSheet : Node
{
    private const string Assets = @"C:\Users\Service Account\SuperMetroidDecomp\.worktrees\widescreen\godot\assets";
    private const string Out = @"C:\Users\Service Account\SuperMetroidDecomp\.worktrees\widescreen\test-temp\fx\blast_sheet";
    private const int Scale = 4;

    private static readonly (string Row, string Timeline)[] Blasts =
    [
        ("power", "samus/shots/power/burst.json"), ("ice", "samus/shots/ice/burst.json"), ("plasma", "samus/shots/plasma/burst.json"),
        ("plasma_ice", "samus/shots/plasma_ice/burst.json"), ("spazer", "samus/shots/spazer/burst.json"), ("spazer_ice", "samus/shots/spazer_ice/burst.json"),
        ("missile", "samus/shots/missile_burst.json"), ("super_missile", "samus/shots/super_missile_burst.json"),
        ("bomb", "samus/shots/bomb_burst_timeline.json"), ("dud", "effects/dud_shot.json"),
        ("enemy_small", "effects/enemy_death_small.json"), ("enemy_normal", "effects/enemy_death_normal.json"),
        ("enemy_contact", "effects/enemy_death_samus_contact.json"), ("small_explosion", "effects/small_explosion.json"),
        ("eye_door_spit_burst", "enemies/eye_door_spit/burst.json"), ("eye_door_spit_shot", "enemies/eye_door_spit/shot.json"),
    ];

    /// <summary>The enemy spits built in 3D (SpitInDepth): each picture shown on its own for a while, then captured.</summary>
    private static readonly (string Row, string Picture)[] Spits =
    [
        ("fune_fireball", "enemies/fune/fireball_left/projectile_fune_namihe_fireball_left_trailing.png"),
        ("fune_fireball", "enemies/fune/fireball_left/projectile_fune_namihe_fireball_left_round.png"),
        ("fune_fireball", "enemies/fune/fireball_left/projectile_fune_namihe_fireball_left_dissolving.png"),
        ("eye_door_spit", "enemies/eye_door_spit/fired/projectile_eye_door_ball_ring_faint.png"),
        ("eye_door_spit", "enemies/eye_door_spit/fired/projectile_eye_door_ball_ring.png"),
        ("eye_door_spit", "enemies/eye_door_spit/fired/projectile_eye_door_ball_ring_cored.png"),
        ("eye_door_spit", "enemies/eye_door_spit/fired/projectile_eye_door_ball_whole.png"),
    ];

    private int _spit = -1;
    private SpitInDepth? _spitting;
    private Node2D? _lights;
    private int _spitAge;

    private readonly List<string> _manifest = [];
    private SubViewport? _view;
    private int _blast = -1;
    private BlastInDepth? _playing;
    private List<(string Picture, int At)> _captures = [];
    private int _update;
    private int _settle;

    public override void _Ready()
    {
        try
        {
            Directory.CreateDirectory(Out);
            _view = new SubViewport { Size = new Vector2I(64 * Scale, 64 * Scale), OwnWorld3D = true, Msaa3D = Viewport.Msaa.Msaa4X, RenderTargetUpdateMode = SubViewport.UpdateMode.Always };
            var camera = new Camera3D
            {
                Projection = Camera3D.ProjectionType.Orthogonal, Size = 64, Near = 1, Far = 400, Position = new Vector3(0, 0, 100),
                Environment = new Godot.Environment { BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = Colors.Black },
            };
            _view.AddChild(camera);
            AddChild(_view);
            camera.Current = true;
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    public override void _Process(double delta)
    {
        try
        {
            if (_view is null)
                return;
            if (_settle-- > 0)
                return;
            if (_playing is null)
            {
                if (_blast + 1 >= Blasts.Length)
                {
                    if (StepSpits())
                        return;
                    File.WriteAllLines(Path.Combine(Out, "manifest.jsonl"), _manifest);
                    GD.Print("[sheet] done");
                    GetTree().Quit(0);
                    return;
                }

                _blast++;

                // Each picture is captured at the middle of the updates it is shown for.
                using JsonDocument steps = JsonDocument.Parse(File.ReadAllText(Path.Combine(Assets, Blasts[_blast].Timeline)));
                _captures = [];
                int at = 0;
                foreach (JsonElement step in steps.RootElement.GetProperty("steps").EnumerateArray())
                {
                    int updates = step.GetProperty("updates").GetInt32();
                    _captures.Add((step.GetProperty("picture").GetString()!, at + updates / 2));
                    at += updates;
                }

                string first = _captures[0].Picture;
                _playing = BlastInDepth.Begin(_view, first, MostColoured(Image.LoadFromFile(Path.Combine(Assets, first))), new Engine.Content.ContentLibrary(Assets))
                    ?? throw new InvalidOperationException($"{first} begins no blast.");
                _update = 0;
            }

            // The capture of the update just drawn, then the next update.
            int index = _captures.FindIndex(capture => capture.At == _update - 1);
            if (index >= 0)
            {
                string saved = Path.Combine(Out, $"{_blast:00}_{index}.png");
                _view.GetTexture().GetImage().SavePng(saved);
                _manifest.Add(JsonSerializer.Serialize(new { row = Blasts[_blast].Row, picture = _captures[index].Picture, render = saved }));
            }

            if (_update > _captures[^1].At + 1)
            {
                _playing.Free();
                _playing = null;
                _settle = 3;
                return;
            }

            _playing.Show(Vector3.Zero, 1 / 60f);
            _update++;
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>Plays the spits one after another, each shown for twenty updates and captured; false once they are all done.</summary>
    private bool StepSpits()
    {
        if (_view is null)
            return false;
        _lights ??= new Node2D();
        if (_lights.GetParent() is null)
            AddChild(_lights);
        if (_spitting is not null && _spitAge >= 20)
        {
            string saved = Path.Combine(Out, $"spit_{_spit:00}.png");
            _view.GetTexture().GetImage().SavePng(saved);
            _manifest.Add(JsonSerializer.Serialize(new { row = Spits[_spit].Row, picture = Spits[_spit].Picture, render = saved }));
            _spitting.Free();
            _spitting = null;
            _settle = 3;
            return true;
        }

        if (_spitting is null)
        {
            if (++_spit >= Spits.Length)
                return false;
            string picture = Spits[_spit].Picture;
            _spitting = new SpitInDepth(_view, _lights, SpitInDepth.Of(picture) ?? throw new InvalidOperationException($"{picture} is no spit."));
            _spitAge = 0;
        }

        Texture2D shown = ImageTexture.CreateFromImage(Image.LoadFromFile(Path.Combine(Assets, Spits[_spit].Picture)));
        _spitting.Show(Vector2.Zero, Vector3.Zero, Spits[_spit].Picture, shown, colour => colour, 1 / 60f, Vector2.Zero, given: 1);
        _spitAge++;
        return true;
    }

    private static Color MostColoured(Image image)
    {
        image.Convert(Image.Format.Rgba8);
        Color coloured = Colors.White;
        float most = -1;
        for (int y = 0; y < image.GetHeight(); y++)
        {
            for (int x = 0; x < image.GetWidth(); x++)
            {
                Color colour = image.GetPixel(x, y);
                if (colour.A >= 0.5f && colour.S * colour.V > most)
                    (most, coloured) = (colour.S * colour.V, colour);
            }
        }

        return coloured;
    }

    private void Fail(Exception exception)
    {
        Console.Error.WriteLine(exception.ToString());
        GetTree().Quit(1);
    }
}
