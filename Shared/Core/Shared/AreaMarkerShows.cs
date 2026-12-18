namespace Rebirth.Shared;

/// <summary>When a marker on an area's map shows.</summary>
public enum AreaMarkerShows
{
    /// <summary>While the cell it marks shows: explored, or revealed with the map.</summary>
    WithCell,

    /// <summary>Only once the cell it marks has been explored.</summary>
    Explored,

    /// <summary>Always.</summary>
    Always,
}
