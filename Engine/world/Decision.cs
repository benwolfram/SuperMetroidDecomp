namespace Engine.World;

/// <summary>
/// A question of play the game asks by name, answered no unless a mod answers it (#4978): whether a landing holds the
/// player still, whether a shinespark costs energy. What asks it knows both answers; which is played is data's to say
/// (<see cref="DecisionAnswers"/>), so that a mod changes a rule and nothing is written for it in what the rule is of.
/// </summary>
/// <param name="Name">What data calls it, in lower-case words joined by underscores.</param>
public sealed record Decision(string Name);
