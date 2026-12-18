namespace SuperMetroid.Core.Map;

/// <summary>
/// How a map screen shows one area-map cell (#1513): the cell, in the shade its exploration selects.
/// </summary>
/// <param name="Cell">How the cell looks.</param>
/// <param name="Shade">The shade the screen shows the cell in.</param>
public readonly partial record struct ShownMapCell(MapCell Cell, MapCellShade Shade)
{
}
