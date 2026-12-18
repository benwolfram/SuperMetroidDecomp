using System.Text.RegularExpressions;
using Rebirth.Values;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.EffectActors;
using SoundRequestPriority = SuperMetroid.Core.Compatibility.SoundRequestPriority;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>What every enemy's data file is written with, whatever class its Godot type reads it as.</summary>
internal static partial class EngineEnemy
{
    /// <summary>
    /// The kinds whose old entity runs a hurt behaviour of its own in place of its behaviour (an override of
    /// <c>RunHurt</c>): the Metroid, the two Torizos, Ridley in Norfair, Phantoon and Draygon.
    /// </summary>
    internal static readonly HashSet<EnemyDefinitionId> HasHurtBehaviourOfItsOwn =
    [
        EnemyDefinitionId.Metroid, EnemyDefinitionId.BombTorizo, EnemyDefinitionId.GoldenTorizo, EnemyDefinitionId.Ridley,
        EnemyDefinitionId.PhantoonBody, EnemyDefinitionId.DraygonBody,
    ];

    /// <summary>
    /// The enemies whose own reaction to a shot only marks it without an impact, doing them no harm: the shootable
    /// shutter and the Kamer, which a shot sets off. A shot that does them no harm shows no dud, and a plasma beam
    /// flies on.
    /// </summary>
    internal static readonly HashSet<EnemyDefinitionId> ShotsOnlyStrike = [EnemyDefinitionId.ShutterShootable, EnemyDefinitionId.Kamer];

    /// <summary>
    /// The places of an enemy none of whose pictures is cut plainly from the enemies' sheets: one put together with a
    /// body on a sheet of its own, or one that shows only what another enemy's sheets hold.
    /// </summary>
    internal static IReadOnlyDictionary<string, IReadOnlyList<string>> NoPlaces { get; } =
        new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);

    /// <summary>A collider, from the place of what it belongs to.</summary>
    internal static Box Box(int left, int top, int width, int height) => new() { Left = left, Top = top, Width = width, Height = height };
}

