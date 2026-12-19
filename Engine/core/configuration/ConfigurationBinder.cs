using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;

namespace Engine.Configuration;

/// <summary>
/// The typed ways a configuration is read and written (#5253). A group of settings is a record whose properties are the
/// settings, each with its default as its initial value; it is the section named for its class, read whole
/// (<see cref="Get{T}(IConfiguration)"/>) and written whole (<see cref="Set{T}(IConfiguration, T)"/>), a value taking its
/// default where the configuration holds none. A value is written as text: true or false, a whole or other number as
/// written without regard to culture, a choice by its name, and a dictionary as the values beneath its section by their
/// paths from it. A value alone is read with <see cref="GetValue{T}(IConfiguration, string, T)"/>.
/// </summary>
public static class ConfigurationBinder
{
    /// <summary>
    /// What a group of settings must keep of itself to be bound: its parameterless constructor and its public properties. A
    /// generic member that hands its type on to this class's members says it of its own type with this.
    /// </summary>
    public const DynamicallyAccessedMemberTypes Bindable = DynamicallyAccessedMemberTypes.PublicParameterlessConstructor | DynamicallyAccessedMemberTypes.PublicProperties;

    /// <summary>The group of settings of type <typeparamref name="T"/>: the section named as its class, bound as it.</summary>
    /// <exception cref="InvalidDataException">A value held is not one its setting can be.</exception>
    public static T Get<[DynamicallyAccessedMembers(Bindable)] T>(this IConfiguration configuration)
        where T : class, new()
    {
        ArgumentNullException.ThrowIfNull(configuration);
        IConfigurationSection section = configuration.GetSection(typeof(T).Name);
        return section is ConfigurationSection { Root: { } root } && configuration is ConfigurationRoot
            ? root.Bound(() => Bind<T>(section))
            : Bind<T>(section);
    }

    /// <summary>
    /// Writes <paramref name="group"/> to the section named as its class: each setting it has otherwise than the
    /// configuration does, so that one never set keeps following its default.
    /// </summary>
    public static void Set<[DynamicallyAccessedMembers(Bindable)] T>(this IConfiguration configuration, T group)
        where T : class, new()
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(group);
        T held = configuration.Get<T>();
        IConfigurationSection section = configuration.GetSection(typeof(T).Name);
        foreach (PropertyInfo property in Settings(typeof(T)))
        {
            object? now = property.GetValue(group);
            if (property.PropertyType == typeof(IReadOnlyDictionary<string, string>))
            {
                var was = (IReadOnlyDictionary<string, string>)property.GetValue(held)!;
                var given = (IReadOnlyDictionary<string, string>)now!;
                IConfigurationSection under = section.GetSection(property.Name);
                foreach (string gone in was.Keys.Where(key => !given.ContainsKey(key)))
                    under[gone] = null;
                foreach ((string key, string value) in given)
                    under[key] = value;
                continue;
            }

            if (!Equals(now, property.GetValue(held)))
                section[property.Name] = Written(now);
        }
    }

    /// <summary>Writes the group of type <typeparamref name="T"/> as <paramref name="change"/> makes it of what it is.</summary>
    public static void Update<[DynamicallyAccessedMembers(Bindable)] T>(this IConfiguration configuration, Func<T, T> change)
        where T : class, new()
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(change);
        configuration.Set(change(configuration.Get<T>()));
    }

    /// <summary>The value at <paramref name="key"/> as <typeparamref name="T"/>: true or false, a number, a choice or text; <paramref name="defaultValue"/> where none is held.</summary>
    /// <exception cref="InvalidDataException">The value held is not a <typeparamref name="T"/>.</exception>
    public static T GetValue<T>(this IConfiguration configuration, string key, T defaultValue)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        return configuration[key] is { } text ? (T)Read(typeof(T), text, key)! : defaultValue;
    }

    private static T Bind<[DynamicallyAccessedMembers(Bindable)] T>(IConfigurationSection section)
        where T : class, new()
    {
        var group = new T();
        foreach (PropertyInfo property in Settings(typeof(T)))
        {
            if (property.PropertyType == typeof(IReadOnlyDictionary<string, string>))
            {
                IConfigurationSection under = section.GetSection(property.Name);
                var values = new SortedDictionary<string, string>(StringComparer.Ordinal);
                Gather(under, "", values);
                if (values.Count > 0)
                    Give(group, property, values);
                continue;
            }

            if (section[property.Name] is { } text)
                Give(group, property, Read(property.PropertyType, text, ConfigurationPath.Combine(section.Path, property.Name)));
        }

        return group;
    }

    /// <summary>Sets <paramref name="property"/> of <paramref name="group"/>, what its setter throws thrown as it is: a value it holds is not one it can be.</summary>
    private static void Give(object group, PropertyInfo property, object? value)
    {
        try
        {
            property.SetValue(group, value);
        }
        catch (TargetInvocationException thrown) when (thrown.InnerException is { } cause)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(cause).Throw();
        }
    }

    /// <summary>Every value beneath <paramref name="section"/>, by its path from where the dictionary's section is.</summary>
    private static void Gather(IConfigurationSection section, string from, SortedDictionary<string, string> values)
    {
        foreach (IConfigurationSection child in section.GetChildren())
        {
            string path = ConfigurationPath.Combine(from, child.Key);
            if (child.Value is { } value)
                values[path] = value;
            Gather(child, path, values);
        }
    }

    /// <summary>The settings of a group: its public properties that are set.</summary>
    private static IEnumerable<PropertyInfo> Settings([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] Type group) =>
        group.GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(property => property.CanWrite);

    private static object? Read(Type type, string text, string path)
    {
        Type value = Nullable.GetUnderlyingType(type) ?? type;
        if (value == typeof(string))
            return text;
        if (value == typeof(bool))
        {
            return text switch
            {
                "true" => true,
                "false" => false,
                _ => throw Wrong(path, text, "neither true nor false"),
            };
        }

        if (value == typeof(int))
            return int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int whole) ? whole : throw Wrong(path, text, "not a whole number");
        if (value == typeof(double))
            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double number) ? number : throw Wrong(path, text, "not a number");
        if (value.IsEnum)
        {
            return Enum.TryParse(value, text, ignoreCase: true, out object? choice) && Enum.IsDefined(value, choice!) && !char.IsDigit(text[0]) && text[0] != '-'
                ? choice
                : throw Wrong(path, text, $"none of {string.Join(", ", Enum.GetNames(value))}");
        }

        throw new NotSupportedException($"The setting \"{path}\" is a {type.Name}, which the configuration does not hold.");
    }

    private static string? Written(object? value) => value switch
    {
        null => null,
        bool flag => flag ? "true" : "false",
        int whole => whole.ToString(CultureInfo.InvariantCulture),
        double number => number.ToString("R", CultureInfo.InvariantCulture),
        Enum choice => choice.ToString(),
        string text => text,
        _ => throw new NotSupportedException($"A {value.GetType().Name} is not a value the configuration holds."),
    };

    private static InvalidDataException Wrong(string path, string text, string what) =>
        new($"The setting \"{path}\" is \"{text}\", which is {what}.");
}
