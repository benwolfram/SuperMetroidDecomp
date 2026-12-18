using System.Globalization;

namespace Game.Filters;

/// <summary>One stage of a shader, checked: its parts, its variables of the top level, its structures and its functions.</summary>
public sealed class GlslProgram
{
    /// <summary>Whether it is the vertex stage; otherwise it is the fragment stage.</summary>
    public required bool Vertex { get; init; }

    /// <summary>Its variables of the top level, in the order they were declared or first used.</summary>
    public List<GlslVariable> Globals { get; } = [];

    /// <summary>Its structures, in the order they were declared.</summary>
    public List<GlslStructType> Structs { get; } = [];

    /// <summary>Its functions with bodies, in the order they were defined.</summary>
    public List<GlslFunctionSymbol> Functions { get; } = [];

    /// <summary>Its main function, which the stage runs.</summary>
    public GlslFunctionSymbol? Main { get; set; }

    /// <summary>The functions called outside its functions, in the values its variables of the top level start as.</summary>
    public HashSet<GlslFunctionSymbol> CalledOutside { get; } = [];

    /// <summary>The uniforms it reads outside its functions, in the values its variables of the top level start as.</summary>
    public HashSet<GlslVariable> UniformsRead { get; } = [];

    /// <summary>Its main function and every function it calls, and they call: those its stage runs.</summary>
    public IEnumerable<GlslFunctionSymbol> Reachable()
    {
        var reached = new HashSet<GlslFunctionSymbol>();
        var waiting = new Stack<GlslFunctionSymbol>();
        waiting.Push(Main ?? throw new GlslException($"The {(Vertex ? "vertex" : "fragment")} stage has no main function."));
        foreach (GlslFunctionSymbol called in CalledOutside)
            waiting.Push(called);
        while (waiting.TryPop(out GlslFunctionSymbol? function))
        {
            if (!reached.Add(function))
                continue;
            foreach (GlslFunctionSymbol callee in function.Calls)
                waiting.Push(callee);
        }

        return reached;
    }

    /// <summary>
    /// The uniforms its stage reads: in its variables' starting values, and in the functions it runs. Those it declares
    /// and never reads there are no part of what it is given, as in RetroArch, whose compiler drops what is never run.
    /// </summary>
    public HashSet<GlslVariable> UniformsUsed() => [.. UniformsRead.Concat(Reachable().SelectMany(function => function.UniformsRead))];
}

/// <summary>
/// Checks one stage of a GLSL shader as GLSL would: gives each name its meaning and each expression its type, and puts in
/// the conversions GLSL makes on its own (whole numbers to fractions, and the like), which Godot's shaders do not make.
/// </summary>
public sealed class GlslChecker
{
    private readonly GlslProgram _program;
    private readonly Dictionary<string, GlslStructType> _structs = [];
    private readonly List<Dictionary<string, GlslVariable>> _scopes = [[]];
    private readonly Dictionary<string, List<GlslFunctionSymbol>> _functions = [];
    private readonly Dictionary<string, Dictionary<string, GlslVariable>> _blocks = [];
    private GlslFunctionSymbol? _current;

    private GlslChecker(bool vertex) => _program = new GlslProgram { Vertex = vertex };

    /// <summary>The stage made of <paramref name="parts"/>, checked: the vertex stage or the fragment stage.</summary>
    /// <exception cref="GlslException">The stage is not valid GLSL, or uses what cannot be drawn.</exception>
    public static GlslProgram Check(IReadOnlyList<GlslTopLevel> parts, bool vertex)
    {
        ArgumentNullException.ThrowIfNull(parts);
        var checker = new GlslChecker(vertex);
        foreach (GlslTopLevel part in parts)
            checker.TopLevel(part);
        GlslProgram program = checker._program;
        program.Main = program.Functions.FirstOrDefault(function => function.Name == "main" && function.Parameters.Count == 0)
            ?? throw new GlslException($"The {(vertex ? "vertex" : "fragment")} stage has no main function.");
        return program;
    }

    private Dictionary<string, GlslVariable> Globals => _scopes[0];

    private void TopLevel(GlslTopLevel part)
    {
        switch (part)
        {
            case GlslStructDeclaration declared:
                DeclareStruct(declared.Struct);
                break;
            case GlslDeclaration declaration:
                GlobalDeclaration(declaration);
                break;
            case GlslBlock block:
                Block(block);
                break;
            case GlslFunction function:
                Function(function);
                break;
            default:
                throw GlslException.At(part.At, "this cannot stand at the top level");
        }
    }

    private GlslStructType DeclareStruct(GlslStruct declared)
    {
        var fields = new List<(string, GlslType)>();
        foreach (GlslDeclaration field in declared.Fields)
        {
            GlslType type = Resolve(field.Type);
            foreach (GlslDeclarator name in field.Names)
                fields.Add((name.Name, WithSizes(type, name.Sizes, null, name)));
        }

        var structure = new GlslStructType(declared.Name, fields);
        if (_structs.ContainsKey(declared.Name))
            throw GlslException.At(declared.At, $"the structure \"{declared.Name}\" is declared twice");
        _structs[declared.Name] = structure;
        _program.Structs.Add(structure);
        return structure;
    }

