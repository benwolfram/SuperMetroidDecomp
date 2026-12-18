using Engine.Content;
using Engine.Shared;
using Engine.Ui;
using Game.Compatibility;

namespace Game.Enemies;

/// <summary>
/// Mother Brain's colours as her fight changes them, each a change of the colours of her pictures that the cartridge
/// loads into her palettes ("colours"). Each effect her fight reaches stands as a layer of its own, and they are laid
/// one over another in the order the fight reaches them: her brain's grey as she fakes her death and its return, the
/// colours of her second phase, her beam's rainbow and the colours it restores, the grey the giant Metroid drains her
/// to, her revival from it, the colours of how hurt she is, and her body's death. Once her brain falls from her body it
/// keeps the colours it had, and only its own grey as it becomes her corpse changes them.
/// </summary>
/// <remarks>
/// <code>
/// "colours": {
///   "phase_two": change, "fake_death_to_grey": [change], "fake_death_from_grey": [change],
///   "rainbow": [change], "drained_rainbow": 6, "restored": change, "to_grey": [change], "from_grey": [change],
///   "health": [{ "least": 9000, "colours": change }], "death": [change], "corpse": [change]
/// }
/// </code>
/// Each change is a <see cref="ColourChange"/> of her brain and neck's pictures and her body's; "health" lists the
/// bands from the highest, each with the least health it holds.
/// </remarks>
public sealed class MotherBrainColours
{
    /// <summary>The name her colours are shown under.</summary>
    public const string Source = "Colours";

    private readonly ColourChange _phaseTwo, _restored;
    private readonly ColourChange[] _fakeDeathToGrey, _fakeDeathFromGrey, _rainbow, _toGrey, _fromGrey, _death, _corpse;
    private readonly (int Least, ColourChange Colours)[] _health;
    private readonly int _drainedRainbow;

    // The layer each effect shows, none before it is reached.
    private ColourChange? _brainGrey, _beam, _drain, _revival, _hurt, _dying, _corpseGrey;
    private bool _secondPhase;

    /// <summary>The layers her brain kept as it fell from her body, or none while it is on it.</summary>
    private ColourChange[]? _keptByBrain;

    /// <summary>How many changes each thing was last shown, by the count of changes made: a thing is shown them again only after one more.</summary>
    private readonly Dictionary<IRecoloured, int> _shown = [];
    private int _changes;

    /// <summary>Reads her colours from her data's "colours".</summary>
    /// <exception cref="InvalidDataException">A list is empty, or the rainbow left after her beam runs out is not one of the rainbow's.</exception>
    public MotherBrainColours(MotherBrainColoursData colours)
    {
        ArgumentNullException.ThrowIfNull(colours);
        static ColourChange[] Steps(List<ColourChangeData> steps, string name) => steps.Count > 0
            ? [.. steps.Select(ColourChange.From)]
            : throw new InvalidDataException($"Mother Brain's colours list no step of \"{name}\".");
        _phaseTwo = ColourChange.From(colours.PhaseTwo);
        _restored = ColourChange.From(colours.Restored);
        _fakeDeathToGrey = Steps(colours.FakeDeathToGrey, "fake_death_to_grey");
        _fakeDeathFromGrey = Steps(colours.FakeDeathFromGrey, "fake_death_from_grey");
        _rainbow = Steps(colours.Rainbow, "rainbow");
        _toGrey = Steps(colours.ToGrey, "to_grey");
        _fromGrey = Steps(colours.FromGrey, "from_grey");
        _death = Steps(colours.Death, "death");
        _corpse = Steps(colours.Corpse, "corpse");
        _health = [.. colours.Health.Select(band => (band.Least, ColourChange.From(band.Colours)))];
        if (_health.Length == 0 || _health[^1].Least != 0)
            throw new InvalidDataException("Mother Brain's colours of how hurt she is do not end with a band that holds all health down to none.");
        _drainedRainbow = colours.DrainedRainbow;
        if (_drainedRainbow < 0 || _drainedRainbow >= _rainbow.Length)
            throw new InvalidDataException($"Mother Brain's rainbow left after her beam runs out is its step {_drainedRainbow}, of {_rainbow.Length}.");
    }

    /// <summary>The steps of her brain's grey as she fakes her death, and of its return.</summary>
    public int FakeDeathSteps => _fakeDeathToGrey.Length;

