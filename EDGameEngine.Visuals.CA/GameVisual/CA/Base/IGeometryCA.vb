Imports Microsoft.Graphics.Canvas.Geometry
''' <summary>
''' Polygon-grid cellular automaton.
''' </summary>
Public Interface IGeometryCA
    Inherits ICellularAutomata
    ''' <summary>
    ''' Geometry.
    ''' </summary>
    Property Geometry As CanvasGeometry
End Interface