    /// <summary>The type <paramref name="spec"/> names, a structure declared in it declared too.</summary>
    private GlslType Resolve(GlslTypeSpec spec)
    {
        if (spec.Resolved is { } resolved)
            return resolved;
        GlslType type;
        if (spec.Struct is { } declared)
            type = new GlslType(GlslShape.Struct, GlslScalar.Float, 0, DeclareStruct(declared));
        else if (GlslType.Named(spec.Name) is { } named)
            type = named;
        else if (_structs.TryGetValue(spec.Name, out GlslStructType? structure))
            type = new GlslType(GlslShape.Struct, GlslScalar.Float, 0, structure);
        else if (GlslType.IsUnsupportedName(spec.Name))
            throw GlslException.At(spec.At, $"the type {spec.Name} cannot be drawn: Godot's shaders have no such type");
        else
            throw GlslException.At(spec.At, $"there is no type \"{spec.Name}\"");
        type = WithSizes(type, spec.Sizes, null, spec);
        spec.Resolved = type;
        return type;
    }

    /// <summary><paramref name="type"/> made an array by <paramref name="sizes"/>, an unwritten size taken from what starts it.</summary>
    private GlslType WithSizes(GlslType type, IReadOnlyList<GlslExpr?> sizes, GlslExpr? initial, GlslNode at)
    {
        if (sizes.Count == 0)
            return type;
        // An array of arrays is written with its sizes after its name, outermost first, then any after its type. Only the
        // outermost may be left unwritten, to be counted from what it starts as.
        var lengths = new List<int>();
        for (int index = 0; index < sizes.Count; index++)
        {
            if (sizes[index] is { } size)
            {
                lengths.Add(ConstantInt(Expression(size)));
                continue;
            }

            int? counted = index == 0
                ? initial switch
                {
                    GlslInitializerList list => list.Items.Count,
                    GlslCall { Constructs: not null } call => call.Arguments.Count,
                    _ => null,
                }
                : null;
            lengths.Add(counted ?? throw GlslException.At(at.At, "an array's size is not written and cannot be known"));
        }

        lengths.AddRange(type.Lengths);
        return type.ArrayOf(lengths);
    }

    /// <summary>
    /// A declaration's type, and the sizes written after it that each name is made an array by: kept back when one of
    /// them is unwritten, to be counted for each name from what it starts as (#4733, vhs_font's
    /// <c>int[] font = int[](...)</c>), as a size unwritten after the name is.
    /// </summary>
    private (GlslType Type, IReadOnlyList<GlslExpr?> Sizes) Declared(GlslTypeSpec spec) =>
        spec.Sizes.Contains(null)
            ? (Resolve(new GlslTypeSpec { At = spec.At, Name = spec.Name, Struct = spec.Struct }), spec.Sizes)
            : (Resolve(spec), []);

    private void GlobalDeclaration(GlslDeclaration declaration)
    {
        GlslQualifiers qualifiers = declaration.Qualifiers;
        (GlslType baseType, IReadOnlyList<GlslExpr?> typeSizes) = Declared(declaration.Type);
        bool vertex = _program.Vertex;
        GlslStorage storage = qualifiers switch
        {
            _ when qualifiers.Has("uniform") => GlslStorage.Uniform,
            _ when qualifiers.Has("const") => GlslStorage.GlobalConstant,
            _ when qualifiers.Has("attribute") || (vertex && qualifiers.Has("in")) => GlslStorage.Attribute,
            _ when qualifiers.Has("varying") || (vertex && qualifiers.Has("out")) || (!vertex && qualifiers.Has("in")) => GlslStorage.Varying,
            _ when !vertex && qualifiers.Has("out") => GlslStorage.Output,
            _ when qualifiers.Has("buffer") || qualifiers.Has("shared") => throw GlslException.At(declaration.At, "buffers cannot be drawn"),
            _ => GlslStorage.Global,
        };
        int? location = qualifiers.Layout.TryGetValue("location", out string? written) && written is not null
            ? int.Parse(written, CultureInfo.InvariantCulture)
            : null;
        foreach (GlslDeclarator name in declaration.Names)
        {
            GlslType type = WithSizes(baseType, [.. name.Sizes, .. typeSizes], name.Initial, name);
            var variable = new GlslVariable(name.Name, type, storage) { Location = location, Flat = qualifiers.Has("flat") };
            if (name.Initial is { } initial)
            {
                if (storage is GlslStorage.Attribute or GlslStorage.Varying or GlslStorage.Output)
                    throw GlslException.At(name.At, "a stage's inputs and outputs cannot start as a value");
                name.Initial = Coerce(Initializer(initial, type), type);
                variable.Initial = name.Initial;
            }
            else if (storage == GlslStorage.GlobalConstant)
            {
                throw GlslException.At(name.At, "a constant has no value");
            }

            if (storage == GlslStorage.Uniform && type.Shape == GlslShape.Struct)
                throw GlslException.At(name.At, "a uniform structure cannot be drawn: Godot's shaders have none");
            name.Variable = Declare(variable, name);
        }
    }

