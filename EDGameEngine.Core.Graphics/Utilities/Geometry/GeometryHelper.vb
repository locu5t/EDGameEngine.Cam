Imports System.Numerics
Imports EDGameEngine.Core.Utilities
Imports Microsoft.Graphics.Canvas
Imports Microsoft.Graphics.Canvas.Geometry
''' <summary>
''' Geometry helpers.
''' </summary>
Public Class GeometryHelper
    ''' <summary>
    ''' Creates a regular polygon from a side count, radius and rotation.
    ''' </summary>
    Public Shared Function CreateRegularPolygon(creator As ICanvasResourceCreator, count As Integer, radius As Single, Optional rotation As Single = 0) As CanvasGeometry
        Dim points As New List(Of Vector2)
        Dim vec As New Vector2(0, -radius)
        vec.Rotate(rotation)
        Dim rotate As Single = CSng(Math.PI / count * 2)
        points.Add(vec)
        For i = 1 To count - 1
            points.Add(vec.RotateNew(rotate * i))
        Next
        Return CanvasGeometry.CreatePolygon(creator, points.ToArray)
    End Function
    ''' <summary>
    ''' Creates a polygon from a set of vertices.
    ''' </summary>
    Public Shared Function CreatePolygon(creator As ICanvasResourceCreator, points As Vector2()) As CanvasGeometry
        Return CanvasGeometry.CreatePolygon(creator, points)
    End Function
End Class
