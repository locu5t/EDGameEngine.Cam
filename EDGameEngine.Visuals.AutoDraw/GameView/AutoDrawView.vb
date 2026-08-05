Imports EDGameEngine.Core
Imports EDGameEngine.Core.Graphics
Imports Microsoft.Graphics.Canvas

''' <summary>
''' Renders the automatic painter onto the game canvas.
''' </summary>
''' <remarks>
''' <para>
''' The canvas is created lazily and rebuilt whenever the image size or layer count
''' changes. The original held it in a <c>Static</c> local:
''' </para>
''' <code>
''' Static Canvas As New LayerCanvas(session, Target.ImageSize, Target.LayerCount)
''' </code>
''' <para>
''' which VB initialises exactly once for the lifetime of the instance. Painting a
''' second, differently sized image reused the first canvas, so strokes were clipped
''' to the old bounds or scattered outside them. Because the initialiser also ran
''' inside the draw call, the very first frame paid the cost of allocating every
''' render target while the device was mid-draw.
''' </para>
''' </remarks>
Public Class AutoDrawView
    Inherits TypedCanvasView(Of IAutoDrawModel)
    Implements IDisposable

    Private m_canvas As LayerCanvas
    Private m_canvasSize As Size
    Private m_canvasLayers As Integer
    Private m_disposed As Boolean

    Public Overrides Sub OnDraw(session As CanvasDrawingSession)
        If Target Is Nothing Then
            Return
        End If

        EnsureCanvas(session)

        If m_canvas Is Nothing Then
            Return
        End If

        ' Only open drawing sessions when there is something to paint. Creating and
        ' disposing a session per layer every frame - as the original did - is a
        ' measurable cost once the queue has drained and the painting is complete.
        If Not Target.CurrentPoints.IsEmpty Then
            Using render = m_canvas.CreateLayerRender()
                Dim point As VertexWithLayer = Nothing
                While Target.CurrentPoints.TryDequeue(point)
                    If point IsNot Nothing Then
                        render.FillCircle(point)
                    End If
                End While
            End Using
        End If

        m_canvas.OnDraw(session)
    End Sub

    ''' <summary>
    ''' Creates the layered canvas, or rebuilds it if the painting geometry changed.
    ''' </summary>
    Private Sub EnsureCanvas(session As CanvasDrawingSession)
        Dim size = Target.ImageSize
        Dim layers = Math.Max(1, Target.LayerCount)

        If size.Width <= 0 OrElse size.Height <= 0 Then
            Return
        End If

        Dim matches = m_canvas IsNot Nothing AndAlso
                      m_canvasLayers = layers AndAlso
                      m_canvasSize.Width = size.Width AndAlso
                      m_canvasSize.Height = size.Height

        If matches Then
            Return
        End If

        m_canvas?.Dispose()
        m_canvas = New LayerCanvas(session, size, layers)
        m_canvasSize = size
        m_canvasLayers = layers
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        If m_disposed Then
            Return
        End If

        m_disposed = True
        m_canvas?.Dispose()
        m_canvas = Nothing
    End Sub

End Class