    /// <summary>Declares <paramref name="variable"/> in the innermost scope; a uniform declared again as it was is the same uniform.</summary>
    private GlslVariable Declare(GlslVariable variable, GlslNode at)
    {
        Dictionary<string, GlslVariable> scope = _scopes[^1];
        if (scope.TryGetValue(variable.Name, out GlslVariable? existing))
        {
            if (existing.Storage == GlslStorage.Uniform && variable.Storage == GlslStorage.Uniform && existing.Type == variable.Type)
                return existing;
            throw GlslException.At(at.At, $"\"{variable.Name}\" is declared twice");
        }

        scope[variable.Name] = variable;
        if (_scopes.Count == 1)
            _program.Globals.Add(variable);
        return variable;
    }

    private void Block(GlslBlock block)
    {
        if (!block.Qualifiers.Has("uniform"))
            throw GlslException.At(block.At, "only blocks of uniforms can be drawn");
        Dictionary<string, GlslVariable>? members = block.Instance is null ? null : [];
        foreach (GlslDeclaration member in block.Members)
        {
            GlslType baseType = Resolve(member.Type);
            foreach (GlslDeclarator name in member.Names)
            {
                GlslType type = WithSizes(baseType, name.Sizes, null, name);
                var variable = new GlslVariable(name.Name, type, GlslStorage.Uniform);

                // Every member of every block is one uniform by its name: a name in two blocks is the same value.
                if (Globals.TryGetValue(name.Name, out GlslVariable? existing) && existing.Storage == GlslStorage.Uniform && existing.Type == type)
                    variable = existing;
                else if (members is null)
                    variable = Declare(variable, name);
                else
                    _program.Globals.Add(variable);
                name.Variable = variable;
                if (members is not null)
                    members[name.Name] = variable;
            }
        }

        if (block.Instance is { } instance && members is not null)
            _blocks[instance] = members;
    }

    private void Function(GlslFunction function)
    {
        GlslType returns = Resolve(function.Returns);
        var types = new List<GlslType>();
        var directions = new List<string>();
        foreach (GlslParameter parameter in function.Parameters)
        {
            types.Add(WithSizes(Resolve(parameter.Type), parameter.Sizes, null, parameter));
            directions.Add(parameter.Qualifiers.Has("inout") ? "inout" : parameter.Qualifiers.Has("out") ? "out" : "in");
        }

        if (!_functions.TryGetValue(function.Name, out List<GlslFunctionSymbol>? overloads))
            _functions[function.Name] = overloads = [];
        GlslFunctionSymbol? symbol = overloads.FirstOrDefault(each => each.Parameters.SequenceEqual(types));
        if (symbol is null)
        {
            symbol = new GlslFunctionSymbol(function.Name, returns, types, directions);
            overloads.Add(symbol);
        }
        else if (symbol.Returns != returns)
        {
            throw GlslException.At(function.At, $"the function \"{function.Name}\" is declared returning two types");
        }

        function.Symbol = symbol;
        if (function.Body is null)
            return;
        if (symbol.Definition is not null)
            throw GlslException.At(function.At, $"the function \"{function.Name}\" is defined twice");
        symbol.Definition = function;
        _current = symbol;
        _scopes.Add([]);
        for (int index = 0; index < function.Parameters.Count; index++)
        {
            GlslParameter parameter = function.Parameters[index];
            if (parameter.Name is { } name)
                parameter.Variable = Declare(new GlslVariable(name, types[index], GlslStorage.Local), parameter);
        }

        foreach (GlslStatement statement in function.Body.Statements)
            Statement(statement);
        _scopes.RemoveAt(_scopes.Count - 1);
        _current = null;
        _program.Functions.Add(symbol);
    }

    private void Statement(GlslStatement statement)
    {
        switch (statement)
        {
            case GlslBlockStatement block:
                _scopes.Add([]);
                foreach (GlslStatement inner in block.Statements)
                    Statement(inner);
                _scopes.RemoveAt(_scopes.Count - 1);
                break;
            case GlslDeclarationStatement declared:
                LocalDeclaration(declared.Declaration);
                break;
            case GlslStructStatement declared:
                DeclareStruct(declared.Struct);
                break;
            case GlslExpressionStatement expression:
                if (expression.Expression is { } value)
                    expression.Expression = Expression(value);
                break;
            case GlslIf branch:
                branch.Condition = Condition(branch.Condition);
                Scoped(branch.Then);
                if (branch.Else is { } otherwise)
                    Scoped(otherwise);
                break;
            case GlslFor loop:
                _scopes.Add([]);
                if (loop.Initial is { } initial)
                    Statement(initial);
                if (loop.Condition is { } condition)
                    loop.Condition = Condition(condition);
                if (loop.Step is { } step)
                    loop.Step = Expression(step);
                Scoped(loop.Body);
                _scopes.RemoveAt(_scopes.Count - 1);
                break;
            case GlslWhile loop:
                loop.Condition = Condition(loop.Condition);
                Scoped(loop.Body);
                break;
            case GlslDoWhile loop:
                Scoped(loop.Body);
                loop.Condition = Condition(loop.Condition);
                break;
            case GlslSwitch choice:
                choice.Value = Expression(choice.Value);
                if (choice.Value.Type is not { IsInteger: true, Shape: GlslShape.Scalar })
                    throw GlslException.At(choice.At, "a switch chooses by a whole number");
                _scopes.Add([]);
                foreach (GlslStatement inner in choice.Body)
                    Statement(inner);
                _scopes.RemoveAt(_scopes.Count - 1);
                break;
            case GlslCase label:
                if (label.Value is { } labelled)
                    label.Value = Expression(labelled);
                break;
            case GlslReturn back:
            {
                GlslType returns = (_current ?? throw GlslException.At(back.At, "a return outside a function")).Returns;
                if (back.Value is { } given)
                    back.Value = Coerce(Expression(given), returns);
                else if (returns != GlslType.Void)
                    throw GlslException.At(back.At, "the function returns no value");
                break;
            }

            case GlslJump:
                break;
            default:
                throw GlslException.At(statement.At, "this statement cannot be drawn");
        }
    }

