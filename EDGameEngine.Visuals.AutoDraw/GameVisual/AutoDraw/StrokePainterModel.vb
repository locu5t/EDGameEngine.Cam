Imports EDGameEngine.Core
Imports EDGameEngine.Visuals.AutoDraw
Imports Microsoft.Graphics.Canvas
Imports System.Collections.Concurrent
Imports System.Threading

''' <summary>
''' Paints a source image onto the canvas as a sequence of brush strokes, working
''' from a coarse underpainting to fine detail.
''' </summary>
''' <remarks>
''' <para>
''' Planning now happens on a background thread. The original called
''' <c>DrawingManager.InitFromImage</c> synchronously from <c>StartEx</c>, which runs
''' on the game loop - tracing a multi-megapixel image there froze the app for
''' several seconds before the first stroke appeared. The model reports
''' <see cref="IsPlanning"/> while that work is in flight so a view can show progress.
''' </para>
''' <para>
''' The per-frame stroke budget also adapts: it grows while the painting is
''' progressing so the image resolves at a steady visual rate rather than crawling
''' through the fine layers, where strokes are short and numerous.
''' </para>
''' </remarks>
Public Class StrokePainterModel
    Inherits GameBody
    Implements IAutoDrawModel, IDisposable

    Private m_planner As PaintingPlanner
    Private m_cancellation As CancellationTokenSource
    Private m_planningError As Exception
    Private m_disposed As Boolean

    ''' <summary>
    ''' Source image to reproduce.
    ''' </summary>
    Public Property Image As CanvasBitmap Implements IAutoDrawModel.Image

    ''' <summary>
    ''' Size of the source image.
    ''' </summary>
    Public Property ImageSize As Size Implements IAutoDrawModel.ImageSize

    ''' <summary>
    ''' Dabs queued for the renderer to consume this frame.
    ''' </summary>
    Public Property CurrentPoints As New ConcurrentQueue(Of VertexWithLayer) Implements IAutoDrawModel.CurrentPoints

    ''' <summary>
    ''' Dabs emitted per frame. Ramps up to <see cref="PointsCountMaxPerFrame"/>.
    ''' </summary>
    Public Property PointsCountPerFrame As Integer = 300 Implements IAutoDrawModel.PointsCountPerFrame

    ''' <summary>
    ''' Upper bound on dabs emitted per frame.
    ''' </summary>
    Public Property PointsCountMaxPerFrame As Integer = 2000 Implements IAutoDrawModel.PointsCountMaxPerFrame

    ''' <summary>
    ''' Number of passes. Kept in sync with <see cref="Options"/>.
    ''' </summary>
    Public Property LayerCount As Integer Implements IAutoDrawModel.LayerCount
        Get
            Return Options.LayerCount
        End Get
        Set(value As Integer)
            Options.LayerCount = value
        End Set
    End Property

    ''' <summary>
    ''' Supplies the dabs. Null until planning completes.
    ''' </summary>
    Public Property VertexWithLayerProvider As IVertexWithLayerProvider Implements IAutoDrawModel.VertexWithLayerProvider

    ''' <summary>
    ''' Painter settings. Assign before the model starts.
    ''' </summary>
    Public Property Options As PaintingOptions = PaintingOptions.Default()

    ''' <summary>
    ''' <see langword="True"/> while strokes are being planned in the background.
    ''' </summary>
    Public ReadOnly Property IsPlanning As Boolean
        Get
            Return m_planner IsNot Nothing AndAlso
                   VertexWithLayerProvider Is Nothing AndAlso
                   m_planningError Is Nothing
        End Get
    End Property

    ''' <summary>
    ''' Fraction of the painting completed, 0..1.
    ''' </summary>
    Public ReadOnly Property Progress As Single
        Get
            Return If(m_planner Is Nothing, 0.0F, m_planner.Progress)
        End Get
    End Property

    ''' <summary>
    ''' Raised on the planning thread once strokes are ready.
    ''' </summary>
    Public Event PlanningCompleted As EventHandler

    ''' <summary>
    ''' Raised on the planning thread if planning failed. The painting stays blank.
    ''' </summary>
    Public Event PlanningFailed As EventHandler(Of UnhandledExceptionEventArgs)

    ''' <summary>
    ''' The exception that caused planning to fail, or <see langword="Nothing"/>.
    ''' </summary>
    Public ReadOnly Property PlanningError As Exception
        Get
            Return m_planningError
        End Get
    End Property

    Public Overrides Sub StartEx()
        If Image Is Nothing Then
            Throw New InvalidOperationException(
                $"{NameOf(Image)} must be set before the model is started.")
        End If

        Rect = New Rect(0, 0, Image.Bounds.Width, Image.Bounds.Height)
        ImageSize = New Size(Image.Bounds.Width, Image.Bounds.Height)

        m_cancellation = New CancellationTokenSource()
        m_planner = New PaintingPlanner(Options)

        BeginPlanning(m_planner, Image, m_cancellation.Token)
    End Sub

    Public Overrides Sub UpdateEx()
        UpdateDrawings()
    End Sub

    ''' <summary>
    ''' Kicks off planning without blocking the game loop.
    ''' </summary>
    ''' <remarks>
    ''' <para>
    ''' This is an <c>Async Sub</c>, so nothing can await it and any exception that
    ''' escapes is raised on the thread pool and terminates the process. Every
    ''' failure mode is therefore caught here and surfaced through
    ''' <see cref="PlanningFailed"/> instead: a malformed image should leave a blank
    ''' canvas, not take the app down.
    ''' </para>
    ''' <para>
    ''' <see cref="PlanningCompleted"/> and <see cref="PlanningFailed"/> are raised
    ''' on a background thread. Handlers that touch XAML must marshal to the UI
    ''' thread themselves.
    ''' </para>
    ''' </remarks>
    Private Async Sub BeginPlanning(planner As PaintingPlanner,
                                    source As CanvasBitmap,
                                    token As CancellationToken)
        Try
            Await planner.PlanAsync(source, token).ConfigureAwait(False)

            If token.IsCancellationRequested Then
                Return
            End If

            ' Publish with a release barrier. The game loop reads this field on a
            ' different thread; without the barrier it could observe a non-null
            ' planner whose stroke list is not yet visible to that core.
            Thread.MemoryBarrier()
            VertexWithLayerProvider = planner

            RaiseEvent PlanningCompleted(Me, EventArgs.Empty)
        Catch ex As OperationCanceledException
            ' The model was disposed while planning; nothing to do.
        Catch ex As Exception
            ' Planning runs detached from the game loop. Without this the process
            ' dies on any tracing or device-loss failure.
            m_planningError = ex
            Debug.WriteLine($"[{NameOf(StrokePainterModel)}] planning failed: {ex}")
            RaiseEvent PlanningFailed(Me, New UnhandledExceptionEventArgs(ex, False))
        End Try
    End Sub

    ''' <summary>
    ''' Tops up the dab queue for the current frame.
    ''' </summary>
    Private Sub UpdateDrawings()
        Dim provider = VertexWithLayerProvider
        If provider Is Nothing OrElse provider.IsOver Then
            Return
        End If

        ' Wait for the renderer to drain the previous batch so the queue cannot grow
        ' without bound if drawing falls behind planning.
        If Not CurrentPoints.IsEmpty Then
            Return
        End If

        For i = 1 To PointsCountPerFrame
            Dim point = provider.NextPoint()
            If point Is Nothing Then
                Exit For
            End If
            CurrentPoints.Enqueue(point)
        Next

        ' Accelerate as the painting proceeds: later layers use small brushes, so a
        ' fixed budget makes the fine passes feel like they have stalled. The
        ' original incremented by exactly 1 per frame and capped at 300.
        If PointsCountPerFrame < PointsCountMaxPerFrame Then
            PointsCountPerFrame = Math.Min(
                PointsCountMaxPerFrame,
                PointsCountPerFrame + Math.Max(1, PointsCountPerFrame \ 32))
        End If
    End Sub

    ''' <summary>
    ''' Restarts the painting from the first stroke without re-planning.
    ''' </summary>
    Public Sub Restart()
        CurrentPoints.Clear()
        m_planner?.Reset()
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        If m_disposed Then
            Return
        End If

        m_disposed = True
        m_cancellation?.Cancel()
        m_cancellation?.Dispose()
        m_cancellation = Nothing
    End Sub

End Class
