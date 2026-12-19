namespace Engine.Configuration;

/// <summary>
/// The player's configuration, as values by key, a key being a path of names parted by ':' (<see cref="ConfigurationPath"/>):
/// the one way anything reads it (#5253). It is handed over by dependency injection, as every dependency is. It is the
/// project's own, shaped as Microsoft.Extensions.Configuration's is; nothing of that library is used, and nothing needs
/// to work with it. A group of settings is read whole, as the class whose properties they are
/// (<see cref="ConfigurationBinder.Get{T}(IConfiguration)"/>), and a value alone through the typed extensions
/// (<see cref="ConfigurationBinder.GetValue{T}(IConfiguration, string, T)"/>).
/// </summary>
public interface IConfiguration
{
    /// <summary>The value at <paramref name="key"/>, a path from here; null where there is none. Setting null takes it away.</summary>
    string? this[string key] { get; set; }

    /// <summary>The section at <paramref name="key"/>, a path from here, whether or not anything is in it.</summary>
    IConfigurationSection GetSection(string key);

    /// <summary>The sections directly beneath this, each named once, in the order of their names.</summary>
    IEnumerable<IConfigurationSection> GetChildren();
}

/// <summary>A part of the configuration: the values beneath one path, and the value at it.</summary>
public interface IConfigurationSection : IConfiguration
{
    /// <summary>The last name of its path.</summary>
    string Key { get; }

    /// <summary>Its path from the root.</summary>
    string Path { get; }

    /// <summary>The value at its path; null where there is none.</summary>
    string? Value { get; set; }
}