    /// <summary>A statement in a scope of its own, as the body of a branch or loop is.</summary>
    private void Scoped(GlslStatement statement)
    {
        _scopes.Add([]);
        Statement(statement);
        _scopes.RemoveAt(_scopes.Count - 1);
    }

    private GlslExpr Condition(GlslExpr condition)
    {
        GlslExpr checkedCondition = Expression(condition);
        return checkedCondition.Type == GlslType.Bool
            ? checkedCondition
            : throw GlslException.At(condition.At, $"a condition is a bool, not a {checkedCondition.Type}");
    }

    private void LocalDeclaration(GlslDeclaration declaration)
    {
        (GlslType baseType, IReadOnlyList<GlslExpr?> typeSizes) = Declared(declaration.Type);
        foreach (GlslDeclarator name in declaration.Names)
        {
            GlslType type = WithSizes(baseType, [.. name.Sizes, .. typeSizes], name.Initial, name);
            var variable = new GlslVariable(name.Name, type, GlslStorage.Local);
            if (name.Initial is { } initial)
            {
                name.Initial = Coerce(Initializer(initial, type), type);

                // A constant's value is kept, for array sizes it sets.
                if (declaration.Qualifiers.Has("const"))
                    variable.Initial = name.Initial;
            }
            else if (declaration.Qualifiers.Has("const"))
                throw GlslException.At(name.At, "a constant has no value");
            name.Variable = Declare(variable, name);
        }
    }

    /// <summary>What starts a variable of <paramref name="type"/>: values in braces become its constructor.</summary>
    private GlslExpr Initializer(GlslExpr initial, GlslType type)
    {
        if (initial is not GlslInitializerList list)
            return Expression(initial);
        List<GlslExpr> items;
        if (type.IsArray)
            items = [.. list.Items.Select(item => Coerce(Initializer(item, type.Element), type.Element))];
        else if (type.Shape == GlslShape.Struct)
        {
            IReadOnlyList<(string Name, GlslType Type)> fields = type.Struct!.Fields;
            if (fields.Count != list.Items.Count)
                throw GlslException.At(list.At, $"the structure {type.Struct.Name} has {fields.Count} fields, and {list.Items.Count} values are given");
            items = [.. list.Items.Select((item, index) => Coerce(Initializer(item, fields[index].Type), fields[index].Type))];
        }
        else
        {
            items = [.. list.Items.Select(item => Expression(item))];
        }

        return new GlslCall
        {
            At = list.At,
            Callee = type.Name,
            Constructs = new GlslTypeSpec { At = list.At, Name = type.Name, Resolved = type },
            Arguments = items,
            Kind = GlslCallKind.Constructor,
            Type = type,
        };
    }