/// <summary>
/// One enemy's data file for the Godot game, gathered a part at a time: what every enemy has, from the old game's
/// list of enemies, and then whatever its own kind adds.
/// </summary>
/// <typeparam name="TValues">The class its Godot type reads the file as.</typeparam>
internal sealed partial class EngineEnemy<TValues>
    where TValues : EnemyValues, new()
{
    private readonly EngineAssetTree _tree;
    private readonly EngineSheets _sheets;
    private readonly EnemyDefinitionId _id;
    private readonly string _file;
    private readonly Dictionary<string, TimelineData> _timelines = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Box> _colliders = new(StringComparer.Ordinal);

    /// <summary>
    /// The data file <paramref name="file"/> of the enemy the old game lists as <paramref name="id"/>, shown by the
    /// pictures <paramref name="pictures"/>, which lie in the places <paramref name="places"/>, each cut from the
    /// sheets given for it.
    /// </summary>
    internal EngineEnemy(EngineAssetTree tree, EngineSheets sheets, string file, EnemyDefinitionId id, EngineSheetPictures pictures,
        IReadOnlyDictionary<string, IReadOnlyList<string>> places)
    {
        _tree = tree;
        _sheets = sheets;
        _id = id;
        _file = file;
        Pictures = pictures;
        Places = places;
        // An enemy a fight brings into a room is listed apart from those rooms place.
        Definition = RoomEnemyDefinitionCatalog.ById.TryGetValue(id, out RoomEnemyDefinition placed)
            ? placed
            : RoomEnemyAuxiliaryDefinitionCatalog.Definitions.TryGetValue(id, out RoomEnemyDefinition brought)
                ? brought
                : throw new InvalidDataException($"The old game lists no enemy {id}.");
        // Every enemy that moves by a curve of speeds moves by the one curve the old game has.
        if (Data is IFollowsSpeedCurve curved)
            curved.SpeedCurveFile = EngineAssetWriter.SpeedCurveFile;
        Data.MaxHealth = Definition.Health;
        Data.ContactDamage = Definition.Damage;
        // A weapon's hit makes the old enemy flash that much longer than its own flash, and nearly every hit is a weapon's.
        Data.HurtFlashUpdates = Definition.HurtFlashFrames + EnemyCollisionDefinitions.WeaponHurtFlashExtension;

        // The old game holds nearly every enemy still while it is hurt. One whose response is its species' own goes on
        // with its ordinary behaviour, unless the species has a hurt behaviour to run in its place: those the Godot
        // types run themselves, held or not as they say.
        if (Definition.HurtResponse == EnemyHurtResponse.SpeciesOwn && !EngineEnemy.HasHurtBehaviourOfItsOwn.Contains(id))
            Data.StunnedWhileHurt = false;
        Data.PictureOffset = new Point { X = pictures.OffsetX, Y = pictures.OffsetY };
        // Where it stands against Samus as it enters; one that stands behind her, as nearly all do, says nothing.
        if (Definition.Stacking != EnemyStacking.BehindSamus)
        {
            Data.Standing = Definition.Stacking switch
            {
                EnemyStacking.Frontmost => Standing.Frontmost,
                EnemyStacking.InFrontOfSamus => Standing.InFront,
                EnemyStacking.JustBehindSamus => Standing.JustBehind,
                EnemyStacking.FarBehindSamus => Standing.FarBehind,
                EnemyStacking.Rearmost => Standing.Rearmost,
                _ => throw new InvalidDataException($"The old game's enemy {id} stands at {Definition.Stacking}, which has no name here."),
            };
        }

        // One whose every picture the cartridge draws in front of all the room's tiles is drawn there.
        if (pictures.Depth == SuperMetroid.Core.Assets.ActorDepth.InFront)
            Data.InFrontOfTiles = true;
        Data.Reactions = EngineReactions.Of(Definition, shotsOnlyStrike: EngineEnemy.ShotsOnlyStrike.Contains(id));
        Data.Drops = EngineAssetWriter.Drops(Definition.Drops);
        Data.Death = EngineAssetWriter.Death(Definition.DeathExplosion);
        // A shot's hurt cry and the sound of being frozen each join only a queue holding at most two.
        if (Definition.HurtSoundEffect is { } cry && EngineNames.Sound(cry) is not null)
            Data.HurtSound = EngineNames.Sound(cry, SoundRequestPriority.Low);
        Data.StatusSounds = new(StringComparer.Ordinal) { ["frozen"] = EngineNames.Sound(RoomSound.EnemyFrozen, SoundRequestPriority.Low) };
        // A shot or a bomb that does it no harm leaves the dud's flash where it is, with the dud's sound, and is spent.
        Data.Dud = new EnemyEffectData
        {
            Effect = EngineAssetWriter.EffectFile(RoomEffectActorKind.DudShot),
            Sound = EngineNames.Sound(SamusSound.DudShot, SoundRequestPriority.Low),
        };
    }

    /// <summary>What the old game's list of enemies says of it.</summary>
    internal RoomEnemyDefinition Definition { get; }

    /// <summary>Its pictures.</summary>
    internal EngineSheetPictures Pictures { get; }

    /// <summary>
    /// The places its pictures are shown from, each with the sheets they were cut from: its own folder, or, for one
    /// drawn in a look of the room's own, the folder of each look's set. A change of its colours is written for these.
    /// </summary>
    internal IReadOnlyDictionary<string, IReadOnlyList<string>> Places { get; }

    /// <summary>The file's values so far.</summary>
    internal TValues Data { get; } = new();

    /// <summary>
    /// The picture of one of its frames, found by the name the extracted sheets keep the frame under; none for the
    /// frame that shows nothing.
    /// </summary>
    internal string Picture(EnemyFrameId frame) =>
        frame == EnemyFrameId.PointAtOrigin ? "" : Pictures.Of(EnemySheetDefinitions.FrameName(frame));

    /// <summary>Gives it values of the class its type reads.</summary>
    internal EngineEnemy<TValues> With(Action<TValues> give)
    {
        give(Data);
        return this;
    }

    /// <summary>
    /// Sizes the scene's colliders of these names by the half-width and half-height the old game gives the enemy,
    /// about its place.
    /// </summary>
    internal EngineEnemy<TValues> BodyColliders(params ReadOnlySpan<string> names)
    {
        foreach (string name in names)
            Collider(name, -Definition.Radius.X, -Definition.Radius.Y, Definition.Radius.X * 2, Definition.Radius.Y * 2);
        return this;
    }

    /// <summary>Sizes one of the scene's colliders, from the enemy's place.</summary>
    internal EngineEnemy<TValues> Collider(string name, int left, int top, int width, int height) =>
        Collider(name, EngineEnemy.Box(left, top, width, height));

    /// <summary>Sizes one of the scene's colliders, from the enemy's place.</summary>
    internal EngineEnemy<TValues> Collider(string name, Box box)
    {
        _colliders[name] = box;
        return this;
    }

    /// <summary>Adds the timeline of one of the old game's animations, under the name the Godot game plays it by.</summary>
    internal EngineEnemy<TValues> Timeline<TSegment, TEvent>(
        string name, AnimationSegments<TSegment, EnemyFrameId, TEvent> segments, Animation<TSegment> animation, Func<TEvent, string?> cue)
        where TSegment : struct
        where TEvent : notnull
    {
        _timelines[name] = EngineTimelines.Of(segments, animation, Picture, cue);
        return this;
    }

    /// <summary>
    /// Adds a timeline as the one above is added, with <paramref name="hiddenFirst"/> updates of nothing shown before
    /// its first beat: for an enemy the old game sets up with its list to be read some turns late.
    /// </summary>
    internal EngineEnemy<TValues> TimelineAfter<TSegment, TEvent>(
        string name, AnimationSegments<TSegment, EnemyFrameId, TEvent> segments, Animation<TSegment> animation, Func<TEvent, string?> cue,
        int hiddenFirst)
        where TSegment : struct
        where TEvent : notnull
    {
        (List<IAnimationBeat<EnemyFrameId, TEvent>> lead, List<IAnimationBeat<EnemyFrameId, TEvent>>? cycle) = EngineTimelines.Played(segments, animation);
        lead.Insert(0, new AnimationHiddenBeat<EnemyFrameId, TEvent>(hiddenFirst));
        _timelines[name] = EngineTimelines.Of<EnemyFrameId, TEvent>(lead, cycle, Picture, cue);
        return this;
    }

    /// <summary>Adds the timeline of an animation whose events the Godot game hears none of.</summary>
    internal EngineEnemy<TValues> Timeline<TSegment, TEvent>(
        string name, AnimationSegments<TSegment, EnemyFrameId, TEvent> segments, Animation<TSegment> animation)
        where TSegment : struct
        where TEvent : notnull =>
        Timeline(name, segments, animation, static (TEvent _) => null);

    /// <summary>
    /// Adds a timeline for each of the old game's animations that begins at a named segment and whose events the Godot
    /// game hears none of: the name the Godot game plays it by, and the segment.
    /// </summary>
    internal EngineEnemy<TValues> Looks<TSegment, TEvent>(
        AnimationSegments<TSegment, EnemyFrameId, TEvent> segments, Func<TSegment, Animation<TSegment>> startingWith,
        params ReadOnlySpan<(string Name, TSegment Segment)> named)
        where TSegment : struct
        where TEvent : notnull
    {
        foreach ((string name, TSegment segment) in named)
            Timeline(name, segments, startingWith(segment));
        return this;
    }

    /// <summary>
    /// Adds a timeline for each of the old game's animations that begins at a named segment, with what each of its
    /// events becomes.
    /// </summary>
    internal EngineEnemy<TValues> Looks<TSegment, TEvent>(
        AnimationSegments<TSegment, EnemyFrameId, TEvent> segments, Func<TSegment, Animation<TSegment>> startingWith, Func<TEvent, string?> cue,
        params ReadOnlySpan<(string Name, TSegment Segment)> named)
        where TSegment : struct
        where TEvent : notnull
    {
        foreach ((string name, TSegment segment) in named)
            Timeline(name, segments, startingWith(segment), cue);
        return this;
    }

    /// <summary>Adds a timeline already made.</summary>
    internal EngineEnemy<TValues> Timeline(string name, TimelineData timeline)
    {
        _timelines[name] = timeline;
        return this;
    }

    /// <summary>The timelines it has so far, by name.</summary>
    internal IReadOnlyDictionary<string, TimelineData> Timelines => _timelines;

    private string? _pictureSets;

    /// <summary>
    /// Makes every picture its timelines name one of several sets of its pictures, which the Godot enemy picks between
    /// by what it puts for <paramref name="placeholder"/>: the pictures' folder is named with the placeholder after
    /// it, and each set is the folder of that name with something put for it.
    /// </summary>
    internal EngineEnemy<TValues> PictureSets(string placeholder)
    {
        _pictureSets = placeholder;
        return this;
    }

    /// <summary>Cuts another set of its pictures, in one of its sheet's shades, into the folder named as its own with <paramref name="after"/> added.</summary>
    /// <exception cref="InvalidDataException">Its own pictures are not cut from one sheet.</exception>
    internal EngineEnemy<TValues> ShadedSet(string after, string shade)
    {
        const string family = SheetFamilies.AssetFamilyNames.EnemySheetDirectoryName;
        string sheet = Places.TryGetValue(Folder, out IReadOnlyList<string>? own) && own.Count == 1
            ? own[0]
            : throw new InvalidDataException($"The pictures of {_file} are not cut from one sheet, to be cut again in the shade {shade}.");
        _sheets.CutShade(_tree, family, Folder + after, sheet, shade);
        FlashShaded(Folder + after, family, sheet, shade, SuperMetroid.Core.Enemies.Drawing.EnemyShades.HurtFlash.Key);
        return FlashShaded(Folder + after, family, sheet, shade, SuperMetroid.Core.Enemies.Drawing.EnemyShades.Frozen.Key, frozen: true);
    }

    /// <summary>
    /// Adds, to the colours it is shown in while its hurt flash shows (<see cref="EnemyValues.HurtColours"/>), those
    /// for a set of its pictures cut in one of a sheet's shades and kept in <paramref name="place"/>: each colour as
    /// the shade shows it, as the flash shows the colour it came from. The flash is the sheet's shade
    /// <paramref name="flash"/>, whose colours are named for the pictures as the sheet has them, which a set cut in a
    /// shade does not show. One with no flash colours, or whose sheet has no such flash shade, is left as it is. The
    /// colours of its frozen look (<see cref="EnemyValues.FrozenColours"/>) are added to the same way, by that look's
    /// shade, where <paramref name="frozen"/> is asked.
    /// </summary>
    /// <exception cref="InvalidDataException">One colour of the set would flash as two.</exception>
    internal EngineEnemy<TValues> FlashShaded(string place, string family, string sheet, string shade, string flash, bool frozen = false)
    {
        if ((frozen ? Data.FrozenColours : Data.HurtColours) is not { } colours || !_sheets.HasShade(family, sheet, flash))
            return this;
        static string Written(int colour) => colour.ToString("x6", System.Globalization.CultureInfo.InvariantCulture);
        var shaded = new Dictionary<(int Colour, int Region), int>();
        foreach (ShadeSwap swap in _sheets.ShadeSwaps(family, sheet, shade))
            shaded[(swap.From, swap.Region)] = swap.To;
        if (!colours.TryGetValue(place, out Dictionary<string, string>? into))
            colours[place] = into = new(StringComparer.Ordinal);
        foreach (ShadeSwap swap in _sheets.ShadeSwaps(family, sheet, flash))
        {
            int from = shaded.TryGetValue((swap.From, swap.Region), out int inRegion) ? inRegion
                : shaded.TryGetValue((swap.From, ShadeSwap.Everywhere), out int everywhere) ? everywhere : swap.From;
            if (from == swap.To)
                continue;
            string key = swap.Region == ShadeSwap.Everywhere ? Written(from) : $"{Written(from)}/{swap.Region}";
            if (into.TryGetValue(key, out string? had) && had != Written(swap.To))
                throw new InvalidDataException($"The colour {key} of the pictures in {place} would flash as {had} and as {Written(swap.To)}.");
            into[key] = Written(swap.To);
        }

        return this;
    }

    /// <summary>Writes the file.</summary>
    internal void Write()
    {
        if (_pictureSets is { } placeholder)
        {
            foreach (TimelineData timeline in _timelines.Values)
            {
                foreach (TimelineStepData step in timeline.Steps)
                {
                    if (step.Picture is { } picture && picture.StartsWith(Folder + "/", StringComparison.Ordinal))
                        step.Picture = Folder + placeholder + picture[Folder.Length..];
                }
            }
        }

        if (_colliders.Count > 0)
            Data.Colliders = _colliders;
        if (_timelines.Count > 0)
            Data.Timelines = _timelines;
        if (_shots.Count > 0)
            Data.Shots = _shots;

        string json = Data.Serialize();
        // One shown in looks has no pictures cut in its own folder, so nothing of its data may name one there.
        if (_pictureSets is not null && Texts(json).FirstOrDefault(NamesOwnPicture) is { } named)
            throw new InvalidDataException($"The data file {_file} names the picture {named}, which is not cut: its pictures are shown only from its looks' folders.");
        _tree.WriteData(_file, json);
    }

    /// <summary>Whether a text of its data names a picture cut directly in its own folder.</summary>
    private bool NamesOwnPicture(string text) =>
        text.StartsWith(Folder + "/", StringComparison.Ordinal) && text.EndsWith(".png", StringComparison.Ordinal) && !text[(Folder.Length + 1)..].Contains('/');

    /// <summary>Every text of a data file as written: the paths a file names are written without escapes.</summary>
    private static IEnumerable<string> Texts(string json) => EngineEnemy.Texts().Matches(json).Select(match => match.Groups[1].Value);
}

/// <summary>What every enemy's data file is written with: finding the texts of a written file.</summary>
internal static partial class EngineEnemy
{
    /// <summary>A text of a written data file, without its quotes.</summary>
    [GeneratedRegex("\"((?:[^\"\\\\]|\\\\.)*)\"")]
    internal static partial Regex Texts();
}
