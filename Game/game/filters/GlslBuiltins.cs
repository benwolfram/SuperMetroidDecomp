namespace Game.Filters;

/// <summary>One signature of one of GLSL's built-in functions: what it returns, takes, and which of its parameters it writes.</summary>
public sealed record GlslBuiltin(string Name, GlslType Returns, IReadOnlyList<GlslType> Parameters, IReadOnlyList<string> Directions);

/// <summary>
/// GLSL's built-in functions, as many as the shaders drawn by the filters call, each by every signature it has: from
/// which a call's types are known, and the conversions GLSL makes on its own put in for Godot, which makes none.
/// </summary>
public static class GlslBuiltins
{
    /// <summary>
    /// The signatures, written with type names and these stand-ins, each of which is any of its sizes but the same size
    /// all through one signature: F a float or float vector, I an int or int vector, U a uint or uint vector, B a bool
    /// or bool vector, the same in two letters (FV, IV, UV, BV) a vector only, and M a square matrix. An out parameter
    /// is written "out T".
    /// </summary>
    private static readonly string[] Signatures =
    [
        "F radians(F)", "F degrees(F)", "F sin(F)", "F cos(F)", "F tan(F)", "F asin(F)", "F acos(F)", "F atan(F,F)", "F atan(F)",
        "F sinh(F)", "F cosh(F)", "F tanh(F)", "F asinh(F)", "F acosh(F)", "F atanh(F)",
        "F pow(F,F)", "F exp(F)", "F log(F)", "F exp2(F)", "F log2(F)", "F sqrt(F)", "F inversesqrt(F)",
        "F abs(F)", "I abs(I)", "F sign(F)", "I sign(I)", "F floor(F)", "F trunc(F)", "F round(F)", "F roundEven(F)", "F ceil(F)",
        "F fract(F)", "F mod(F,F)", "F mod(F,float)", "F modf(F,out F)",
        "F min(F,F)", "F min(F,float)", "I min(I,I)", "I min(I,int)", "U min(U,U)", "U min(U,uint)",
        "F max(F,F)", "F max(F,float)", "I max(I,I)", "I max(I,int)", "U max(U,U)", "U max(U,uint)",
        "F clamp(F,F,F)", "F clamp(F,float,float)", "I clamp(I,I,I)", "I clamp(I,int,int)", "U clamp(U,U,U)", "U clamp(U,uint,uint)",
        "F mix(F,F,F)", "F mix(F,F,float)", "F mix(F,F,B)",
        "F step(F,F)", "F step(float,F)", "F smoothstep(F,F,F)", "F smoothstep(float,float,F)",
        "B isnan(F)", "B isinf(F)", "F fma(F,F,F)", "F ldexp(F,I)", "F frexp(F,out I)",
        "I floatBitsToInt(F)", "U floatBitsToUint(F)", "F intBitsToFloat(I)", "F uintBitsToFloat(U)",
        "I bitfieldExtract(I,int,int)", "U bitfieldExtract(U,int,int)",
        "I bitfieldInsert(I,I,int,int)", "U bitfieldInsert(U,U,int,int)", "I bitfieldReverse(I)", "U bitfieldReverse(U)",
        "I bitCount(I)", "I bitCount(U)", "I findLSB(I)", "I findLSB(U)", "I findMSB(I)", "I findMSB(U)",
        "uint packHalf2x16(vec2)", "vec2 unpackHalf2x16(uint)", "uint packUnorm2x16(vec2)", "vec2 unpackUnorm2x16(uint)",
        "uint packSnorm2x16(vec2)", "vec2 unpackSnorm2x16(uint)", "uint packUnorm4x8(vec4)", "vec4 unpackUnorm4x8(uint)",
        "uint packSnorm4x8(vec4)", "vec4 unpackSnorm4x8(uint)",
        "float length(F)", "float distance(F,F)", "float dot(F,F)", "vec3 cross(vec3,vec3)", "F normalize(F)",
        "F faceforward(F,F,F)", "F reflect(F,F)", "F refract(F,F,float)",
        "M matrixCompMult(M,M)", "M transpose(M)", "float determinant(M)", "M inverse(M)",
        "mat2 outerProduct(vec2,vec2)", "mat3 outerProduct(vec3,vec3)", "mat4 outerProduct(vec4,vec4)",
        "BV lessThan(FV,FV)", "BV lessThan(IV,IV)", "BV lessThan(UV,UV)",
        "BV lessThanEqual(FV,FV)", "BV lessThanEqual(IV,IV)", "BV lessThanEqual(UV,UV)",
        "BV greaterThan(FV,FV)", "BV greaterThan(IV,IV)", "BV greaterThan(UV,UV)",
        "BV greaterThanEqual(FV,FV)", "BV greaterThanEqual(IV,IV)", "BV greaterThanEqual(UV,UV)",
        "BV equal(FV,FV)", "BV equal(IV,IV)", "BV equal(UV,UV)", "BV equal(BV,BV)",
        "BV notEqual(FV,FV)", "BV notEqual(IV,IV)", "BV notEqual(UV,UV)", "BV notEqual(BV,BV)",
        "bool any(BV)", "bool all(BV)", "BV not(BV)",
        "F dFdx(F)", "F dFdy(F)", "F fwidth(F)", "F dFdxFine(F)", "F dFdyFine(F)", "F fwidthFine(F)",
        "F dFdxCoarse(F)", "F dFdyCoarse(F)", "F fwidthCoarse(F)",
        "vec4 texture(sampler2D,vec2)", "vec4 texture(sampler2D,vec2,float)", "vec4 textureLod(sampler2D,vec2,float)",
        "vec4 textureGrad(sampler2D,vec2,vec2,vec2)", "vec4 textureProj(sampler2D,vec3)", "vec4 textureProj(sampler2D,vec4)",
        "vec4 textureProj(sampler2D,vec3,float)", "vec4 textureProj(sampler2D,vec4,float)",
        "vec4 textureProjLod(sampler2D,vec3,float)", "vec4 textureProjLod(sampler2D,vec4,float)",
        "ivec2 textureSize(sampler2D,int)", "vec4 texelFetch(sampler2D,ivec2,int)",
        "ivec2 textureSize(usampler2D,int)", "uvec4 texelFetch(usampler2D,ivec2,int)",
        "vec4 textureGather(sampler2D,vec2)", "vec4 textureGather(sampler2D,vec2,int)",
        "vec4 textureOffset(sampler2D,vec2,ivec2)", "vec4 textureOffset(sampler2D,vec2,ivec2,float)",
        "vec4 textureLodOffset(sampler2D,vec2,float,ivec2)", "vec4 textureGradOffset(sampler2D,vec2,vec2,vec2,ivec2)",
        "vec4 texelFetchOffset(sampler2D,ivec2,int,ivec2)",
        "vec4 texture2D(sampler2D,vec2)", "vec4 texture2D(sampler2D,vec2,float)", "vec4 texture2DLod(sampler2D,vec2,float)",
        "vec4 texture2DLodEXT(sampler2D,vec2,float)", "vec4 texture2DProj(sampler2D,vec3)", "vec4 texture2DProj(sampler2D,vec4)",
        "vec4 texture2DProjLod(sampler2D,vec3,float)", "vec4 texture2DProjLod(sampler2D,vec4,float)",
        "vec4 texture2DGradEXT(sampler2D,vec2,vec2,vec2)",
        .. NonSquare(),
    ];