    /// <summary>Checks <paramref name="expression"/>: the expression to stand in its place, its type set.</summary>
    private GlslExpr Expression(GlslExpr expression)
    {
        switch (expression)
        {
            case GlslLiteral literal:
                literal.Type = literal.Kind switch
                {
                    GlslLiteralKind.Int => GlslType.Int,
                    GlslLiteralKind.Uint => GlslType.Uint,
                    GlslLiteralKind.Float => GlslType.Float,
                    _ => GlslType.Bool,
                };
                return literal;
            case GlslName name:
                name.Variable = Lookup(name);
                name.Type = name.Variable.Type;
                Uses(name.Variable);
                return name;
            case GlslUnary unary:
                return Unary(unary);
            case GlslBinary binary:
                return Binary(binary);
            case GlslAssign assign:
                return Assign(assign);
            case GlslConditional conditional:
            {
                conditional.Condition = Condition(conditional.Condition);
                conditional.Then = Expression(conditional.Then);
                conditional.Else = Expression(conditional.Else);
                GlslType then = conditional.Then.Type!, otherwise = conditional.Else.Type!;
                if (then != otherwise)
                {
                    if (then.ConvertsTo(otherwise))
                        conditional.Then = Coerce(conditional.Then, otherwise);
                    else if (otherwise.ConvertsTo(then))
                        conditional.Else = Coerce(conditional.Else, then);
                    else
                        throw GlslException.At(conditional.At, $"the branches of ?: are a {then} and a {otherwise}");
                }

                conditional.Type = conditional.Then.Type;
                return conditional;
            }

            case GlslCall call:
                return Call(call);
            case GlslIndex index:
            {
                index.Base = Expression(index.Base);
                index.Index = Expression(index.Index);
                if (index.Index.Type is not { IsInteger: true, Shape: GlslShape.Scalar })
                    throw GlslException.At(index.At, "an index is a whole number");
                GlslType of = index.Base.Type!;
                index.Type = of switch
                {
                    { IsArray: true } => of.Element,
                    { Shape: GlslShape.Vector } => GlslType.Of(of.Scalar, 1),
                    { Shape: GlslShape.Matrix } => GlslType.Of(GlslScalar.Float, of.Rows),
                    _ => throw GlslException.At(index.At, $"a {of} cannot be indexed"),
                };
                return index;
            }

            case GlslMember member:
                return Member(member);
            case GlslLength length:
                length.Base = Expression(length.Base);
                if (!length.Base.Type!.IsArray)
                    throw GlslException.At(length.At, "only an array has a length()");
                length.Type = GlslType.Int;
                return length;
            case GlslSequence sequence:
                for (int index = 0; index < sequence.Items.Count; index++)
                    sequence.Items[index] = Expression(sequence.Items[index]);
                sequence.Type = sequence.Items[^1].Type;
                return sequence;
            case GlslInitializerList list:
                throw GlslException.At(list.At, "values in braces can only start a variable");
            default:
                throw GlslException.At(expression.At, "this expression cannot be drawn");
        }
    }

    /// <summary>The variable <paramref name="name"/> names: declared in a scope, or one of GLSL's own the stage has.</summary>
    private GlslVariable Lookup(GlslName name)
    {
        for (int scope = _scopes.Count - 1; scope >= 0; scope--)
        {
            if (_scopes[scope].TryGetValue(name.Name, out GlslVariable? variable))
                return variable;
        }

        bool vertex = _program.Vertex;
        (GlslType Type, GlslStorage Storage)? builtin = name.Name switch
        {
            "gl_Position" when vertex => (GlslType.Of(GlslScalar.Float, 4), GlslStorage.Builtin),
            "gl_FragCoord" when !vertex => (GlslType.Of(GlslScalar.Float, 4), GlslStorage.Builtin),
            "gl_FragColor" when !vertex => (GlslType.Of(GlslScalar.Float, 4), GlslStorage.Output),
            "gl_FrontFacing" when !vertex => (GlslType.Bool, GlslStorage.Builtin),
            _ => null,
        };
        if (builtin is not { } made)
        {
            throw _blocks.ContainsKey(name.Name)
                ? GlslException.At(name.At, "a block is used only by its members")
                : GlslException.At(name.At, $"there is no variable \"{name.Name}\"");
        }

        var declared = new GlslVariable(name.Name, made.Type, made.Storage);
        Globals[name.Name] = declared;
        _program.Globals.Add(declared);
        return declared;
    }

    /// <summary>Notes that the function being checked uses <paramref name="variable"/>, if it is one Godot's shader passes to the functions that use it.</summary>
    private void Uses(GlslVariable variable)
    {
        if (variable.Storage == GlslStorage.Uniform)
            (_current?.UniformsRead ?? _program.UniformsRead).Add(variable);
        if (_current is not null && variable.Storage is GlslStorage.Global or GlslStorage.Attribute or GlslStorage.Varying or GlslStorage.Output or GlslStorage.Builtin)
            _current.Uses.Add(variable);
    }

    private GlslExpr Member(GlslMember member)
    {
        // A member of a block, used by the block's name, is the uniform it stands for.
        if (member.Base is GlslName { } blockName && _blocks.TryGetValue(blockName.Name, out Dictionary<string, GlslVariable>? members)
            && !_scopes.Any(scope => scope.ContainsKey(blockName.Name)))
        {
            GlslVariable variable = members.TryGetValue(member.Name, out GlslVariable? found)
                ? found
                : throw GlslException.At(member.At, $"the block {blockName.Name} has no member \"{member.Name}\"");
            Uses(variable);
            return new GlslName { At = member.At, Name = member.Name, Variable = variable, Type = variable.Type };
        }

        member.Base = Expression(member.Base);
        GlslType of = member.Base.Type!;
        if (of.Shape == GlslShape.Struct && !of.IsArray)
        {
            (string Name, GlslType Type) field = of.Struct!.Fields.FirstOrDefault(each => each.Name == member.Name);
            member.Type = field.Type ?? throw GlslException.At(member.At, $"the structure {of.Struct.Name} has no field \"{member.Name}\"");
            return member;
        }

        if (!of.IsScalarOrVector)
            throw GlslException.At(member.At, $"a {of} has no member \"{member.Name}\"");
        string[] sets = ["xyzw", "rgba", "stpq"];
        string? set = sets.FirstOrDefault(each => member.Name.All(letter => each.Contains(letter, StringComparison.Ordinal)));
        if (set is null || member.Name.Length > 4 || member.Name.Any(letter => set.IndexOf(letter, StringComparison.Ordinal) >= of.Size))
            throw GlslException.At(member.At, $"\"{member.Name}\" is no swizzle of a {of}");
        member.Type = GlslType.Of(of.Scalar, member.Name.Length);
        return member;
    }

