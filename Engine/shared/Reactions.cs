using Engine.Content;

namespace Engine.Shared;

/// <summary>
/// The reactions of something that can be hit. The one that applies to a hit is the one whose kinds the hit all
/// carries and that names the most of them; of several that name equally many, the first listed. Something with no
/// matching reaction takes the hit's full damage. Nothing is worked out from a hit's separate kinds.
/// </summary>
public sealed class Reactions
{
    /// <summary>The reactions, in the order they were listed.</summary>
    private readonly IReadOnlyList<Reaction> _reactions;

    /// <summary>The given reactions.</summary>
    public Reactions(IEnumerable<Reaction> reactions) => _reactions = [.. reactions];

    /// <summary>No reactions: every hit does its full damage.</summary>
    public static Reactions None { get; } = new([]);

    /// <summary>The reaction that applies to <paramref name="hit"/>.</summary>
    public Reaction To(Hit hit)
    {
        Reaction? best = null;
        foreach (Reaction reaction in _reactions)
        {
            if (!reaction.Kinds.All(hit.Carries))
                continue;
            if (best is null || reaction.Kinds.Count > best.Kinds.Count)
                best = reaction;
        }

        return best ?? Reaction.FullDamage;
    }

    /// <summary>The reactions <paramref name="list"/> writes, in its order; none when it writes none.</summary>
    /// <exception cref="InvalidDataException">One says when a status applies but names none.</exception>
    public static Reactions From(IReadOnlyDictionary<string, ReactionData>? list)
    {
        if (list is null)
            return None;
        var reactions = new List<Reaction>();
        foreach ((string name, ReactionData entry) in list)
        {
            ReactionDamage damage = entry.Damage ?? ReactionDamage.Full;
            string status = entry.Status ?? "";
            StatusWhen when = entry.StatusWhen ?? (status.Length > 0 ? StatusWhen.Always : StatusWhen.Never);
            if (when != StatusWhen.Never && status.Length == 0)
                throw new InvalidDataException($"The reaction \"{name}\" says when a status applies but names no status.");
            reactions.Add(new Reaction(
                [.. entry.Kinds.Select(kind => new HitKind(kind))], damage.Times, damage.Over, status, when,
                entry.StatusUpdates ?? 0,
                entry.UnhittableUpdates ?? 0,
                entry.StatusUnhittableUpdates ?? 0,
                entry.Passes ?? false,
                entry.Swallows ?? false,
                entry.Touches ?? false));
        }

        return new Reactions(reactions);
    }

}
