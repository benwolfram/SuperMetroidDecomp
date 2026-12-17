using Rebirth.Json;

namespace Engine.Tests.Content;

/// <summary>
/// Checks of the JSON the shared core's generator writes into every [JsonSerializable] class (#4793): what it writes,
/// that it reads back what it wrote, and that a mistake in what it reads is named.
/// </summary>
public sealed class JsonChecks
{
    [Check]
    public void AClassIsWrittenIndentedInSnakeCaseInTheOrderItDeclaresItsProperties()
    {
        Expect.Equal(SampleText.ReplaceLineEndings("\n"), Sample().Serialize());
    }

    [Check]
    public void WhatIsWrittenReadsBackAsTheSame()
    {
        var read = new JsonSample();
        read.Deserialize(SampleText);
        Expect.Equal(SampleText.ReplaceLineEndings("\n"), read.Serialize());
        Expect.Equal(-7, read.Count);
        Expect.Equal(JsonShade.DeepBlue, read.Shade);
        Expect.Equal("b", read.ByShade[JsonShade.LightGreen]);
        Expect.Equal("tab\tand \"quotes\"\n", read.Label);
    }

    [Check]
    public void ANullIsLeftOutOnlyWhereItsTypeIsNullable()
    {
        string written = new JsonPart { Name = "x" }.Serialize();
        Expect.Equal("{\n  \"name\": \"x\"\n}", written);
        Expect.Throws<InvalidOperationException>(() => new JsonPart { Name = null! }.Serialize());
    }

    [Check]
    public void AMissingValueFailsUnlessItsTypeIsNullable()
    {
        var part = new JsonPart();
        part.Deserialize("{ \"name\": \"x\" }");
        Expect.Equal(null, part.Note);
        Expect.Equal("The JSON has no value named \"name\" (line 1).", Failure(() => new JsonPart().Deserialize("{ \"note\": 3 }")));
        Expect.Equal("\"parts[1]\" has no value named \"name\" (line 3).",
            Failure(() => new JsonHolder().Deserialize("{\n  \"parts\": [{ \"name\": \"a\" },\n    { \"note\": 1 }],\n  \"main\": { \"name\": \"m\" }\n}")));
    }

    [Check]
    public void AClassMarkedJsonLineIsWrittenOnOneLineAndReadsBack()
    {
        var line = new JsonLinePart { Name = "a b", Parts = [new JsonPart { Name = "p", Note = 2 }], ByName = new() { ["x"] = 1 } };
        string written = line.Serialize();
        Expect.Equal("{\"name\":\"a b\",\"parts\":[{\"name\":\"p\",\"note\":2}],\"by_name\":{\"x\":1}}", written);
        var read = new JsonLinePart();
        read.Deserialize(written);
        Expect.Equal(written, read.Serialize());
    }

    [Check]
    public void AnUnknownValueFailsUnlessTheClassIsTolerant()
    {
        Expect.Equal("\"colour\" is not a value that belongs here (line 1).",
            Failure(() => new JsonPart().Deserialize("{ \"name\": \"x\", \"colour\": [1, { \"a\": 2 }] }")));
        var tolerant = new JsonTolerantPart();
        tolerant.Deserialize("{ \"extra\": { \"deep\": [1, 2, { \"x\": null }] }, \"name\": \"x\", \"more\": true }");
        Expect.Equal("x", tolerant.Name);
    }

    [Check]
    public void CommentsAndATrailingCommaAreRead()
    {
        var part = new JsonPart();
        part.Deserialize("""
            {
              // A comment, which a person editing the file may leave.
              "name": "x", /* and another */
              "note": 4,
            }
            """);
        Expect.Equal(4, part.Note);
    }

    [Check]
    public void AValueOfTheWrongKindIsNamedWithItsLine()
    {
        Expect.Equal("\"main.note\" is not a number (line 3).",
            Failure(() => new JsonHolder().Deserialize("{\n  \"parts\": [],\n  \"main\": { \"name\": \"m\", \"note\": \"four\" }\n}")));
    }

    [Check]
    public void EachValueHeldWholeSaysTheLineItBeginsOn()
    {
        var held = (JsonObject)JsonValue.Parse("{\n\"a\": 1, \"b\": [\n2,\n\n{ \"c\":\ntrue }],\n// said\n\"d\": \"e\" }");
        var items = (JsonArray)held["b"]!;
        Expect.Equal("1 2 2 3 5 6 8", $"{held.Line} {held["a"]!.Line} {items.Line} {items.Items[0].Line} {items.Items[1].Line} {((JsonObject)items.Items[1])["c"]!.Line} {held["d"]!.Line}");
    }

    [Check]
    public void AnUnknownNameOfAnEnumIsNamedWithTheNamesItMayBe()
    {
        Expect.Equal("\"shade\" is \"red\", which is not one of: deep_blue, light_green (line 1).",
            Failure(() => new JsonShadeOnly().Deserialize("{ \"shade\": \"red\" }")));
    }

    [Check]
    public void AValueGivenTwiceFails()
    {
        Expect.Equal("\"name\" is given twice (line 1).", Failure(() => new JsonPart().Deserialize("{ \"name\": \"x\", \"name\": \"y\" }")));
    }