    private GlslExpr Unary(GlslUnary unary)
    {
        unary.Operand = Expression(unary.Operand);
        GlslType of = unary.Operand.Type!;
        bool fits = unary.Operator switch
        {
            "!" => of == GlslType.Bool,
            "~" => of.IsInteger,
            _ => of.IsNumeric || (of.Shape == GlslShape.Matrix && !of.IsArray),
        };
        if (!fits)
            throw GlslException.At(unary.At, $"{unary.Operator} cannot be applied to a {of}");
        unary.Type = of;
        return unary;
    }

    private GlslExpr Binary(GlslBinary binary)
    {
        binary.Left = Expression(binary.Left);
        binary.Right = Expression(binary.Right);
        (GlslType result, GlslType left, GlslType right) = BinaryTypes(binary.Operator, binary.Left.Type!, binary.Right.Type!, binary);
        binary.Left = Coerce(binary.Left, left);
        binary.Right = Coerce(binary.Right, right);
        binary.Type = result;
        return binary;
    }

    /// <summary>What <paramref name="operation"/> of a <paramref name="left"/> and a <paramref name="right"/> gives, and what each is converted to first.</summary>
    private static (GlslType Result, GlslType Left, GlslType Right) BinaryTypes(string operation, GlslType left, GlslType right, GlslNode at)
    {
        switch (operation)
        {
            case "&&" or "||" or "^^":
                if (left != GlslType.Bool || right != GlslType.Bool)
                    break;
                return (GlslType.Bool, left, right);
            case "==" or "!=":
            {
                if (left == right)
                    return (GlslType.Bool, left, right);
                if (left.IsNumeric && right.IsNumeric && left.Shape == right.Shape && left.Size == right.Size)
                {
                    GlslScalar common = Common(left.Scalar, right.Scalar);
                    return (GlslType.Bool, left.WithScalar(common), right.WithScalar(common));
                }

                break;
            }

            case "<" or ">" or "<=" or ">=":
            {
                if (left.Shape != GlslShape.Scalar || right.Shape != GlslShape.Scalar || !left.IsNumeric || !right.IsNumeric)
                    break;
                GlslScalar common = Common(left.Scalar, right.Scalar);
                return (GlslType.Bool, left.WithScalar(common), right.WithScalar(common));
            }

            case "<<" or ">>":
                if (!left.IsInteger || !right.IsInteger)
                    break;
                return (left, left, right);
            case "%" or "&" or "|" or "^":
                if (!left.IsInteger || !right.IsInteger)
                    break;
                return Arithmetic(left, right, at);
            case "+" or "-" or "/" or "*":
            {
                bool leftMatrix = left.Shape == GlslShape.Matrix && !left.IsArray;
                bool rightMatrix = right.Shape == GlslShape.Matrix && !right.IsArray;
                if (leftMatrix || rightMatrix)
                {
                    GlslType asFloat(GlslType type) => type.WithScalar(GlslScalar.Float);
                    // A matrix times a matrix is their product: the left's columns as many as the right's rows. Any
                    // other operation of two matrices goes component by component, of the same columns and rows.
                    if (leftMatrix && rightMatrix && operation == "*" && left.Size == right.Rows)
                        return (GlslType.Matrix(right.Size, left.Rows), left, right);
                    if (leftMatrix && rightMatrix && operation != "*" && left == right)
                        return (left, left, right);
                    if (leftMatrix && right.Shape == GlslShape.Scalar && right.IsNumeric)
                        return (left, left, asFloat(right));
                    if (rightMatrix && left.Shape == GlslShape.Scalar && left.IsNumeric)
                        return (right, asFloat(left), right);

                    // A matrix times a column of as many components as its columns is a column of its rows; a row of
                    // as many components as its rows times the matrix is a row of its columns.
                    if (operation == "*" && leftMatrix && right.Shape == GlslShape.Vector && right.IsNumeric && right.Size == left.Size)
                        return (GlslType.Of(GlslScalar.Float, left.Rows), left, asFloat(right));
                    if (operation == "*" && rightMatrix && left.Shape == GlslShape.Vector && left.IsNumeric && left.Size == right.Rows)
                        return (GlslType.Of(GlslScalar.Float, right.Size), asFloat(left), right);
                    break;
                }

                if (!left.IsNumeric || !right.IsNumeric)
                    break;
                return Arithmetic(left, right, at);
            }
        }

        throw GlslException.At(at.At, $"{operation} cannot be applied to a {left} and a {right}");
    }