    /// <summary>The signatures of the built-ins that take a matrix of fewer columns than rows, or more.</summary>
    private static IEnumerable<string> NonSquare()
    {
        for (int columns = 2; columns <= 4; columns++)
        {
            for (int rows = 2; rows <= 4; rows++)
            {
                if (columns == rows)
                    continue;
                string matrix = $"mat{columns}x{rows}";
                yield return $"mat{rows}x{columns} transpose({matrix})";
                yield return $"{matrix} matrixCompMult({matrix},{matrix})";
                yield return $"{matrix} outerProduct(vec{rows},vec{columns})";
            }
        }
    }

    /// <summary>The names GLSL's older built-ins are written by in Godot's shader.</summary>
    public static readonly IReadOnlyDictionary<string, string> GodotNames = new Dictionary<string, string>
    {
        ["texture2D"] = "texture",
        ["texture2DLod"] = "textureLod",
        ["texture2DLodEXT"] = "textureLod",
        ["texture2DProj"] = "textureProj",
        ["texture2DProjLod"] = "textureProjLod",
        ["texture2DGradEXT"] = "textureGrad",

        // Godot's compatibility renderer, which the game draws with, has only the plain derivatives.
        ["dFdxFine"] = "dFdx",
        ["dFdxCoarse"] = "dFdx",
        ["dFdyFine"] = "dFdy",
        ["dFdyCoarse"] = "dFdy",
        ["fwidthFine"] = "fwidth",
        ["fwidthCoarse"] = "fwidth",
    };

    private static readonly Dictionary<string, List<GlslBuiltin>> ByName = Expand();

    /// <summary>Every signature of the built-in named <paramref name="name"/>; none if there is no such built-in.</summary>
    public static IReadOnlyList<GlslBuiltin> Named(string name) => ByName.TryGetValue(name, out List<GlslBuiltin>? found) ? found : [];

    private static Dictionary<string, List<GlslBuiltin>> Expand()
    {
        var byName = new Dictionary<string, List<GlslBuiltin>>();
        foreach (string signature in Signatures)
        {
            int open = signature.IndexOf('(', StringComparison.Ordinal);
            string[] head = signature[..open].Split(' ');
            string name = head[1];
            string[] parameters = signature[(open + 1)..^1].Split(',', StringSplitOptions.RemoveEmptyEntries);
            string[] all = [head[0], .. parameters.Select(each => each.Replace("out ", "", StringComparison.Ordinal))];
            bool vectorsOnly = all.Any(each => each is "FV" or "IV" or "UV" or "BV");
            bool matrices = all.Contains("M");
            bool generic = matrices || all.Any(each => each is "F" or "I" or "U" or "B" or "FV" or "IV" or "UV" or "BV");
            int from = matrices || vectorsOnly ? 2 : 1;
            int to = generic ? 4 : 1;
            for (int size = from; size <= to; size++)
            {
                var builtin = new GlslBuiltin(
                    name,
                    TypeFor(all[0], size),
                    [.. all.Skip(1).Select(each => TypeFor(each, size))],
                    [.. parameters.Select(each => each.StartsWith("out ", StringComparison.Ordinal) ? "out" : "in")]);
                if (!byName.TryGetValue(name, out List<GlslBuiltin>? list))
                    byName[name] = list = [];
                list.Add(builtin);
            }
        }

        return byName;
    }

    private static GlslType TypeFor(string written, int size) => written switch
    {
        "F" or "FV" => GlslType.Of(GlslScalar.Float, size),
        "I" or "IV" => GlslType.Of(GlslScalar.Int, size),
        "U" or "UV" => GlslType.Of(GlslScalar.Uint, size),
        "B" or "BV" => GlslType.Of(GlslScalar.Bool, size),
        "M" => GlslType.Matrix(size),
        _ => GlslType.Named(written) ?? throw new InvalidOperationException($"The built-in table names a type \"{written}\" GLSL has not."),
    };
}
