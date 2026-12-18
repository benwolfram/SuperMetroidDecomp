namespace Game.Filters;

/// <summary>
/// The parts of a GLSL shader as it is read: each part where it was written, and once checked, each expression's
/// type and each name's meaning (<see cref="GlslChecker"/>), from which its Godot shader is written
/// (<see cref="GodotShaderWriter"/>).
/// </summary>
public abstract class GlslNode
{
    /// <summary>The first word of the part, for its errors.</summary>
    public required GlslToken At { get; init; }
}

/// <summary>The words that qualify a declaration, and its layout's settings by name, each with its value if it has one.</summary>
public sealed class GlslQualifiers
{
    /// <summary>The qualifying words: storage, interpolation, precision and the like.</summary>
    public HashSet<string> Words { get; } = [];

    /// <summary>Its layout's settings, such as a location or a binding.</summary>
    public Dictionary<string, string?> Layout { get; } = [];

    /// <summary>Whether it has the word <paramref name="word"/>.</summary>
    public bool Has(string word) => Words.Contains(word);
}

/// <summary>A type as written: its name, a structure declared in place, and the sizes of any arrays it is.</summary>
public sealed class GlslTypeSpec : GlslNode
{
    /// <summary>The type's name: one of GLSL's, or a structure's.</summary>
    public required string Name { get; init; }

    /// <summary>A structure declared where the type is written.</summary>
    public GlslStruct? Struct { get; init; }

    /// <summary>The sizes of the arrays the type is, written with it; null for an array whose size is not written.</summary>
    public List<GlslExpr?> Sizes { get; init; } = [];

    /// <summary>The type it stands for, once checked.</summary>
    public GlslType? Resolved { get; set; }
}

/// <summary>A structure's declaration: its name and its fields.</summary>
public sealed class GlslStruct : GlslNode
{
    public required string Name { get; init; }

    public required List<GlslDeclaration> Fields { get; init; }
}

/// <summary>One name declared: the sizes of the arrays it is, written after it, and what it starts as.</summary>
public sealed class GlslDeclarator : GlslNode
{
    public required string Name { get; init; }

    public List<GlslExpr?> Sizes { get; init; } = [];

    public GlslExpr? Initial { get; set; }

    /// <summary>The variable it declares, once checked.</summary>
    public GlslVariable? Variable { get; set; }
}

/// <summary>A part of a shader at its top level.</summary>
public abstract class GlslTopLevel : GlslNode
{
}

/// <summary>Variables declared together: their qualifiers, their type and each name.</summary>
public sealed class GlslDeclaration : GlslTopLevel
{
    public required GlslQualifiers Qualifiers { get; init; }

    public required GlslTypeSpec Type { get; init; }

    public required List<GlslDeclarator> Names { get; init; }
}

/// <summary>A structure declared at the top level with no variable of it.</summary>
public sealed class GlslStructDeclaration : GlslTopLevel
{
    public required GlslStruct Struct { get; init; }
}

/// <summary>A block of uniforms: its qualifiers and layout, its name, its members, and the name it is used by if it has one.</summary>
public sealed class GlslBlock : GlslTopLevel
{
    public required GlslQualifiers Qualifiers { get; init; }

    public required string Name { get; init; }

    public required List<GlslDeclaration> Members { get; init; }

    public string? Instance { get; init; }
}

/// <summary>A function's parameter: its qualifiers, type and name.</summary>
public sealed class GlslParameter : GlslNode
{
    public required GlslQualifiers Qualifiers { get; init; }

    public required GlslTypeSpec Type { get; init; }

    public string? Name { get; init; }

    public List<GlslExpr?> Sizes { get; init; } = [];

    /// <summary>The variable it declares, once checked.</summary>
    public GlslVariable? Variable { get; set; }
}

/// <summary>A function: declared only, or defined with its body.</summary>
public sealed class GlslFunction : GlslTopLevel
{
    public required GlslTypeSpec Returns { get; init; }

    public required string Name { get; init; }

    public required List<GlslParameter> Parameters { get; init; }

    public GlslBlockStatement? Body { get; init; }

    /// <summary>What it is, once checked: the one function every declaration of the same signature stands for.</summary>
    public GlslFunctionSymbol? Symbol { get; set; }
}

/// <summary>A statement.</summary>
public abstract class GlslStatement : GlslNode
{
}

public sealed class GlslBlockStatement : GlslStatement
{
    public required List<GlslStatement> Statements { get; init; }
}

public sealed class GlslDeclarationStatement : GlslStatement
{
    public required GlslDeclaration Declaration { get; init; }
}

/// <summary>A structure declared inside a function.</summary>
public sealed class GlslStructStatement : GlslStatement
{
    public required GlslStruct Struct { get; init; }
}

public sealed class GlslExpressionStatement : GlslStatement
{
    public GlslExpr? Expression { get; set; }
}