    /// <summary>Arithmetic of two scalars or vectors: both made of one kind of number, and a scalar with a vector giving the vector.</summary>
    private static (GlslType Result, GlslType Left, GlslType Right) Arithmetic(GlslType left, GlslType right, GlslNode at)
    {
        GlslScalar common = Common(left.Scalar, right.Scalar);
        GlslType leftTo = left.WithScalar(common), rightTo = right.WithScalar(common);
        if (left.Shape == right.Shape && left.Size == right.Size)
            return (leftTo, leftTo, rightTo);
        if (left.Shape == GlslShape.Scalar)
            return (rightTo, leftTo, rightTo);
        if (right.Shape == GlslShape.Scalar)
            return (leftTo, leftTo, rightTo);
        throw GlslException.At(at.At, $"a {left} and a {right} are of different sizes");
    }

    /// <summary>The kind of number two kinds meet as: a fraction if either is one, otherwise unsigned if either is.</summary>
    private static GlslScalar Common(GlslScalar left, GlslScalar right) =>
        left == GlslScalar.Float || right == GlslScalar.Float ? GlslScalar.Float
        : left == GlslScalar.Uint || right == GlslScalar.Uint ? GlslScalar.Uint
        : left;

    private GlslExpr Assign(GlslAssign assign)
    {
        assign.Target = Expression(assign.Target);
        assign.Value = Expression(assign.Value);
        GlslType target = assign.Target.Type!;
        if (assign.Operator == "=")
        {
            assign.Value = Coerce(assign.Value, target);
        }
        else
        {
            string operation = assign.Operator[..^1];
            (GlslType result, GlslType left, GlslType right) = BinaryTypes(operation, target, assign.Value.Type!, assign);
            if (result != target || left != target)
                throw GlslException.At(assign.At, $"{assign.Operator} of a {assign.Value.Type} cannot be kept in a {target}");
            assign.Value = Coerce(assign.Value, right);
        }

        assign.Type = target;
        return assign;
    }

    private GlslExpr Call(GlslCall call)
    {
        if (call.Kind == GlslCallKind.Constructor)
            return call;
        for (int index = 0; index < call.Arguments.Count; index++)
            call.Arguments[index] = Expression(call.Arguments[index]);
        if (call.Constructs is { } spec)
            return Construct(call, spec);

        List<GlslType> given = [.. call.Arguments.Select(argument => argument.Type!)];
        IReadOnlyList<GlslFunctionSymbol> own = _functions.TryGetValue(call.Callee, out List<GlslFunctionSymbol>? overloads) ? overloads : [];
        IReadOnlyList<GlslBuiltin> builtins = GlslBuiltins.Named(call.Callee);
        if (own.Count == 0 && builtins.Count == 0)
            throw GlslException.At(call.At, $"there is no function \"{call.Callee}\"");

        GlslFunctionSymbol? function = Best(own, each => each.Parameters, each => each.Directions, given, exact: true)
            ?? null;
        GlslBuiltin? builtin = function is null ? Best(builtins, each => each.Parameters, each => each.Directions, given, exact: true) : null;
        if (function is null && builtin is null)
        {
            function = Best(own, each => each.Parameters, each => each.Directions, given, exact: false);
            builtin = function is null ? Best(builtins, each => each.Parameters, each => each.Directions, given, exact: false) : null;
        }

        IReadOnlyList<GlslType> parameters;
        if (function is not null)
        {
            call.Kind = GlslCallKind.Function;
            call.Function = function;
            call.Type = function.Returns;
            parameters = function.Parameters;
            if (_current is { } caller)
                caller.Calls.Add(function);
            else
                _program.CalledOutside.Add(function);
        }
        else if (builtin is not null)
        {
            call.Kind = GlslCallKind.Builtin;
            call.Builtin = builtin;
            call.Type = builtin.Returns;
            parameters = builtin.Parameters;
        }
        else
        {
            throw GlslException.At(call.At, $"no function \"{call.Callee}\" takes ({string.Join(", ", given)})");
        }

        for (int index = 0; index < call.Arguments.Count; index++)
            call.Arguments[index] = Coerce(call.Arguments[index], parameters[index]);
        return call;
    }

    /// <summary>The candidate whose parameters <paramref name="given"/> fit: exactly, or by GLSL's conversions with the fewest of them.</summary>
    private static T? Best<T>(IReadOnlyList<T> candidates, Func<T, IReadOnlyList<GlslType>> parametersOf, Func<T, IReadOnlyList<string>> directionsOf, IReadOnlyList<GlslType> given, bool exact)
        where T : class
    {
        T? best = null;
        int fewest = int.MaxValue;
        foreach (T candidate in candidates)
        {
            IReadOnlyList<GlslType> parameters = parametersOf(candidate);
            IReadOnlyList<string> directions = directionsOf(candidate);
            if (parameters.Count != given.Count)
                continue;
            int conversions = 0;
            bool fits = true;
            for (int index = 0; index < given.Count && fits; index++)
            {
                if (given[index] == parameters[index])
                    continue;
                if (exact || directions[index] != "in" || !given[index].ConvertsTo(parameters[index]))
                    fits = false;
                conversions++;
            }

            if (fits && conversions < fewest)
            {
                best = candidate;
                fewest = conversions;
            }
        }

        return best;
    }