    [Check]
    public void ADerivedClassWritesAndReadsItsBaseClassesValuesFirst()
    {
        var derived = new JsonDerivedPart { Name = "x", Extra = 2 };
        Expect.Equal("{\n  \"name\": \"x\",\n  \"extra\": 2\n}", derived.Serialize());
        var read = new JsonDerivedPart();
        read.Deserialize("{ \"extra\": 5, \"name\": \"y\" }");
        Expect.Equal("y5", read.Name + read.Extra);
        Expect.Equal("The JSON has no value named \"name\" (line 1).", Failure(() => new JsonDerivedPart().Deserialize("{ \"extra\": 5 }")));
    }

    [Check]
    public void ATypeWithAConverterIsWrittenByIt()
    {
        var held = new JsonConverted { Size = new JsonHalves(3) };
        Expect.Equal("{\n  \"size\": 1.5\n}", held.Serialize());
        var read = new JsonConverted();
        read.Deserialize("{ \"size\": 2.5 }");
        Expect.Equal(5, read.Size.Halves);
    }

    private static string Failure(Action read)
    {
        try
        {
            read();
        }
        catch (JsonReadException exception)
        {
            return exception.Message;
        }

        throw new CheckFailedException("The JSON was read without failing.");
    }

    private static JsonSample Sample() => new()
    {
        Count = -7,
        Big = 5_000_000_000,
        Small = 200,
        On = true,
        Speed = 1.25,
        Exact = 0.1m,
        Label = "tab\tand \"quotes\"\n",
        Shade = JsonShade.DeepBlue,
        Maybe = null,
        MaybeNumber = 3,
        Numbers = [1, 2, 3],
        Words = ["a", "b"],
        Empty = [],
        ByName = new Dictionary<string, int> { ["one"] = 1, ["two"] = 2 },
        ByShade = new Dictionary<JsonShade, string> { [JsonShade.LightGreen] = "b" },
        ByNumber = new Dictionary<int, bool> { [4] = false },
        Main = new JsonPart { Name = "m", Note = 1 },
        Parts = [new JsonPart { Name = "p" }],
        Spaced = "s",
        Ignored = "never written",
    };

    private const string SampleText = """
        {
          "count": -7,
          "big": 5000000000,
          "small": 200,
          "on": true,
          "speed": 1.25,
          "exact": 0.1,
          "label": "tab\tand \"quotes\"\n",
          "shade": "deep_blue",
          "maybe_number": 3,
          "numbers": [
            1,
            2,
            3
          ],
          "words": [
            "a",
            "b"
          ],
          "empty": [],
          "by_name": {
            "one": 1,
            "two": 2
          },
          "by_shade": {
            "light_green": "b"
          },
          "by_number": {
            "4": false
          },
          "main": {
            "name": "m",
            "note": 1
          },
          "parts": [
            {
              "name": "p"
            }
          ],
          "used by": "s"
        }
        """;
}

/// <summary>A class of every kind of value, for <see cref="JsonChecks"/>.</summary>
[JsonSerializable]
public sealed partial class JsonSample
{
    public int Count { get; set; }
    public long Big { get; set; }
    public byte Small { get; set; }
    public bool On { get; set; }
    public double Speed { get; set; }
    public decimal Exact { get; set; }
    public string Label { get; set; } = "";
    public JsonShade Shade { get; set; }
    public string? Maybe { get; set; }
    public int? MaybeNumber { get; set; }
    public List<int> Numbers { get; set; } = [];
    public string[] Words { get; set; } = [];
    public IReadOnlyList<string> Empty { get; set; } = [];
    public Dictionary<string, int> ByName { get; set; } = [];
    public IReadOnlyDictionary<JsonShade, string> ByShade { get; set; } = new Dictionary<JsonShade, string>();
    public Dictionary<int, bool> ByNumber { get; set; } = [];
    public JsonPart Main { get; set; } = new();
    public List<JsonPart> Parts { get; set; } = [];

    [JsonName("used by")]
    public string Spaced { get; set; } = "";

    [JsonIgnore]
    public string Ignored { get; set; } = "";

    /// <summary>Not written: it has no setter.</summary>
    public int Computed => Count * 2;
}

public enum JsonShade { DeepBlue, LightGreen }

[JsonSerializable]
public partial class JsonPart
{
    public string Name { get; set; } = "";
    public int? Note { get; set; }
}

[JsonSerializable]
public sealed partial class JsonDerivedPart : JsonPart
{
    public int Extra { get; set; }
}

[JsonSerializable]
[JsonTolerant]
public sealed partial class JsonTolerantPart
{
    public string Name { get; set; } = "";
}

[JsonSerializable]
[JsonLine]
public sealed partial class JsonLinePart
{
    public string Name { get; set; } = "";
    public List<JsonPart> Parts { get; set; } = [];
    public Dictionary<string, int> ByName { get; set; } = [];
}

[JsonSerializable]
public sealed partial class JsonHolder
{
    public List<JsonPart> Parts { get; set; } = [];
    public JsonPart Main { get; set; } = new();
}

[JsonSerializable]
public sealed partial class JsonShadeOnly
{
    public JsonShade Shade { get; set; }
}

[JsonSerializable]
public sealed partial class JsonConverted
{
    public JsonHalves Size { get; set; }
}

/// <summary>A count of halves, written as a number such as 1.5: a type with a converter of its own.</summary>
[JsonConverter(typeof(JsonHalvesConverter))]
public readonly record struct JsonHalves(int Halves);

public sealed class JsonHalvesConverter : IJsonConverter<JsonHalves>
{
    public static void Write(JsonWriter writer, JsonHalves value) => writer.Number(value.Halves / 2m);

    public static JsonHalves Read(JsonReader reader) => new((int)(reader.ReadDecimal() * 2));
}
