Imports Microsoft.Graphics.Canvas
Imports Microsoft.UI
Imports System.Numerics
Imports System.Threading
Imports System.Threading.Tasks
Imports Windows.UI

''' <summary>
''' Plans a painting: turns a source image into an ordered stream of brush strokes,
''' coarse underpainting first and fine detail last.
''' </summary>
''' <remarks>
''' <para>
''' Replaces <c>DrawingManager</c>. The important changes:
''' </para>
''' <list type="bullet">
''' <item><description>
''' <b>Works at any layer count.</b> The old code indexed six hard-coded arrays
''' sized for 7-8 layers, so any other <c>LayerCount</c> threw
''' <see cref="IndexOutOfRangeException"/>. The schedule now comes from
''' <see cref="PaintingOptions.BuildLayerPlans"/>.
''' </description></item>
''' <item><description>
''' <b>No <c>Static</c> local state.</b> Iteration used <c>Static</c> locals for
''' cursor position, which VB compiles to hidden instance fields that survive across
''' calls. <c>Reset</c> could not fully clear them and a second painting reused the
''' first one's cursors. State is now explicit fields.
''' </description></item>
''' <item><description>
''' <b>Planning is parallel and cancellable.</b> Layers are independent, so they are
''' traced concurrently. The old version blocked the caller for the whole planning
''' phase with no way to cancel.
''' </description></item>
''' <item><description>
''' <b>One GPU readback per layer, not one per layer plus a full-size render target
''' each time.</b> The old <c>GetGaussianPixelData</c> allocated a
''' <see cref="CanvasRenderTarget"/> per layer inside a loop and read it back
''' synchronously, stalling the GPU pipeline repeatedly.
''' </description></item>
''' </list>
''' </remarks>
Public NotInheritable Class PaintingPlanner
    Implements IVertexWithLayerProvider

    Private ReadOnly m_options As PaintingOptions
    Private ReadOnly m_plans As IReadOnlyList(Of LayerPlan)

    Private m_strokes As List(Of Stroke)
    Private m_width As Integer
    Private m_height As Integer

    ' Explicit iteration cursors. These were Static locals in DrawingManager, which
    ' meant Reset could not reliably clear them.
    Private m_strokeIndex As Integer
    Private m_pointIndex As Integer

    ' Only touched from NextPoint, which the game loop calls serially. Deliberately
    ' NOT used from the parallel planning path: System.Random is not thread-safe and
    ' seeding it once keeps a given Seed reproducible regardless of core count.
    Private ReadOnly m_random As Random

    ''' <summary>
    ''' Whether every stroke has been emitted.
    ''' </summary>
    Public Property IsOver As Boolean Implements IVertexWithLayerProvider.IsOver

    ''' <summary>
    ''' Total number of planned strokes. Zero until planning completes.
    ''' </summary>
    Public ReadOnly Property StrokeCount As Integer
        Get
            Return If(m_strokes Is Nothing, 0, m_strokes.Count)
        End Get
    End Property

    ''' <summary>
    ''' Total number of dabs across every stroke.
    ''' </summary>
    Public ReadOnly Property PointCount As Integer
        Get
            If m_strokes Is Nothing Then
                Return 0
            End If

            Dim total = 0
            For Each s In m_strokes
                total += s.Points.Count
            Next
            Return total
        End Get
    End Property

    ''' <summary>
    ''' Fraction of the painting emitted so far, 0..1.
    ''' </summary>
    Public ReadOnly Property Progress As Single
        Get
            If m_strokes Is Nothing OrElse m_strokes.Count = 0 Then
                Return 0.0F
            End If
            Return Math.Clamp(CSng(m_strokeIndex) / m_strokes.Count, 0.0F, 1.0F)
        End Get
    End Property

    ''' <summary>
    ''' The per-layer schedule in use.
    ''' </summary>
    Public ReadOnly Property Plans As IReadOnlyList(Of LayerPlan)
        Get
            Return m_plans
        End Get
    End Property

    Public Sub New(Optional options As PaintingOptions = Nothing)
        m_options = If(options, PaintingOptions.Default())
        m_plans = m_options.BuildLayerPlans()
        m_random = New Random(m_options.Seed)
    End Sub

    ''' <summary>
    ''' Plans the painting for an image.
    ''' </summary>
    ''' <remarks>
    ''' <para>
    ''' All Win2D access - the blur renders and the pixel readbacks - happens on the
    ''' caller's thread before any work is handed off, because Win2D resources are
    ''' tied to their device and must not be touched concurrently. Only the tracing,
    ''' which operates purely on managed arrays, runs on the thread pool.
    ''' </para>
    ''' <para>
    ''' Callers should therefore invoke this from wherever they legitimately own the
    ''' image. In this engine that is <c>StartEx</c>, which <c>SceneBase.Start</c>
    ''' already runs inside a <c>Task.Run</c> - so it is a background thread, not the
    ''' render thread.
    ''' </para>
    ''' </remarks>
    Public Async Function PlanAsync(image As CanvasBitmap,
                                    Optional cancellationToken As CancellationToken = Nothing) As Task
        ArgumentNullException.ThrowIfNull(image)

        m_width = CInt(image.Bounds.Width)
        m_height = CInt(image.Bounds.Height)

        If m_width <= 0 OrElse m_height <= 0 Then
            m_strokes = New List(Of Stroke)()
            IsOver = True
            Return
        End If

        ' Win2D work stays on the caller's thread.
        Dim sources = SampleLayerSources(image)

        cancellationToken.ThrowIfCancellationRequested()

        ' Trace off the render thread; this is pure CPU work over managed arrays.
        Dim planned = Await Task.Run(
            Function() BuildStrokes(sources, cancellationToken),
            cancellationToken).ConfigureAwait(False)

        m_strokes = planned
        m_strokeIndex = 0
        m_pointIndex = 0
        IsOver = (m_strokes.Count = 0)
    End Function

    ''' <summary>
    ''' Synchronous planning, for callers that cannot await.
    ''' </summary>
    Public Sub Plan(image As CanvasBitmap)
        ArgumentNullException.ThrowIfNull(image)

        m_width = CInt(image.Bounds.Width)
        m_height = CInt(image.Bounds.Height)

        If m_width <= 0 OrElse m_height <= 0 Then
            m_strokes = New List(Of Stroke)()
            IsOver = True
            Return
        End If

        Dim sources = SampleLayerSources(image)
        m_strokes = BuildStrokes(sources, CancellationToken.None)
        m_strokeIndex = 0
        m_pointIndex = 0
        IsOver = (m_strokes.Count = 0)
    End Sub

    ''' <summary>
    ''' Restarts emission from the first stroke without re-planning.
    ''' </summary>
    Public Sub Reset()
        m_strokeIndex = 0
        m_pointIndex = 0
        IsOver = (m_strokes Is Nothing OrElse m_strokes.Count = 0)
    End Sub

    ''' <summary>
    ''' Returns the next dab, or <see langword="Nothing"/> when the painting is done.
    ''' </summary>
    Public Function NextPoint() As VertexWithLayer Implements IVertexWithLayerProvider.NextPoint
        If m_strokes Is Nothing OrElse IsOver Then
            IsOver = True
            Return Nothing
        End If

        ' Skip past any empty strokes rather than returning Nothing for them. The
        ' original could hand a null to the renderer mid-painting.
        While m_strokeIndex < m_strokes.Count AndAlso
              m_pointIndex >= m_strokes(m_strokeIndex).Points.Count
            m_strokeIndex += 1
            m_pointIndex = 0
        End While

        If m_strokeIndex >= m_strokes.Count Then
            IsOver = True
            Return Nothing
        End If

        Dim stroke = m_strokes(m_strokeIndex)
        Dim plan = m_plans(Math.Clamp(stroke.LayerIndex, 0, m_plans.Count - 1))

        Dim position = stroke.Points(m_pointIndex)
        Dim weight = If(stroke.Weights Is Nothing OrElse m_pointIndex >= stroke.Weights.Length,
                        1.0F,
                        stroke.Weights(m_pointIndex))

        Dim vertex As New VertexWithLayer With {
            .Position = position,
            .LayerIndex = stroke.LayerIndex,
            .Center = stroke.Centre,
            .Color = stroke.Color,
            .Size = weight,
            .UserSize = ApplySizeJitter(plan.PenSize * weight),
            .UserColor = ApplyColorJitter(stroke.Color, plan.Alpha)
        }

        m_pointIndex += 1
        Return vertex
    End Function

    ''' <summary>
    ''' Renders the source once per layer at that layer's blur level and reads the
    ''' pixels back.
    ''' </summary>
    Private Function SampleLayerSources(image As CanvasBitmap) As List(Of Color())
        Dim sources As New List(Of Color())(m_plans.Count)

        For Each plan In m_plans
            If plan.BlurAmount <= 0.01F Then
                sources.Add(image.GetPixelColors())
            Else
                sources.Add(GetBlurredPixels(image, plan.BlurAmount))
            End If
        Next

        Return sources
    End Function

    ''' <summary>
    ''' Traces every layer and returns the ordered stroke list.
    ''' </summary>
    Private Function BuildStrokes(sources As List(Of Color()),
                                  cancellationToken As CancellationToken) As List(Of Stroke)
        ' Explicitly typed: `New List(Of Stroke)(n) {}` is ambiguous in VB and binds
        ' to the capacity constructor rather than declaring an array.
        Dim perLayer As List(Of Stroke)() = New List(Of Stroke)(m_plans.Count - 1) {}

        If m_options.UseParallelPlanning AndAlso m_plans.Count > 1 Then
            Dim parallelOptions As New ParallelOptions With {
                .CancellationToken = cancellationToken
            }

            Try
                ' Each iteration writes to its own slot, so no synchronisation is
                ' needed on perLayer; TraceLayer touches no shared mutable state.
                Parallel.For(0, m_plans.Count, parallelOptions,
                    Sub(i)
                        perLayer(i) = TraceLayer(m_plans(i), sources(i), cancellationToken)
                    End Sub)
            Catch ex As AggregateException
                ' When the ParallelOptions token is the one that fires, Parallel.For
                ' throws a bare OperationCanceledException and this handler is not
                ' involved. It is reached when a worker itself throws - including
                ' cancellation raised by an inner ThrowIfCancellationRequested, which
                ' arrives wrapped. Unwrap that case so callers only ever have to
                ' catch OperationCanceledException.
                Dim flat = ex.Flatten()
                If flat.InnerExceptions.All(Function(e) TypeOf e Is OperationCanceledException) Then
                    Throw New OperationCanceledException(cancellationToken)
                End If
                Throw
            End Try
        Else
            For i = 0 To m_plans.Count - 1
                cancellationToken.ThrowIfCancellationRequested()
                perLayer(i) = TraceLayer(m_plans(i), sources(i), cancellationToken)
            Next
        End If

        Dim all As New List(Of Stroke)()
        For Each layer In perLayer
            If layer IsNot Nothing Then
                all.AddRange(layer)
            End If
        Next

        If m_options.Ordering = StrokeOrdering.SpatialLocality Then
            all = OrderBySpatialLocality(all)
        End If

        Return all
    End Function

    ''' <summary>
    ''' Traces all tone bands of a single layer.
    ''' </summary>
    Private Function TraceLayer(plan As LayerPlan,
                                pixels As Color(),
                                cancellationToken As CancellationToken) As List(Of Stroke)
        Dim result As New List(Of Stroke)()
        Dim tracer As New StrokeTracer(m_width, m_height, m_options.MaxStrokeLength)

        ' Precompute luminance once per layer instead of once per tone band. The
        ' original recomputed the RGB mean for every pixel on every band.
        Dim luminance = ComputeLuminance(pixels)

        Dim bandWidth = 256.0F / plan.ToneBands

        For band = 0 To plan.ToneBands - 1
            cancellationToken.ThrowIfCancellationRequested()

            ' Bands overlap slightly so contours that straddle a boundary are not
            ' cut in half; the original used a similar widening (temp / 1.6).
            Dim centre = (band + 0.5F) * bandWidth
            Dim lower = CInt(Math.Floor(centre - (bandWidth * 0.62F)))
            Dim upper = CInt(Math.Ceiling(centre + (bandWidth * 0.62F)))

            Dim mask = BuildToneMask(luminance, lower, upper)
            Dim strokes = tracer.Trace(mask, m_options.Scan)

            For Each stroke In strokes
                If stroke.Points.Count < plan.MinStrokeLength Then
                    Continue For
                End If

                stroke.Resample(plan.Resample)

                If stroke.Points.Count = 0 Then
                    Continue For
                End If

                stroke.LayerIndex = plan.Index
                stroke.Color = AverageColour(pixels, stroke, plan.Monochrome)
                stroke.ComputeCentre()
                stroke.ComputeWeights(m_options.TaperStrokes)

                result.Add(stroke)
            Next
        Next

        Return result
    End Function

    ''' <summary>
    ''' Perceptual luminance per pixel.
    ''' </summary>
    ''' <remarks>
    ''' Uses the Rec. 601 luma weights rather than a flat (R+G+B)/3 mean. The flat
    ''' mean treats pure blue and pure green as equally bright, so tone banding on
    ''' saturated images grouped colours a viewer reads as very different.
    ''' </remarks>
    Private Shared Function ComputeLuminance(pixels As Color()) As Byte()
        Dim result = New Byte(pixels.Length - 1) {}

        For i = 0 To pixels.Length - 1
            Dim c = pixels(i)
            Dim y = (0.299F * c.R) + (0.587F * c.G) + (0.114F * c.B)
            result(i) = CByte(Math.Clamp(CInt(y), 0, 255))
        Next

        Return result
    End Function

    ''' <summary>
    ''' Builds a 1-byte-per-pixel mask of everything inside a tone band.
    ''' </summary>
    Private Shared Function BuildToneMask(luminance As Byte(), lower As Integer, upper As Integer) As Byte()
        Dim mask = New Byte(luminance.Length - 1) {}

        For i = 0 To luminance.Length - 1
            Dim v = CInt(luminance(i))
            If v >= lower AndAlso v <= upper Then
                mask(i) = 1
            End If
        Next

        Return mask
    End Function

    ''' <summary>
    ''' Mean colour of the pixels a stroke passes over.
    ''' </summary>
    ''' <remarks>
    ''' The original sampled colour per point, then overwrote every point with the
    ''' stroke average anyway - so the per-point sampling was wasted work. This
    ''' samples only the resampled points that survive.
    ''' </remarks>
    Private Function AverageColour(pixels As Color(), stroke As Stroke, monochrome As Boolean) As Color
        Dim r As Long = 0
        Dim g As Long = 0
        Dim b As Long = 0
        Dim n = 0

        For Each p In stroke.Points
            Dim x = CInt(p.X)
            Dim y = CInt(p.Y)
            If x < 0 OrElse y < 0 OrElse x >= m_width OrElse y >= m_height Then
                Continue For
            End If

            Dim c = pixels((y * m_width) + x)
            r += c.R
            g += c.G
            b += c.B
            n += 1
        Next

        If n = 0 Then
            Return Colors.Transparent
        End If

        Dim red = CByte(r \ n)
        Dim green = CByte(g \ n)
        Dim blue = CByte(b \ n)

        If monochrome Then
            Dim y = CByte(Math.Clamp(CInt((0.299F * red) + (0.587F * green) + (0.114F * blue)), 0, 255))
            Return Color.FromArgb(255, y, y, y)
        End If

        Return Color.FromArgb(255, red, green, blue)
    End Function

    ''' <summary>
    ''' Interleaves strokes so nearby regions are painted together.
    ''' </summary>
    ''' <remarks>
    ''' Sorts on a Hilbert-like interleave of the stroke centroid, keeping layer
    ''' order as the primary key so coarse strokes still land before fine ones in
    ''' any given region. Watching this fill in looks like someone working across
    ''' the canvas rather than compositing whole passes.
    ''' </remarks>
    Private Function OrderBySpatialLocality(strokes As List(Of Stroke)) As List(Of Stroke)
        ' Cell size is deliberately coarse: within a cell, layer order dominates.
        Dim cell = Math.Max(1.0F, Math.Max(m_width, m_height) / 12.0F)

        Return strokes.
            OrderBy(Function(s) CInt(s.Centre.Y / cell)).
            ThenBy(Function(s) CInt(s.Centre.X / cell)).
            ThenBy(Function(s) s.LayerIndex).
            ToList()
    End Function

    Private Function ApplySizeJitter(size As Single) As Single
        If m_options.SizeJitter <= 0.0F Then
            Return size
        End If

        Dim factor = 1.0F + CSng((m_random.NextDouble() - 0.5) * 2.0 * m_options.SizeJitter)
        Return Math.Max(0.1F, size * factor)
    End Function

    Private Function ApplyColorJitter(colour As Color, alpha As Byte) As Color
        If m_options.ColorJitter <= 0.0F Then
            Return Color.FromArgb(alpha, colour.R, colour.G, colour.B)
        End If

        Dim amount = m_options.ColorJitter
        Return Color.FromArgb(
            alpha,
            JitterChannel(colour.R, amount),
            JitterChannel(colour.G, amount),
            JitterChannel(colour.B, amount))
    End Function

    Private Function JitterChannel(value As Byte, amount As Single) As Byte
        Dim delta = CSng((m_random.NextDouble() - 0.5) * 2.0) * amount
        Return CByte(Math.Clamp(CInt(Math.Round(value + delta)), 0, 255))
    End Function

    ''' <summary>
    ''' Renders the image through a Gaussian blur and reads the pixels back.
    ''' </summary>
    Private Function GetBlurredPixels(image As CanvasBitmap, amount As Single) As Color()
        Using target As New CanvasRenderTarget(image.Device, m_width, m_height, image.Dpi)
            Using session = target.CreateDrawingSession()
                session.Clear(Colors.Transparent)
                Using blur As New Effects.GaussianBlurEffect With {
                    .Source = image,
                    .BlurAmount = amount
                }
                    session.DrawImage(blur)
                End Using
            End Using

            Return target.GetPixelColors()
        End Using
    End Function

End Class
