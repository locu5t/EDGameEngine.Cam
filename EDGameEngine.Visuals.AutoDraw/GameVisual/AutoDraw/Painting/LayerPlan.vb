''' <summary>
''' The settings for one pass of the painter, derived from <see cref="PaintingOptions"/>.
''' </summary>
''' <remarks>
''' Replaces the six parallel arrays that <c>DrawingManager.InitFromImage</c> indexed
''' in lockstep. Grouping the values into one immutable record removes the class of
''' bug where the arrays had different lengths - the original had eight brush sizes
''' but only seven of everything else.
''' </remarks>
Public NotInheritable Class LayerPlan

    ''' <summary>
    ''' Zero-based pass index; 0 is the coarsest underpainting.
    ''' </summary>
    Public ReadOnly Property Index As Integer

    ''' <summary>
    ''' Brush radius for this pass, in pixels.
    ''' </summary>
    Public ReadOnly Property PenSize As Single

    ''' <summary>
    ''' Stroke alpha for this pass.
    ''' </summary>
    Public ReadOnly Property Alpha As Byte

    ''' <summary>
    ''' Gaussian blur applied to the source before tracing this pass.
    ''' </summary>
    Public ReadOnly Property BlurAmount As Single

    ''' <summary>
    ''' How many tone bands the image is split into for this pass.
    ''' </summary>
    Public ReadOnly Property ToneBands As Integer

    ''' <summary>
    ''' Strokes with fewer points than this are discarded as noise.
    ''' </summary>
    Public ReadOnly Property MinStrokeLength As Integer

    ''' <summary>
    ''' Keep one point in N when resampling a traced stroke.
    ''' </summary>
    Public ReadOnly Property Resample As Integer

    ''' <summary>
    ''' Whether this pass paints in greyscale.
    ''' </summary>
    Public ReadOnly Property Monochrome As Boolean

    Public Sub New(index As Integer,
                   penSize As Single,
                   alpha As Byte,
                   blurAmount As Single,
                   toneBands As Integer,
                   minStrokeLength As Integer,
                   resample As Integer,
                   monochrome As Boolean)
        Me.Index = index
        Me.PenSize = penSize
        Me.Alpha = alpha
        Me.BlurAmount = blurAmount
        Me.ToneBands = Math.Max(1, toneBands)
        Me.MinStrokeLength = Math.Max(0, minStrokeLength)
        Me.Resample = Math.Max(1, resample)
        Me.Monochrome = monochrome
    End Sub

    Public Overrides Function ToString() As String
        Return $"Layer {Index}: pen={PenSize:F1} alpha={Alpha} blur={BlurAmount:F1} " &
               $"bands={ToneBands} minLen={MinStrokeLength} resample={Resample}"
    End Function

End Class
