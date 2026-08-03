Imports EDGameEngine.Core
''' <summary>
''' Fractal.
''' </summary>
Public Interface IFractal
    Inherits IGameBody
    ''' <summary>
    ''' Vertices.
    ''' </summary>
    Property Vertexs As Concurrent.ConcurrentQueue(Of Vertex)
End Interface
