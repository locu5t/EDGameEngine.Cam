Imports EDGameEngine.Core
Imports EDGameEngine.Core.Graphics
Imports Microsoft.Graphics.Canvas
Imports Windows.Graphics.Effects
Imports Windows.UI
''' <summary>
''' Ripple effect.
''' </summary>
Public Class RippleEffect
    Inherits CanvasEffectBase
    Public Property Buffer1 As Integer()
    Public Property Buffer2 As Integer()
    Public Property Width As Integer
    Public Property Height As Integer
    Public Sub New(width As Integer, height As Integer)
        Me.Width = width
        Me.Height = height
        ReDim Buffer1(width * height - 1)
        ReDim Buffer2(width * height - 1)
    End Sub
    Public Overrides Function Effect(source As IGraphicsEffectSource, creator As ICanvasResourceCreator) As IGraphicsEffectSource
        DropSton(Rnd.Next(Width), Rnd.Next(Height))
        RippleSpread()
        Dim srcData() As Color = BitmapCacheHelper.CacheImageClip(creator, CType(source, ICanvasImage), New Rect(0, 0, Width, Height)).GetPixelColors
        Dim desData() As Color = CType(srcData.Clone, Color())
        Dim xOffset, yOffset As Integer
        Dim k As Integer = Width
        For i = 1 To Height - 2
            For j = 0 To Width - 1
                xOffset = Buffer1(k - 1) - Buffer1(k + 1) 'x offset
                yOffset = Buffer1(k - Width) - Buffer1(k + Width) 'y offset
                If (xOffset = 0 AndAlso yOffset = 0) OrElse i + yOffset <= 0 OrElse i + yOffset >= Height OrElse j + xOffset <= 0 OrElse j + xOffset >= Width Then
                    k += 1 'Bounds check
                    Continue For
                End If
                Dim pos1, pos2 As Integer
                pos1 = (i + yOffset) * Width + j + xOffset
                pos2 = i * Width + j
                desData(pos2) = srcData(pos1) 're-render using the offsets
                k += 1
            Next
        Next
        Return CanvasBitmap.CreateFromColors(creator, desData, Width, Height)
    End Function
    ''' <summary>
    ''' Drops a wave source.
    ''' </summary>
    Public Sub DropSton(x As Integer, y As Integer, Optional SouSize As Integer = 6, Optional SouWeight As Integer = 64)
        If x + SouSize > Width OrElse y + SouSize > Height Or x - SouSize < 0 Or y - SouSize < 0 Then Return
        For posx = x - SouSize To x + SouSize
            For posy = y - SouSize To y + SouSize
                If ((posx - x) * (posx - x) + (posy - y) * (posy - y) < SouSize * SouSize) Then
                    Buffer1(Width * posy + posx) = -SouWeight 'Seed a wave source: prime the buffer across the source's diameter so a ripple propagates outward
                End If
            Next
        Next
    End Sub
    ''' <summary>
    ''' Propagates the wave sources.
    ''' </summary>
    Public Sub RippleSpread()
        For i = Width To Width * Height - Width - 1
            Buffer2(i) = ((Buffer1(i - 1) + Buffer1(i + 1) + Buffer1(i - Width) + Buffer1(i + Width)) >> 1) - Buffer2(i)
            Buffer2(i) -= Buffer2(i) >> 4 'Damp the amplitude
        Next
        Dim tmp As Integer() = Buffer1 'Swap buffer 1 and buffer 2 so the wave keeps propagating
        Buffer1 = Buffer2
        Buffer2 = tmp
    End Sub
End Class