    /// <summary>A constructor: of an array, a structure, or a scalar, vector or matrix from the components given.</summary>
    private GlslExpr Construct(GlslCall call, GlslTypeSpec spec)
    {
        GlslType type = spec.Sizes is [null] ? Resolve(new GlslTypeSpec { At = spec.At, Name = spec.Name, Struct = spec.Struct }) : Resolve(spec);
        if (spec.Sizes is [null])
            type = type with { ArrayLength = call.Arguments.Count };
        call.Kind = GlslCallKind.Constructor;
        call.Type = type;
        if (type.IsArray)
        {
            if (call.Arguments.Count != type.ArrayLength)
                throw GlslException.At(call.At, $"an array of {type.ArrayLength} is constructed from {call.Arguments.Count} values");
            for (int index = 0; index < call.Arguments.Count; index++)
                call.Arguments[index] = Coerce(call.Arguments[index], type.Element);
            return call;
        }

        if (type.Shape == GlslShape.Struct)
        {
            IReadOnlyList<(string Name, GlslType Type)> fields = type.Struct!.Fields;
            if (fields.Count != call.Arguments.Count)
                throw GlslException.At(call.At, $"the structure {type.Struct.Name} has {fields.Count} fields, and {call.Arguments.Count} values are given");
            for (int index = 0; index < call.Arguments.Count; index++)
                call.Arguments[index] = Coerce(call.Arguments[index], fields[index].Type);
            return call;
        }

        if (type.Shape is GlslShape.Sampler or GlslShape.Void)
            throw GlslException.At(call.At, $"a {type} cannot be constructed");
        if (call.Arguments.Count == 0)
            throw GlslException.At(call.At, $"a {type} is constructed from nothing");
        foreach (GlslExpr argument in call.Arguments)
        {
            if (argument.Type is not { IsArray: false, Shape: GlslShape.Scalar or GlslShape.Vector or GlslShape.Matrix })
                throw GlslException.At(argument.At, $"a {type} cannot be constructed from a {argument.Type}");
        }

        bool single = call.Arguments.Count == 1 && call.Arguments[0].Type!.Shape is GlslShape.Scalar or GlslShape.Matrix;
        int given = call.Arguments.Sum(argument => argument.Type!.Components);
        if (!single && given < type.Components)
            throw GlslException.At(call.At, $"a {type} is constructed from too few components");
        return call;
    }

    /// <summary><paramref name="value"/> as a <paramref name="type"/>, converted as GLSL converts on its own.</summary>
    private static GlslExpr Coerce(GlslExpr value, GlslType type)
    {
        GlslType of = value.Type!;
        if (of == type)
            return value;
        if (!of.ConvertsTo(type))
            throw GlslException.At(value.At, $"a {of} cannot be used as a {type}");

        // A whole number written as a number is written as the number it becomes.
        if (value is GlslLiteral literal && type.Shape == GlslShape.Scalar)
        {
            string written = type.Scalar == GlslScalar.Float
                ? double.Parse(literal.Value, CultureInfo.InvariantCulture).ToString("R", CultureInfo.InvariantCulture)
                : literal.Value;
            return new GlslLiteral
            {
                At = literal.At,
                Kind = type.Scalar == GlslScalar.Float ? GlslLiteralKind.Float : GlslLiteralKind.Uint,
                Value = written,
                Type = type,
            };
        }

        return new GlslConvert { At = value.At, Value = value, Type = type };
    }

    /// <summary>The value of a whole-number constant expression, such as an array's size.</summary>
    private static int ConstantInt(GlslExpr expression) => expression switch
    {
        GlslLiteral { Kind: GlslLiteralKind.Int or GlslLiteralKind.Uint } literal => int.Parse(literal.Value, CultureInfo.InvariantCulture),
        GlslName { Variable.Initial: { } initial } => ConstantInt(initial),
        GlslConvert convert => ConstantInt(convert.Value),
        GlslUnary { Operator: "-" } unary => -ConstantInt(unary.Operand),
        GlslUnary { Operator: "+" } unary => ConstantInt(unary.Operand),
        GlslBinary binary => binary.Operator switch
        {
            "+" => ConstantInt(binary.Left) + ConstantInt(binary.Right),
            "-" => ConstantInt(binary.Left) - ConstantInt(binary.Right),
            "*" => ConstantInt(binary.Left) * ConstantInt(binary.Right),
            "/" => ConstantInt(binary.Left) / ConstantInt(binary.Right),
            "%" => ConstantInt(binary.Left) % ConstantInt(binary.Right),
            _ => throw GlslException.At(binary.At, "an array's size is a constant whole number"),
        },
        GlslCall { Kind: GlslCallKind.Constructor, Arguments: [{ } only] } call when call.Type is { Shape: GlslShape.Scalar } => ConstantInt(only),
        _ => throw GlslException.At(expression.At, "an array's size is a constant whole number"),
    };
}