public sealed class GlslIf : GlslStatement
{
    public required GlslExpr Condition { get; set; }

    public required GlslStatement Then { get; init; }

    public GlslStatement? Else { get; init; }
}

public sealed class GlslFor : GlslStatement
{
    public GlslStatement? Initial { get; init; }

    public GlslExpr? Condition { get; set; }

    public GlslExpr? Step { get; set; }

    public required GlslStatement Body { get; init; }
}

public sealed class GlslWhile : GlslStatement
{
    public required GlslExpr Condition { get; set; }

    public required GlslStatement Body { get; init; }
}

public sealed class GlslDoWhile : GlslStatement
{
    public required GlslStatement Body { get; init; }

    public required GlslExpr Condition { get; set; }
}

public sealed class GlslSwitch : GlslStatement
{
    public required GlslExpr Value { get; set; }

    public required List<GlslStatement> Body { get; init; }
}

/// <summary>A case of a switch; with no value, its default.</summary>
public sealed class GlslCase : GlslStatement
{
    public GlslExpr? Value { get; set; }
}

public sealed class GlslReturn : GlslStatement
{
    public GlslExpr? Value { get; set; }
}

/// <summary>A break, continue or discard.</summary>
public sealed class GlslJump : GlslStatement
{
    public required string Word { get; init; }
}

/// <summary>An expression: once checked, its type.</summary>
public abstract class GlslExpr : GlslNode
{
    public GlslType? Type { get; set; }
}

public enum GlslLiteralKind
{
    Int,
    Uint,
    Float,
    Bool,
}

public sealed class GlslLiteral : GlslExpr
{
    public required GlslLiteralKind Kind { get; init; }

    /// <summary>Its value as written, with no suffix: a whole number in decimal, or a fraction.</summary>
    public required string Value { get; init; }
}

public sealed class GlslName : GlslExpr
{
    public required string Name { get; init; }

    /// <summary>The variable it names, once checked.</summary>
    public GlslVariable? Variable { get; set; }
}

public sealed class GlslUnary : GlslExpr
{
    public required string Operator { get; init; }

    public required GlslExpr Operand { get; set; }

    /// <summary>Whether it is written after its operand: x++ or x--.</summary>
    public bool After { get; init; }
}

public sealed class GlslBinary : GlslExpr
{
    public required string Operator { get; init; }

    public required GlslExpr Left { get; set; }

    public required GlslExpr Right { get; set; }
}

public sealed class GlslAssign : GlslExpr
{
    /// <summary>"=" or a compound assignment such as "+=".</summary>
    public required string Operator { get; init; }

    public required GlslExpr Target { get; set; }

    public required GlslExpr Value { get; set; }
}

public sealed class GlslConditional : GlslExpr
{
    public required GlslExpr Condition { get; set; }

    public required GlslExpr Then { get; set; }

    public required GlslExpr Else { get; set; }
}

/// <summary>What a call turned out to call, once checked.</summary>
public enum GlslCallKind
{
    Unresolved,
    Function,
    Builtin,
    Constructor,
}

/// <summary>A call: of a function by name, or of a type, to construct it.</summary>
public sealed class GlslCall : GlslExpr
{
    /// <summary>The function's name, or the type's.</summary>
    public required string Callee { get; init; }

    /// <summary>The type constructed, when the callee is a type: with array sizes, for an array's constructor.</summary>
    public GlslTypeSpec? Constructs { get; init; }

    public required List<GlslExpr> Arguments { get; init; }

    public GlslCallKind Kind { get; set; }

    /// <summary>The function called, for a call of one of the shader's own.</summary>
    public GlslFunctionSymbol? Function { get; set; }

    /// <summary>The built-in signature called, for a call of a built-in.</summary>
    public GlslBuiltin? Builtin { get; set; }
}

public sealed class GlslIndex : GlslExpr
{
    public required GlslExpr Base { get; set; }

    public required GlslExpr Index { get; set; }
}

/// <summary>A field of a structure, or a swizzle of a vector or a scalar.</summary>
public sealed class GlslMember : GlslExpr
{
    public required GlslExpr Base { get; set; }

    public required string Name { get; init; }
}

/// <summary>An array's length: a.length().</summary>
public sealed class GlslLength : GlslExpr
{
    public required GlslExpr Base { get; set; }
}

/// <summary>Expressions with commas between them: each evaluated in turn, the last its value.</summary>
public sealed class GlslSequence : GlslExpr
{
    public required List<GlslExpr> Items { get; init; }
}

/// <summary>Values in braces, starting a variable.</summary>
public sealed class GlslInitializerList : GlslExpr
{
    public required List<GlslExpr> Items { get; init; }
}

/// <summary>A value converted to another type, put in where GLSL converts on its own and Godot does not.</summary>
public sealed class GlslConvert : GlslExpr
{
    public required GlslExpr Value { get; init; }
}
