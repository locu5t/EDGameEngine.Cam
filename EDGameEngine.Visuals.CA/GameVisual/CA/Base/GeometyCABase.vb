Imports EDGameEngine.Core
Imports EDGameEngine.Visuals
Imports Microsoft.Graphics.Canvas
Imports Microsoft.Graphics.Canvas.Geometry
''' <summary>
''' Base class for polygon-grid cellular automata.
''' </summary>
Public MustInherit Class GeometyCABase
    Inherits GameBody
    Implements IGeometryCA

    Public Property Width As Integer
    Public Property Height As Integer

    Public Property Image As CanvasBitmap

    Public Property Cells As ICell(,) Implements ICellularAutomata.Cells
    Public Property Geometry As CanvasGeometry Implements IGeometryCA.Geometry

End Class