    /// <summary>The steps of the grey the giant Metroid drains her to, and of her revival from it.</summary>
    public int DrainSteps => _toGrey.Length;

    /// <summary>The steps of her body's death.</summary>
    public int DeathSteps => _death.Length;

    /// <summary>The steps of her brain's grey as it becomes her corpse.</summary>
    public int CorpseSteps => _corpse.Length;

    /// <summary>Shows step <paramref name="step"/> of her brain's grey as she fakes her death.</summary>
    public void ShowFakeDeathGrey(int step) => Change(ref _brainGrey, _fakeDeathToGrey[step]);

    /// <summary>Shows step <paramref name="step"/> of her brain's colours' return from the grey of her faked death.</summary>
    public void ShowFakeDeathReturn(int step) => Change(ref _brainGrey, _fakeDeathFromGrey[step]);

    /// <summary>Shows the colours of her second phase, which her rising loads.</summary>
    public void ShowSecondPhase()
    {
        _secondPhase = true;
        _changes++;
    }

    /// <summary>Shows the rainbow's step <paramref name="step"/>, counted on round the rainbow.</summary>
    public void ShowRainbow(int step) => Change(ref _beam, _rainbow[step % _rainbow.Length]);

    /// <summary>Shows the rainbow she is left in as her beam runs out on the giant Metroid.</summary>
    public void ShowDrainedRainbow() => Change(ref _beam, _rainbow[_drainedRainbow]);

    /// <summary>Shows the colours her beam restores as it ends.</summary>
    public void ShowRestored() => Change(ref _beam, _restored);

    /// <summary>Shows step <paramref name="step"/> of the grey the giant Metroid drains her to.</summary>
    public void ShowDrain(int step) => Change(ref _drain, _toGrey[step]);

    /// <summary>Shows step <paramref name="step"/> of her revival from the drain's grey.</summary>
    public void ShowRevival(int step) => Change(ref _revival, _fromGrey[step]);

    /// <summary>Shows the colours of the band <paramref name="health"/> lies in.</summary>
    public void ShowHealth(int health) => Change(ref _hurt, _health.First(band => health >= band.Least).Colours);

    /// <summary>Shows step <paramref name="step"/> of her body's death.</summary>
    public void ShowDeath(int step) => Change(ref _dying, _death[step]);

    /// <summary>Her brain falls from her body: it keeps the colours it shows now, and only its corpse's grey changes them from here.</summary>
    public void KeepOnBrain()
    {
        _keptByBrain ??= [.. Own()];
        _changes++;
    }

    /// <summary>Shows step <paramref name="step"/> of her brain's grey as it becomes her corpse.</summary>
    public void ShowCorpse(int step) => Change(ref _corpseGrey, _corpse[step]);

    /// <summary>Shows her colours on her brain, which keeps its own once it has fallen.</summary>
    public void ShowOnBrain(IRecoloured brain) =>
        Show(brain, _keptByBrain is { } kept ? [.. kept, .. Layer(_corpseGrey)] : Own());

    /// <summary>Shows her colours on a joint of her neck, or on her body.</summary>
    public void ShowOn(IRecoloured part) => Show(part, Own());

    /// <summary>Every layer of her own colours, in the order they are laid.</summary>
    private IEnumerable<ColourChange> Own() =>
    [
        .. Layer(_brainGrey), .. _secondPhase ? [_phaseTwo] : Array.Empty<ColourChange>(),
        .. Layer(_beam), .. Layer(_drain), .. Layer(_revival), .. Layer(_hurt), .. Layer(_dying),
    ];

    private static ColourChange[] Layer(ColourChange? change) => change is null ? [] : [change];

    private void Change(ref ColourChange? layer, ColourChange shown)
    {
        if (ReferenceEquals(layer, shown))
            return;
        layer = shown;
        _changes++;
    }

    /// <summary>Shows <paramref name="layers"/>, each over those before it, on a thing not shown them since the last change.</summary>
    private void Show(IRecoloured target, IEnumerable<ColourChange> layers)
    {
        if (_shown.TryGetValue(target, out int shown) && shown == _changes)
            return;
        IReadOnlyList<ColourSwap> swaps = [];
        foreach (ColourChange layer in layers)
            swaps = CartridgeColours.LaidOver(swaps, layer.On(target));
        target.Recolour(Source, swaps);
        _shown[target] = _changes;
    }
}
