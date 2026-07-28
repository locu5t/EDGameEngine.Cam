Imports Microsoft.Graphics.Canvas
Imports Microsoft.UI
Imports Windows.UI
''' <summary>
''' A canvas with multiple render layers.
''' </summary>
Public Class LayerCanvas
    ''' <summary>
    ''' Canvases.
    ''' </summary>
    Public Property Canvas As CanvasRenderTarget()
    ''' <summary>
    ''' Foreground.
    ''' </summary>
    Public Property Foreground As CanvasRenderTarget

    ''' <summary>
    ''' Creates and initialises an instance.
    ''' </summary>
    Public Sub New(session As CanvasDrawingSession, size As Size, count As Integer)
        ReDim Canvas(count - 1)
        For i = 0 To Canvas.Count - 1
            Canvas(i) = New CanvasRenderTarget(session, size)
            Using ds = Canvas(i).CreateDrawingSession
                ds.Clear(Colors.Transparent)
            End Using
        Next
        Foreground = New CanvasRenderTarget(session, size)
    End Sub
    ''' <summary>
    ''' Creates the layer renderer.
    ''' </summary>
    Public Function CreateLayerRender() As LayerRender
        Return New LayerRender(Me)
    End Function
    ''' <summary>
    ''' Draws.
    ''' </summary>
    Public Sub OnDraw(session As CanvasDrawingSession)
        For i = 0 To Canvas.Count - 1
            session.DrawImage(Canvas(i))
        Next
        Using shadow = New Effects.ShadowEffect With {.Source = Foreground}
            session.DrawImage(shadow)
        End Using
    End Sub
End Class

