Imports System.Numerics
Imports EDGameEngine.Core
Imports Windows.UI
''' <summary>
''' A vertex that carries a layer index.
''' </summary>
Public Class VertexWithLayer
    Inherits Vertex
    ''' <summary>
    ''' Layer index.
    ''' </summary>
    Public Property LayerIndex As Integer
    ''' <summary>
    ''' Centre.
    ''' </summary>
    Public Property Center As Vector2
    ''' <summary>
    ''' User-defined size.
    ''' </summary>
    Public Property UserSize As Single
    ''' <summary>
    ''' User-defined colour.
    ''' </summary>
    Public Property UserColor As Color
    ''' <summary>
    ''' Next point.
    ''' </summary>
    Public Property NextPoint As VertexWithLayer
End Class
