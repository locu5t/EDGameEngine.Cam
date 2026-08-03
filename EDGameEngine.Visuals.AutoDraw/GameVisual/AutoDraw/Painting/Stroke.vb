Imports System.Numerics
Imports Windows.UI

''' <summary>
''' One brush stroke: an ordered run of canvas positions plus the colour and
''' per-point weight the brush should use along it.
''' </summary>
''' <remarks>
''' <para>
''' A leaner replacement for <c>Line</c>. During tracing a stroke is just positions,
''' which keeps the hot path allocation-free; the heavier
''' <see cref="VertexWithLayer"/> objects are only materialised once, when the
''' finished stroke is handed to the renderer.
''' </para>
''' <para>
''' The old <c>Line</c> allocated a <c>VertexWithLayer</c> per traced pixel - for a
''' 1920x1080 source that is millions of short-lived objects per layer, most of them
''' thrown away by the resampling step immediately afterwards.
''' </para>
''' </remarks>
Public NotInheritable Class Stroke

    ''' <summary>
    ''' Canvas positions along the stroke, in painting order.
    ''' </summary>
    Public ReadOnly Property Points As New List(Of Vector2)()

    ''' <summary>
    ''' Colour of the stroke.
    ''' </summary>
    Public Property Color As Color

    ''' <summary>
    ''' Which pass this stroke belongs to.
    ''' </summary>
    Public Property LayerIndex As Integer

    ''' <summary>
    ''' Centroid of the stroke, used for spatial ordering.
    ''' </summary>
    Public Property Centre As Vector2

    ''' <summary>
    ''' Per-point weight in 0..1, multiplied by the layer's brush size when painting.
    ''' </summary>
    Public Property Weights As Single()

    ''' <summary>
    ''' Number of points in the stroke.
    ''' </summary>
    Public ReadOnly Property Length As Integer
        Get
            Return Points.Count
        End Get
    End Property

    ''' <summary>
    ''' Keeps one point in <paramref name="stride"/>, always retaining the final
    ''' point so the stroke does not end short of where it was traced.
    ''' </summary>
    Public Sub Resample(stride As Integer)
        If stride <= 1 OrElse Points.Count <= 2 Then
            Return
        End If

        Dim kept As New List(Of Vector2)((Points.Count \ stride) + 2)

        Dim i = 0
        While i < Points.Count
            kept.Add(Points(i))
            i += stride
        End While

        ' The original dropped the tail whenever Count-1 was not a multiple of the
        ' stride, so strokes finished slightly before their traced end.
        Dim last = Points(Points.Count - 1)
        If kept.Count = 0 OrElse kept(kept.Count - 1) <> last Then
            kept.Add(last)
        End If

        Points.Clear()
        Points.AddRange(kept)
    End Sub

    ''' <summary>
    ''' Computes the centroid.
    ''' </summary>
    Public Sub ComputeCentre()
        If Points.Count = 0 Then
            Centre = Vector2.Zero
            Return
        End If

        Dim sum = Vector2.Zero
        For Each p In Points
            sum += p
        Next

        Centre = sum / Points.Count
    End Sub

    ''' <summary>
    ''' Assigns per-point weights.
    ''' </summary>
    ''' <param name="taper">
    ''' When <see langword="True"/>, weight follows a smooth curve that is thin at
    ''' both ends and full width in the middle, imitating pressure on a real brush.
    ''' When <see langword="False"/>, every point is full width.
    ''' </param>
    ''' <remarks>
    ''' The original <c>Line.CalcSize</c> computed something similar using
    ''' <c>Log(E + distance) * Log10(10 + Count)</c>, which is unbounded - it grew
    ''' with stroke length and had no defined maximum, making brush size depend on
    ''' how long a contour happened to be. It was also never called: the constructor
    ''' set every point's <c>Size</c> to 1 and nothing changed it. Weights here are
    ''' normalised to 0..1 so brush size is governed solely by the layer plan.
    ''' </remarks>
    Public Sub ComputeWeights(taper As Boolean)
        Dim count = Points.Count
        If count = 0 Then
            Weights = Array.Empty(Of Single)()
            Return
        End If

        Dim result = New Single(count - 1) {}

        If Not taper OrElse count < 4 Then
            For i = 0 To count - 1
                result(i) = 1.0F
            Next
            Weights = result
            Return
        End If

        ' Taper over at most a quarter of the stroke at each end, so long strokes
        ' keep a full-width body rather than being one continuous bulge.
        Dim rampLength = Math.Max(1, Math.Min(count \ 4, 24))

        For i = 0 To count - 1
            Dim fromStart = i
            Dim fromEnd = count - 1 - i
            Dim edge = Math.Min(fromStart, fromEnd)

            If edge >= rampLength Then
                result(i) = 1.0F
            Else
                ' Smoothstep: eases in and out instead of a hard linear ramp.
                Dim t = CSng(edge) / rampLength
                result(i) = 0.25F + (0.75F * (t * t * (3.0F - (2.0F * t))))
            End If
        Next

        Weights = result
    End Sub

End Class
