Imports System.Collections.Concurrent
Imports EDGameEngine.Core
Imports EDGameEngine.Visuals
Imports Microsoft.Graphics.Canvas
''' <summary>
''' Automatic-drawing model contract.
''' </summary>
Public Interface IAutoDrawModel
    Inherits IGameVisual
    ''' <summary>
    ''' Points drawn this frame.
    ''' </summary>
    Property CurrentPoints As ConcurrentQueue(Of VertexWithLayer)
    ''' <summary>
    ''' Source image.
    ''' </summary>
    Property Image As CanvasBitmap
    ''' <summary>
    ''' Image size.
    ''' </summary>
    Property ImageSize As Size
    ''' <summary>
    ''' Layer count.
    ''' </summary>
    Property LayerCount As Integer
    ''' <summary>
    ''' Stroke length per frame.
    ''' </summary>
    Property PointsCountPerFrame As Integer
    ''' <summary>
    ''' Maximum stroke length per frame.
    ''' </summary>
    Property PointsCountMaxPerFrame As Integer
    ''' <summary>
    ''' Vertex provider.
    ''' </summary>
    Property VertexWithLayerProvider As IVertexWithLayerProvider
End Interface
