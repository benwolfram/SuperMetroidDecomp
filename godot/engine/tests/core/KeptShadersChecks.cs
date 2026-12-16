using Engine.Core;
using Engine.Shared;
using Engine.Ui;
using Godot;

namespace Engine.Tests.Core;

/// <summary>Checks that a shader is made once for all that draw with it, so a graphics card compiles it once (#4898).</summary>
public sealed class KeptShadersChecks
{
    /// <summary>One text is one shader, however often it is asked for, and another text is another.</summary>
    [Check]
    public void ATextIsOneShader()
    {
        const string One = "shader_type canvas_item;\nvoid fragment() { COLOR.r = 0.5; }\n";
        Shader first = KeptShaders.Of(One);
        Expect.Equal(One, first.Code);
        Expect.True(ReferenceEquals(first, KeptShaders.Of(new string(One))), "the same text gives the same shader");
        Expect.False(ReferenceEquals(first, KeptShaders.Of(One + "\n")));
    }

    /// <summary>Two things whose colours are changed draw with one shader, where each had one of its own, compiled for each.</summary>
    [Check]
    public void TwoThingsRecolouredDrawWithOneShader()
    {
        using var one = new Sprite2D();
        using var other = new Sprite2D();
        foreach (Sprite2D thing in new[] { one, other })
            new Recolouring(thing).Recolour("the check", [new ColourSwap(Colors.Red, Colors.Blue)]);
        Expect.True(ReferenceEquals(((ShaderMaterial)one.Material).Shader, ((ShaderMaterial)other.Material).Shader), "both draw with the one shader");
        Expect.False(ReferenceEquals(one.Material, other.Material));
    }
}
