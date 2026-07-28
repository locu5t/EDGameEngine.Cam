Imports System.Numerics
Imports Windows.UI
''' <summary>
''' Line primitive.
''' </summary>
Public Class VisualLine
    Inherits GeometryBase
    ''' <summary>
    ''' Point set.
    ''' </summary>
    Public Property Points As New List(Of Vector2)
    ''' <summary>
    ''' Line width.
    ''' </summary>
    Public Property Width As Single = 1.0F

    Public Overrides Sub StartEx()

    End Sub

    Public Overrides Sub UpdateEx()

    End Sub
End Class
