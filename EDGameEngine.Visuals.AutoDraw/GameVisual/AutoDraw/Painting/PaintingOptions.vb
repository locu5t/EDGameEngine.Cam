''' <summary>
''' Tunable settings for the automatic painter.
''' </summary>
''' <remarks>
''' <para>
''' This replaces the hard-coded parallel arrays that used to live inside
''' <c>DrawingManager.InitFromImage</c>:
''' </para>
''' <code>
''' Dim sizes  As Single()  = {38, 22, 14, 8, 5.0, 2.8, 1.6, 1}   ' 8 entries
''' Dim alphas As Byte()    = {90, 120, 140, 155, 165, 170, 175}  ' 7 entries
''' ...
''' </code>
''' <para>
''' Those arrays hard-wired the painter to exactly eight layers. Any other
''' <c>LayerCount</c> - and <c>AutoDrawByClusteringModel</c> already used 13 - walked
''' off the end of the seven-element arrays and threw
''' <see cref="IndexOutOfRangeException"/>. The schedule is now computed for whatever
''' layer count is requested, so the painter works at any level of detail.
''' </para>
''' </remarks>
Public NotInheritable Class PaintingOptions

    ''' <summary>
    ''' Number of passes, from the coarsest underpainting to the finest detail.
    ''' </summary>
    Public Property LayerCount As Integer = 8

    ''' <summary>
    ''' Brush radius of the first (coarsest) pass, in pixels.
    ''' </summary>
    Public Property CoarsePenSize As Single = 38.0F

    ''' <summary>
    ''' Brush radius of the final (finest) pass, in pixels.
    ''' </summary>
    Public Property FinePenSize As Single = 1.0F

    ''' <summary>
    ''' Alpha of the first pass. Low values let later passes build up tone.
    ''' </summary>
    Public Property CoarseAlpha As Byte = 90

    ''' <summary>
    ''' Alpha of the final pass.
    ''' </summary>
    Public Property FineAlpha As Byte = 255

    ''' <summary>
    ''' Gaussian blur applied to the source before tracing the first pass.
    ''' Blurring suppresses detail so early strokes describe broad shapes.
    ''' </summary>
    Public Property CoarseBlur As Single = 4.0F

    ''' <summary>
    ''' Number of tone bands the first pass is split into.
    ''' </summary>
    Public Property CoarseToneBands As Integer = 3

    ''' <summary>
    ''' Number of tone bands the final pass is split into.
    ''' </summary>
    Public Property FineToneBands As Integer = 9

    ''' <summary>
    ''' Strokes shorter than this (in points) are discarded as noise on the first pass.
    ''' </summary>
    Public Property CoarseMinStrokeLength As Integer = 10

    ''' <summary>
    ''' Strokes shorter than this are discarded on the final pass.
    ''' </summary>
    Public Property FineMinStrokeLength As Integer = 2

    ''' <summary>
    ''' Stroke resampling stride on the first pass: keep one point in N.
    ''' Larger values mean fewer, more widely spaced dabs.
    ''' </summary>
    Public Property CoarseResample As Integer = 40

    ''' <summary>
    ''' Stroke resampling stride on the final pass.
    ''' </summary>
    Public Property FineResample As Integer = 10

    ''' <summary>
    ''' Longest stroke the tracer will follow before breaking it, in points.
    ''' Caps worst-case work on images with large flat regions.
    ''' </summary>
    Public Property MaxStrokeLength As Integer = 4096

    ''' <summary>
    ''' When <see langword="True"/>, the coarsest pass is painted in greyscale so the
    ''' underpainting reads as tone and later passes supply the colour.
    ''' </summary>
    Public Property MonochromeUnderpainting As Boolean = True

    ''' <summary>
    ''' Taper each stroke so it is thin at the ends and full width in the middle,
    ''' the way a loaded brush behaves. The original code had a
    ''' <c>Line.CalcSize</c> that did this but never called it, so every dab was
    ''' rendered at a uniform size.
    ''' </summary>
    Public Property TaperStrokes As Boolean = True

    ''' <summary>
    ''' Per-dab random variation in radius, as a fraction of the brush size.
    ''' A little irregularity reads as handmade rather than mechanical.
    ''' </summary>
    Public Property SizeJitter As Single = 0.18F

    ''' <summary>
    ''' Per-dab random variation in hue, in 0-255 channel units.
    ''' </summary>
    Public Property ColorJitter As Single = 6.0F

    ''' <summary>
    ''' Seed for all jitter. A fixed seed makes a run reproducible, which matters
    ''' for regression tests and for comparing option changes side by side.
    ''' </summary>
    Public Property Seed As Integer = 20260803

    ''' <summary>
    ''' Order strokes by spatial locality rather than by layer, so the painting fills
    ''' in like a hand moving across the canvas instead of completing one full pass
    ''' at a time.
    ''' </summary>
    Public Property Ordering As StrokeOrdering = StrokeOrdering.LayerByLayer

    ''' <summary>
    ''' How the tracer sweeps the image looking for unpainted pixels.
    ''' </summary>
    ''' <remarks>
    ''' Named <c>Scan</c> rather than <c>ScanMode</c> on purpose. A property whose
    ''' name matches its type shadows that type inside the class, so
    ''' <c>Property ScanMode As ScanMode = ScanMode.Rect</c> resolves the initialiser
    ''' against the property rather than the enum and fails to compile.
    ''' </remarks>
    Public Property Scan As ScanMode = ScanMode.Rect

    ''' <summary>
    ''' Build the layers in parallel. Tracing is CPU-bound and each layer is
    ''' independent, so this scales close to linearly with core count.
    ''' </summary>
    Public Property UseParallelPlanning As Boolean = True

    ''' <summary>
    ''' Returns the default settings.
    ''' </summary>
    Public Shared Function [Default]() As PaintingOptions
        Return New PaintingOptions()
    End Function

    ''' <summary>
    ''' Returns settings tuned for speed over fidelity: fewer layers, coarser strokes.
    ''' </summary>
    Public Shared Function Draft() As PaintingOptions
        Return New PaintingOptions With {
            .LayerCount = 5,
            .CoarseResample = 48,
            .FineResample = 16,
            .FineToneBands = 6
        }
    End Function

    ''' <summary>
    ''' Returns settings tuned for fidelity over speed.
    ''' </summary>
    Public Shared Function Detailed() As PaintingOptions
        Return New PaintingOptions With {
            .LayerCount = 11,
            .CoarseResample = 32,
            .FineResample = 4,
            .FineToneBands = 12,
            .FineMinStrokeLength = 1
        }
    End Function

    ''' <summary>
    ''' Builds the per-layer schedule for the configured layer count.
    ''' </summary>
    ''' <remarks>
    ''' Brush size falls geometrically because apparent stroke weight is perceived
    ''' multiplicatively; everything else moves linearly. The last layer is always
    ''' pinned to the exact fine values so the final pass lands on the source image
    ''' rather than near it.
    ''' </remarks>
    Public Function BuildLayerPlans() As IReadOnlyList(Of LayerPlan)
        Dim count = Math.Max(1, LayerCount)
        Dim plans As New List(Of LayerPlan)(count)

        For i = 0 To count - 1
            ' t runs 0 (coarsest) -> 1 (finest). With a single layer, paint the
            ' detail pass rather than the underpainting.
            Dim t As Single = If(count = 1, 1.0F, CSng(i) / CSng(count - 1))
            Dim isLast = (i = count - 1)

            Dim penSize As Single
            If isLast Then
                penSize = FinePenSize
            Else
                ' Geometric interpolation: size = coarse * (fine/coarse)^t
                Dim ratio As Double = Math.Max(0.0001R, CDbl(FinePenSize) / Math.Max(0.0001R, CDbl(CoarsePenSize)))
                penSize = CSng(CDbl(CoarsePenSize) * Math.Pow(ratio, CDbl(t)))
            End If

            plans.Add(New LayerPlan(
                index:=i,
                penSize:=penSize,
                alpha:=If(isLast, FineAlpha, LerpByte(CoarseAlpha, FineAlpha, t)),
                blurAmount:=If(isLast, 0.0F, CoarseBlur * (1.0F - t)),
                toneBands:=If(isLast, FineToneBands, LerpInt(CoarseToneBands, FineToneBands, t)),
                minStrokeLength:=If(isLast, FineMinStrokeLength, LerpInt(CoarseMinStrokeLength, FineMinStrokeLength, t)),
                resample:=Math.Max(1, If(isLast, FineResample, LerpInt(CoarseResample, FineResample, t))),
                monochrome:=(i = 0 AndAlso MonochromeUnderpainting)))
        Next

        Return plans
    End Function

    Private Shared Function LerpInt(from As Integer, [to] As Integer, t As Single) As Integer
        Return CInt(Math.Round(from + (([to] - from) * CDbl(t))))
    End Function

    Private Shared Function LerpByte(from As Byte, [to] As Byte, t As Single) As Byte
        Dim v = CInt(Math.Round(CInt(from) + ((CInt([to]) - CInt(from)) * CDbl(t))))
        Return CByte(Math.Clamp(v, 0, 255))
    End Function

End Class

''' <summary>
''' How finished strokes are ordered when they are streamed to the canvas.
''' </summary>
Public Enum StrokeOrdering
    ''' <summary>
    ''' Complete each layer before starting the next: a classic coarse-to-fine
    ''' underpainting.
    ''' </summary>
    LayerByLayer = 0

    ''' <summary>
    ''' Interleave layers by spatial locality, so regions of the canvas resolve
    ''' together rather than the whole image resolving one pass at a time.
    ''' </summary>
    SpatialLocality = 1
End Enum
