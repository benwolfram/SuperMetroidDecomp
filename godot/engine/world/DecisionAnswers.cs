using Engine.Content;
using Rebirth.Json;

namespace Engine.World;

/// <summary>
/// The answers the mods laid over the assets give the game's decisions (<see cref="Decision"/>), from the data file the
/// game names (<see cref="Core.GameDefinition.DecisionsFile"/>): each by the decision's name, an answer outright or one
/// that holds under a condition (<see cref="Condition"/>), the other answer standing where it does not:
/// <code>
/// { "spark_costs_nothing": true,
///   "respin": { "when": { "player_collected": "space_jump" }, "answer": true } }
/// </code>
/// The game's own assets answer none. They are worked out once as the mods are laid, so that a decision no mod answers
/// costs one look.
/// </summary>
public sealed class DecisionAnswers
{
    private readonly Dictionary<string, (bool Answer, Condition? When)> _answers = new(StringComparer.Ordinal);

    private DecisionAnswers()
    {
    }

    /// <summary>The answers of the file at <paramref name="path"/> to <paramref name="asked"/>, the decisions the game has; none where no mod gives the file.</summary>
    /// <exception cref="ContentException">The file answers what is not asked, or gives what is no answer.</exception>
    public static DecisionAnswers Read(ContentLibrary content, string path, IEnumerable<Decision> asked)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(asked);
        var answers = new DecisionAnswers();
        if (path.Length == 0 || !content.Has(path))
            return answers;
        HashSet<string> names = [.. asked.Select(decision => decision.Name)];
        content.ReadData(path, text =>
        {
            foreach ((string name, JsonValue answer) in ((JsonObject)JsonValue.Parse(text)).Members)
            {
                if (!names.Contains(name))
                    throw new JsonReadException(name, answer.Line, "is no decision of the game's");
                // Null leaves a decision as the game has it, where a mod beneath answers it.
                if (answer is not JsonNull)
                    answers._answers[name] = Answer(name, answer);
            }
        });
        return answers;
    }

    private static (bool, Condition?) Answer(string name, JsonValue given) => given switch
    {
        JsonBoolean outright => (outright.Value, null),
        JsonObject { Members.Count: 2 } held when held["when"] is { } when && held["answer"] is JsonBoolean answer =>
            (answer.Value, PlacedSettings.ConditionOf(when, $"{name}.when")),
        _ => throw new JsonReadException(name, given.Line, "is neither true nor false nor an \"answer\" with a \"when\""),
    };

    /// <summary>The answer to <paramref name="decision"/> as things stand in <paramref name="room"/>.</summary>
    public bool To(Decision decision, Room room)
    {
        ArgumentNullException.ThrowIfNull(decision);
        return To(decision.Name, room);
    }

    /// <summary>The answer to the decision named <paramref name="name"/>, which data names, as things stand in <paramref name="room"/>.</summary>
    internal bool To(string name, Room room) =>
        _answers.TryGetValue(name, out (bool Answer, Condition? When) given) && (given.When is null || given.When.IsTrue(room) ? given.Answer : !given.Answer);
}
