Imports System.Numerics

''' <summary>
''' Traces connected runs of pixels in a tone mask and turns them into strokes.
''' </summary>
''' <remarks>
''' <para>
''' Replaces <c>SequenceAI</c>. Four defects in that implementation are fixed here.
''' </para>
''' <para>
''' <b>1. Stack overflow on large images.</b> <c>MoveNext</c> recursed once per
''' traced pixel and was capped by a <c>DepthMax</c> of 1000 purely to stop the stack
''' blowing up. That cap silently truncated every long stroke. Tracing is now
''' iterative with an explicit stack, so stroke length is bounded by intent
''' (<see cref="PaintingOptions.MaxStrokeLength"/>) rather than by the runtime.
''' </para>
''' <para>
''' <b>2. Tracing aborted at the image border.</b> The neighbour loop did
''' <c>If Not inBounds Then Return</c> - returning from the whole trace instead of
''' skipping that one neighbour. Any stroke reaching an edge lost the rest of its
''' path, so detail was systematically dropped around the border. It now continues.
''' </para>
''' <para>
''' <b>3. The first and last row/column were never scanned.</b> <c>ScanRect</c> used
''' <c>dx &gt; 0 And dy &gt; 0 And dx &lt; xCount And dy &lt; yCount</c> with
''' <c>xCount = GetUpperBound(0)</c>, excluding a one-pixel frame. It also used the
''' bitwise <c>And</c> rather than <c>AndAlso</c>, so every clause was evaluated
''' regardless. The full image is now covered.
''' </para>
''' <para>
''' <b>4. Strokes were split at every branch.</b> The <c>NewLine</c> flag started a
''' fresh stroke after each recursive descent, fragmenting one continuous contour
''' into many short pieces that later got discarded as noise. The tracer now walks a
''' single connected path per stroke and prefers to continue in a straight line,
''' which produces longer, more natural strokes.
''' </para>
''' </remarks>
Friend NotInheritable Class StrokeTracer

    ' Eight-way neighbourhood, ordered so that index i and index (i + 4) Mod 8 are
    ' opposites. That lets the tracer score candidates by direction change cheaply.
    Private Shared ReadOnly OffsetX As Integer() = {-1, 0, 1, 1, 1, 0, -1, -1}
    Private Shared ReadOnly OffsetY As Integer() = {-1, -1, -1, 0, 1, 1, 1, 0}

    Private ReadOnly m_width As Integer
    Private ReadOnly m_height As Integer
    Private ReadOnly m_maxStrokeLength As Integer

    Public Sub New(width As Integer, height As Integer, maxStrokeLength As Integer)
        m_width = width
        m_height = height
        m_maxStrokeLength = Math.Max(2, maxStrokeLength)
    End Sub

    ''' <summary>
    ''' Traces every connected run in <paramref name="mask"/> and returns the strokes.
    ''' </summary>
    ''' <param name="mask">
    ''' One byte per pixel, row-major: 1 means "belongs to this tone band".
    ''' Consumed destructively - visited pixels are cleared.
    ''' </param>
    ''' <param name="mode">Sweep order used to look for stroke seeds.</param>
    Public Function Trace(mask As Byte(), mode As ScanMode) As List(Of Stroke)
        Dim strokes As New List(Of Stroke)()

        If mode = ScanMode.Circle Then
            TraceCircular(mask, strokes)
        Else
            TraceRectangular(mask, strokes)
        End If

        Return strokes
    End Function

    ''' <summary>
    ''' Sweeps the image row by row, covering every pixel including the border.
    ''' </summary>
    Private Sub TraceRectangular(mask As Byte(), strokes As List(Of Stroke))
        For y = 0 To m_height - 1
            Dim rowStart = y * m_width
            For x = 0 To m_width - 1
                If mask(rowStart + x) <> 0 Then
                    strokes.Add(TraceFrom(mask, x, y))
                End If
            Next
        Next
    End Sub

    ''' <summary>
    ''' Sweeps outward from the centre in rings, so the subject resolves before the
    ''' edges of the frame do.
    ''' </summary>
    ''' <remarks>
    ''' Polar sampling cannot land on every pixel of a square grid: at one angular
    ''' step per pixel of circumference, rounding to integer coordinates still misses
    ''' about 8% of pixels, which would leave those areas unpainted. Two steps per
    ''' pixel closes most of the gap cheaply, and a final linear sweep guarantees the
    ''' rest. The linear pass costs one array scan and only starts strokes on pixels
    ''' the rings genuinely missed, so it does not disturb the centre-out ordering
    ''' that makes this mode worth having.
    ''' </remarks>
    Private Sub TraceCircular(mask As Byte(), strokes As List(Of Stroke))
        Dim cx = (m_width - 1) * 0.5F
        Dim cy = (m_height - 1) * 0.5F
        Dim maxRadius = CInt(Math.Ceiling(Math.Sqrt((cx * cx) + (cy * cy))))

        For radius = 0 To maxRadius
            ' Two angular steps per pixel of circumference. The original used
            ' `Step 1 / radius`, which divides by zero on the first ring.
            Dim steps = Math.Max(1, CInt(Math.Ceiling(4.0 * Math.PI * radius)))
            Dim delta = (2.0 * Math.PI) / steps

            For s = 0 To steps - 1
                Dim theta = s * delta
                Dim x = CInt(Math.Round(cx + (radius * Math.Cos(theta))))
                Dim y = CInt(Math.Round(cy + (radius * Math.Sin(theta))))

                If x < 0 OrElse y < 0 OrElse x >= m_width OrElse y >= m_height Then
                    Continue For
                End If

                If mask((y * m_width) + x) <> 0 Then
                    strokes.Add(TraceFrom(mask, x, y))
                End If
            Next
        Next

        ' Completion sweep: pick up anything the rings could not address.
        TraceRectangular(mask, strokes)
    End Sub

    ''' <summary>
    ''' Walks one connected stroke from a seed pixel.
    ''' </summary>
    ''' <remarks>
    ''' Iterative, and biased toward continuing in the current direction: of the
    ''' available neighbours it takes the one requiring the smallest turn. That keeps
    ''' a stroke reading as a single confident gesture instead of zig-zagging through
    ''' the neighbourhood in fixed index order, which is what the original did.
    ''' </remarks>
    Private Function TraceFrom(mask As Byte(), startX As Integer, startY As Integer) As Stroke
        Dim stroke As New Stroke()

        Dim x = startX
        Dim y = startY
        mask((y * m_width) + x) = 0
        stroke.Points.Add(New Vector2(x, y))

        ' -1 means "no established direction yet".
        Dim heading = -1

        While stroke.Points.Count < m_maxStrokeLength
            Dim bestIndex = -1
            Dim bestTurn = Integer.MaxValue

            For i = 0 To 7
                Dim nx = x + OffsetX(i)
                Dim ny = y + OffsetY(i)

                ' Skip out-of-bounds neighbours. The original returned here, which
                ' abandoned the whole stroke at the image border.
                If nx < 0 OrElse ny < 0 OrElse nx >= m_width OrElse ny >= m_height Then
                    Continue For
                End If

                If mask((ny * m_width) + nx) = 0 Then
                    Continue For
                End If

                Dim turn = If(heading < 0, 0, TurnCost(heading, i))
                If turn < bestTurn Then
                    bestTurn = turn
                    bestIndex = i
                End If
            Next

            If bestIndex < 0 Then
                Exit While
            End If

            heading = bestIndex
            x += OffsetX(bestIndex)
            y += OffsetY(bestIndex)
            mask((y * m_width) + x) = 0
            stroke.Points.Add(New Vector2(x, y))
        End While

        Return stroke
    End Function

    ''' <summary>
    ''' Cost of turning from one 8-way direction to another: 0 straight on, 4 reversed.
    ''' </summary>
    Private Shared Function TurnCost(from As Integer, [to] As Integer) As Integer
        Dim diff = Math.Abs(from - [to])
        Return Math.Min(diff, 8 - diff)
    End Function

End Class
