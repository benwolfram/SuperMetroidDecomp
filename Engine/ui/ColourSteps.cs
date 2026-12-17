namespace Engine.Ui;

/// <summary>
/// Steps of colours played over time on whatever they are shown on: each step shows some colours of the pictures as
/// other colours for a number of updates (<see cref="ColourChange"/>). Whoever owns one gives it its turn each
/// update; a room's <c>ColourEffect</c> plays one on the room's pictures, and a screen that is no room plays its own
/// on what it shows. The colours are changed by a shader where the pictures are drawn; no picture is kept twice.
/// </summary>
/// <remarks>
/// Its steps are data:
/// <code>
/// { "steps": [ { "updates": 8, "colours": { "tiles/norfair": { "f8a800": "f8d038", "c05800/1": "e08010" } }, "sound": "room_thunder" },
///              { "updates": 8, "colours": { } } ],
///   "loops_to": 0 }
/// </code>
/// Each step lasts its "updates". A step may name a "sound", which is handed back as the step begins for its owner
/// to ask for. After the last step it goes back to the step "loops_to" names; with none it stays on its last step.
/// Its first update shows its first step.
/// </remarks>
public sealed class ColourSteps
{
    private readonly List<(int Updates, ColourChange Colours, string Sound)> _steps = [];
    private readonly List<float> _lights = [];
    private readonly List<IRecoloured> _shownOn = [];
    private readonly int? _loopsTo;
    private readonly string _source;
    private int _at = -1;
    private int _left;

    /// <summary>Reads the steps from <paramref name="data"/>; its changes are kept under <paramref name="source"/> on what it is shown on.</summary>
    public ColourSteps(ColourStepsData data, string source)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentException.ThrowIfNullOrEmpty(source);
        _source = source;
        foreach (ColourStepData step in data.Steps)
        {
            if (step.Updates < 1)
                throw new InvalidDataException($"A step of the colours of {source} lasts {step.Updates} updates, where it must last at least 1.");
            _steps.Add((step.Updates, ColourChange.From(step.Colours), step.Sound ?? ""));
            Godot.Color[] shown = [.. step.Colours.Values.SelectMany(colours => colours.Values).Select(ColourChange.ReadShownColour)];
            _lights.Add(shown.Length == 0 ? 0 : shown.Average(colour => colour.Luminance));
        }

        if (_steps.Count == 0)
            throw new InvalidDataException($"The colours of {source} list no step.");
        _loopsTo = data.LoopsTo;
        if (_loopsTo is { } loop && (loop < 0 || loop >= _steps.Count))
            throw new InvalidDataException($"The colours of {source} loop to {loop}, which names no step of them.");
    }

    /// <summary>Whether its first step has been shown since it was made or last stopped.</summary>
    public bool HasBegun => _at >= 0;

    /// <summary>The step shown now, counted from the first; -1 before it has begun.</summary>
    public int At => _at;

    /// <summary>How light the colours its step now shows are on average, from nought to one; nought before it has begun.</summary>
    public float Light => _at < 0 ? 0 : _lights[_at];

    /// <summary>Whether it shows its last step.</summary>
    public bool IsOnLastStep => _at == _steps.Count - 1;

    /// <summary>Shows the steps on <paramref name="target"/> as well, from the next step begun on.</summary>
    public void ShowOn(IRecoloured target)
    {
        ArgumentNullException.ThrowIfNull(target);
        if (!_shownOn.Contains(target))
            _shownOn.Add(target);
    }

    /// <summary>
    /// Plays one update: the first shows the first step, and each later one counts the step shown down and begins
    /// the next when it is over. Returns the sound of a step begun on this update; empty when none began or it names none.
    /// </summary>
    public string Step()
    {
        if (_at < 0)
            return Begin(0);
        if (--_left > 0)
            return "";
        int next = _at + 1;
        if (next == _steps.Count)
        {
            // With nowhere to go back to, it stays on its last step.
            if (_loopsTo is not { } loop)
            {
                _left = 1;
                return "";
            }

            next = loop;
        }

        return Begin(next);
    }

    /// <summary>
    /// Shows its first step's colours on what it is shown on, before it has begun: for one whose pictures are shown
    /// before its first update, which still begins that step as it would have (#4604). Asks for nothing.
    /// </summary>
    /// <exception cref="InvalidOperationException">It has begun.</exception>
    public void ShowFirst()
    {
        if (HasBegun)
            throw new InvalidOperationException("Its first step is shown before it begins, not after.");
        foreach (IRecoloured target in _shownOn)
            _steps[0].Colours.ShowOn(target, _source);
    }

    /// <summary>Begins again at the first step, and returns its sound.</summary>
    public string Restart() => Begin(0);

    /// <summary>Takes its colours back from everything it is shown on; played again, it begins at its first step.</summary>
    public void Stop()
    {
        foreach (IRecoloured target in _shownOn)
            target.Recolour(_source, []);
        _at = -1;
    }

    /// <summary>Begins a step: its colours are shown, and its sound returned.</summary>
    private string Begin(int step)
    {
        _at = step;
        _left = _steps[step].Updates;
        foreach (IRecoloured target in _shownOn)
            _steps[step].Colours.ShowOn(target, _source);
        return _steps[step].Sound;
    }
}
