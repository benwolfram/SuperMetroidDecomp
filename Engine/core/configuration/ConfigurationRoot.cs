namespace Engine.Configuration;

/// <summary>The keys of the configuration: paths of names parted by ':'.</summary>
public static class ConfigurationPath
{
    /// <summary>What parts one name of a path from the next.</summary>
    public const string KeyDelimiter = ":";

    /// <summary>The path of <paramref name="names"/>, one beneath the other.</summary>
    public static string Combine(params string[] names) => string.Join(KeyDelimiter, names.Where(name => name.Length > 0));

    /// <summary>The last name of <paramref name="path"/>.</summary>
    public static string GetSectionKey(string path) => path[(path.LastIndexOf(':') + 1)..];
}

/// <summary>
/// The configuration the player keeps (<see cref="Core.Options.Settings"/>): its values by their paths, read and written
/// where they are kept, so that what is set is saved with the options. What is read as a group of settings is kept until a
/// value is set (<see cref="Bound"/>), each group being a record that does not change.
/// </summary>
public sealed class ConfigurationRoot : IConfiguration
{
    private readonly Dictionary<string, string> _values;
    private readonly Dictionary<Type, object> _bound = [];

    /// <summary>
    /// The configuration <paramref name="values"/> keeps. A value kept as it was before the configuration was (its key
    /// and its value as <paramref name="formerly"/> is given them) is kept from then on as <paramref name="formerly"/>
    /// answers, a key and a value, or taken away where it answers none; one it answers as it is stays as it is.
    /// </summary>
    public ConfigurationRoot(Dictionary<string, string> values, Func<string, string, (string Key, string Value)?> formerly)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(formerly);
        _values = values;
        foreach ((string key, string value) in _values.ToList())
        {
            (string Key, string Value)? now = formerly(key, value);
            if (now == (key, value))
                continue;
            _values.Remove(key);
            if (now is { } moved)
                _values.TryAdd(moved.Key, moved.Value);
        }
    }

    /// <inheritdoc/>
    public string? this[string key]
    {
        get => _values.GetValueOrDefault(key);
        set
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(key);
            if (value is null ? !_values.Remove(key) : _values.TryGetValue(key, out string? held) && held == value)
                return;
            if (value is not null)
                _values[key] = value;
            _bound.Clear();
        }
    }

    /// <inheritdoc/>
    public IConfigurationSection GetSection(string key) => new ConfigurationSection(this, key);

    /// <inheritdoc/>
    public IEnumerable<IConfigurationSection> GetChildren() => ChildrenOf("");

    /// <summary>The sections directly beneath <paramref name="path"/>, empty for the root.</summary>
    internal IEnumerable<IConfigurationSection> ChildrenOf(string path)
    {
        string prefix = path.Length == 0 ? "" : path + ConfigurationPath.KeyDelimiter;
        return _values.Keys
            .Where(key => key.StartsWith(prefix, StringComparison.Ordinal) && key.Length > prefix.Length)
            .Select(key => key[prefix.Length..].Split(':')[0])
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .Select(name => new ConfigurationSection(this, prefix + name))
            .ToList();
    }

    /// <summary>The group of type <typeparamref name="T"/> as last read, or <paramref name="read"/>'s, kept until a value is set.</summary>
    internal T Bound<T>(Func<T> read)
        where T : class
    {
        if (_bound.TryGetValue(typeof(T), out object? kept))
            return (T)kept;
        T made = read();
        _bound[typeof(T)] = made;
        return made;
    }
}

/// <summary>The section of a configuration at a path.</summary>
internal sealed class ConfigurationSection(ConfigurationRoot root, string path) : IConfigurationSection
{
    /// <inheritdoc/>
    public string Key => ConfigurationPath.GetSectionKey(path);

    /// <inheritdoc/>
    public string Path => path;

    /// <inheritdoc/>
    public string? Value
    {
        get => root[path];
        set => root[path] = value;
    }

    /// <inheritdoc/>
    public string? this[string key]
    {
        get => root[ConfigurationPath.Combine(path, key)];
        set => root[ConfigurationPath.Combine(path, key)] = value;
    }

    /// <inheritdoc/>
    public IConfigurationSection GetSection(string key) => new ConfigurationSection(root, ConfigurationPath.Combine(path, key));

    /// <inheritdoc/>
    public IEnumerable<IConfigurationSection> GetChildren() => root.ChildrenOf(path);

    /// <summary>The root it is a section of.</summary>
    internal ConfigurationRoot Root => root;
}
