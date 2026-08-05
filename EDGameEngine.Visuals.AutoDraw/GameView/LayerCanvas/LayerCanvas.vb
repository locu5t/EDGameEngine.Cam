Imports Microsoft.Graphics.Canvas
Imports Microsoft.UI

''' <summary>
''' A stack of transparent render targets, one per painting pass, composited in
''' order to produce the finished image.
''' </summary>
''' <remarks>
''' Now disposable. <see cref="CanvasRenderTarget"/> owns a GPU surface, and the
''' original never released them - each canvas leaked
''' <c>(LayerCount + 1) x width x height x 4</c> bytes of video memory. At the
''' default eight layers and a 1920x1080 source that is roughly 75 MB per painting.
''' </remarks>
Public NotInheritable Class LayerCanvas
    Implements IDisposable

    Private m_disposed As Boolean

    ''' <summary>
    ''' One render target per pass, painted coarse-to-fine.
    ''' </summary>
    Public ReadOnly Property Canvas As CanvasRenderTarget()

    ''' <summary>
    ''' Silhouette layer used to cast a soft shadow under the whole painting.
    ''' </summary>
    Public ReadOnly Property Foreground As CanvasRenderTarget

    Public Sub New(session As CanvasDrawingSession, size As Size, count As Integer)
        ArgumentNullException.ThrowIfNull(session)

        Dim layers = Math.Max(1, count)
        Canvas = New CanvasRenderTarget(layers - 1) {}

        For i = 0 To layers - 1
            Canvas(i) = New CanvasRenderTarget(session, size)
            Using ds = Canvas(i).CreateDrawingSession()
                ds.Clear(Colors.Transparent)
            End Using
        Next

        Foreground = New CanvasRenderTarget(session, size)
        Using ds = Foreground.CreateDrawingSession()
            ' The original left the foreground uninitialised, so its contents were
            ' undefined until the first stroke cleared it.
            ds.Clear(Colors.Transparent)
        End Using
    End Sub

    ''' <summary>
    ''' Opens drawing sessions across every layer.
    ''' </summary>
    Public Function CreateLayerRender() As LayerRender
        ObjectDisposedException.ThrowIf(m_disposed, Me)
        Return New LayerRender(Me)
    End Function

    ''' <summary>
    ''' Composites the layers onto the target session.
    ''' </summary>
    Public Sub OnDraw(session As CanvasDrawingSession)
        If m_disposed Then
            Return
        End If

        For i = 0 To Canvas.Length - 1
            session.DrawImage(Canvas(i))
        Next

        Using shadow As New Effects.ShadowEffect With {.Source = Foreground}
            session.DrawImage(shadow)
        End Using
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        If m_disposed Then
            Return
        End If

        m_disposed = True

        If Canvas IsNot Nothing Then
            For i = 0 To Canvas.Length - 1
                Canvas(i)?.Dispose()
            Next
        End If

        Foreground?.Dispose()
    End Sub

End Class
