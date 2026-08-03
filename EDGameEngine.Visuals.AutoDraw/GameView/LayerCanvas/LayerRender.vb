Imports EDGameEngine.Core.Utilities
Imports Microsoft.Graphics.Canvas
Imports Microsoft.UI
Imports System.Numerics

''' <summary>
''' Holds open drawing sessions for every layer of a <see cref="LayerCanvas"/> so a
''' batch of dabs can be painted without reopening a session per stroke.
''' </summary>
''' <remarks>
''' The disposal logic is corrected here. The original disposed the per-layer
''' sessions only when <c>disposing</c> was true but disposed
''' <c>ForegroundSession</c> unconditionally - including from a finalizer, where
''' touching another managed object is undefined. It also never called
''' <see cref="GC.SuppressFinalize"/>. This type owns only managed resources, so it
''' has a plain <see cref="Dispose"/> and no finalizer.
''' </remarks>
Public NotInheritable Class LayerRender
    Implements IDisposable

    Private ReadOnly m_sessions As CanvasDrawingSession()
    Private ReadOnly m_foregroundSession As CanvasDrawingSession
    Private ReadOnly m_random As Random
    Private m_disposed As Boolean

    ''' <summary>
    ''' Drawing sessions, one per painting pass.
    ''' </summary>
    Public ReadOnly Property Sessions As CanvasDrawingSession()
        Get
            Return m_sessions
        End Get
    End Property

    ''' <summary>
    ''' Drawing session for the silhouette layer.
    ''' </summary>
    Public ReadOnly Property ForegroundSession As CanvasDrawingSession
        Get
            Return m_foregroundSession
        End Get
    End Property

    Public Sub New(paint As LayerCanvas)
        ArgumentNullException.ThrowIfNull(paint)

        m_random = New Random()
        m_sessions = New CanvasDrawingSession(paint.Canvas.Length - 1) {}

        For i = 0 To m_sessions.Length - 1
            m_sessions(i) = paint.Canvas(i).CreateDrawingSession()
        Next

        m_foregroundSession = paint.Foreground.CreateDrawingSession()
        m_foregroundSession.Clear(Colors.Transparent)
    End Sub

    ''' <summary>
    ''' Paints a single circular dab.
    ''' </summary>
    Public Sub FillCircle(point As VertexWithLayer)
        If point Is Nothing Then
            Return
        End If

        ' Clamp rather than throw: a malformed layer index used to raise
        ' IndexOutOfRangeException from inside the draw call, which takes down the
        ' whole render thread.
        Dim index = Math.Clamp(point.LayerIndex, 0, m_sessions.Length - 1)

        m_sessions(index).FillCircle(point.Position, point.UserSize, point.UserColor)
        m_foregroundSession.FillCircle(point.Position, point.UserSize, Colors.Black)
    End Sub

    ''' <summary>
    ''' Draws the segment from a point to its successor.
    ''' </summary>
    Public Sub DrawLine(point As VertexWithLayer)
        If point Is Nothing OrElse point.NextPoint Is Nothing Then
            Return
        End If

        Dim index = Math.Clamp(point.LayerIndex, 0, m_sessions.Length - 1)

        m_sessions(index).DrawLine(point.Position, point.NextPoint.Position, point.UserColor, point.UserSize)
        m_foregroundSession.DrawLine(point.Position, point.NextPoint.Position, point.UserColor, 1.0F)
    End Sub

    ''' <summary>
    ''' Draws a short stroke through a point at a random angle, for a sketched look.
    ''' </summary>
    Public Sub DrawRandomLine(point As VertexWithLayer)
        If point Is Nothing Then
            Return
        End If

        Dim index = Math.Clamp(point.LayerIndex, 0, m_sessions.Length - 1)

        Dim offset As Vector2 = If(m_random.NextDouble() > 0.5, New Vector2(-1, 1), New Vector2(1, 1))
        offset *= (RandomHelper.NextNorm(100, 400) / 100.0F) * (CSng(12 - point.LayerIndex) / 2.0F)
        offset.Rotate(RandomHelper.NextNorm(-1000, 1000) / 300.0F)

        m_sessions(index).DrawLine(point.Position, point.Position + offset, point.UserColor, 1.0F)
        m_sessions(index).DrawLine(point.Position, point.Position - offset, point.UserColor, 1.0F)
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        If m_disposed Then
            Return
        End If

        m_disposed = True

        For i = 0 To m_sessions.Length - 1
            m_sessions(i)?.Dispose()
        Next

        m_foregroundSession?.Dispose()
    End Sub

End Class
