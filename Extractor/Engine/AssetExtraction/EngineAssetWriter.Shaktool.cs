using SuperMetroid.Core;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.Shaktool;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>Shaktool: the digging machine of Maridia.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>
    /// Writes Shaktool: its seven parts with where each starts and how it turns, what each shows and how each nods at a
    /// wall, the reach of a part about the one before it at every angle, and its head pointing each of eight ways.
    /// </summary>
    private void WriteShaktool()
    {
        static string? Cue(ShaktoolCue cue) => cue.Kind switch
        {
            ShaktoolCueKind.Lower => "lower",
            ShaktoolCueKind.Raise => "raise",
            ShaktoolCueKind.ResumeMotion => "resume",
            _ => throw new InvalidDataException($"Shaktool's animation raises {cue.Kind}, which this does not know."),
        };

        // A timeline is named as the old animation it is.
        static string Named(ShaktoolSegment segment) => EngineSheets.FileName(segment.ToString());

        // A count of angle steps that the Godot Shaktool keeps whole.
        static int WholeSteps(RotationAngle angle, string what) => angle.RawValue % RotationAngle.FractionsPerStep == 0
            ? angle.RawValue / RotationAngle.FractionsPerStep
            : throw new InvalidDataException($"Shaktool's {what} is not a whole number of angle steps.");

        var shaktool = Enemy<ShaktoolValues>("enemies/shaktool.json", EnemyDefinitionId.Shaktool);
        if (shaktool.Definition.Radius.X != shaktool.Definition.Radius.Y)
            throw new InvalidDataException("A part of Shaktool is not as wide as it is tall, which the Godot Shaktool's one size cannot say.");
        shaktool
            .With(v => v.PartHalfSize = shaktool.Definition.Radius.X)
            .With(v => v.StraightenAt = WholeSteps(ShaktoolOrbitDefinitions.StraighteningThreshold, "straightening threshold"))
            .With(v => v.StraightenRestart = WholeSteps(ShaktoolOrbitDefinitions.StraighteningStart, "straightening start"))
            .With(v => v.StraighteningTurn = (int)ShaktoolOrbitDefinitions.StraighteningTurn.RawValue)
            .With(v => v.ConvergenceShares = ShaktoolOrbitDefinitions.ConvergenceShares)
            // Each part: its angle and its turn in 256ths of an angle step, what it shows and how it nods.
            .With(v => v.Parts = EngineNames.List(ShaktoolSegmentDefinitions.Segments.Select(part => new ShaktoolPartData
            {
                Angle = (int)part.InitialOrbitAngle.RawValue,
                Turn = (int)part.AngularVelocity.RawValue,
                Look = Named(part.InitialAnimation),
                Bob = Named(part.CollisionAnimation),
            })))
            // How far across a part sits from the one before it, at each angle step.
            .With(v => v.Orbit = EngineNames.List(Enumerable.Range(0, RotationAngle.StepsPerTurn)
                .Select(step => EngineNames.Distance(ShaktoolOrbitDefinitions.OrbitSine.At(TrigonometryAngle.Wrapped(step))))));

        foreach (ShaktoolSegment segment in ShaktoolSegmentDefinitions.Segments.SelectMany(part => new[] { part.InitialAnimation, part.CollisionAnimation }).Distinct())
            shaktool.Timeline(Named(segment), ShaktoolAnimations.Segments, ShaktoolAnimations.StartingWith(segment), Cue);

        // The head as it points each way: one picture that stays.
        foreach (KeyValuePair<CompassDirection, EnemyFrameId> aimed in ShaktoolHeadPictureDefinitions.AimedPictures)
        {
            shaktool.Timeline($"head_{EngineSheets.FileName(aimed.Key.ToString())}", new()
            {
                Steps = [new() { Picture = shaktool.Picture(aimed.Value), Updates = 1 }],
                LoopsTo = 0,
            });
        }

        shaktool.Write();
    }
}
