using Rebirth.Json;

namespace Rebirth.Values;

/// <summary>A pose of the cartridge's, as SpriteSomething writes it ("0x01"), and an animation frame of it.</summary>
/// <remarks>It is written as SpriteSomething writes it: a list of the pose and the frame.</remarks>
/// <param name="Pose">The pose, in hexadecimal.</param>
/// <param name="Frame">The animation frame.</param>
[JsonConverter(typeof(PoseFrame))]
public readonly record struct PoseFrame(string Pose, int Frame) : IJsonConverter<PoseFrame>
{
    /// <summary>Writes the pose and the frame as a list of the two.</summary>
    public static void Write(JsonWriter writer, PoseFrame value)
    {
        ArgumentNullException.ThrowIfNull(writer);
        writer.BeginArray();
        writer.String(value.Pose);
        writer.Number(value.Frame);
        writer.EndArray();
    }

    /// <summary>Reads a list of a pose and a frame.</summary>
    public static PoseFrame Read(JsonReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        reader.BeginArray();
        if (!reader.NextItem())
            throw reader.Fail("is a pose and frame with no pose");
        string pose = reader.ReadString();
        if (!reader.NextItem())
            throw reader.Fail("is a pose and frame with no frame");
        int frame = (int)reader.ReadInteger(0, int.MaxValue);
        if (reader.NextItem())
            throw reader.Fail("is a pose and frame with more than the two");
        return new(pose, frame);
    }
}
