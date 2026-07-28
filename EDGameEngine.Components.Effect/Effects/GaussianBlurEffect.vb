Imports System.Numerics
Imports EDGameEngine.Core
Imports EDGameEngine.Core.Graphics
Imports Microsoft.Graphics.Canvas
Imports Windows.Graphics.Effects
''' <summary>
''' Gaussian blur effect.
''' </summary>
Public Class GaussianBlurEffect
    Inherits CanvasEffectBase
    ''' <summary>
    ''' Blur radius.
    ''' </summary>
    Public Property BlurAmount As Integer = 3
    ''' <summary>
    ''' Whether the source image is drawn as well.
    ''' </summary>
    Public Property IsDrawRaw As Boolean = False
    ''' <summary>
    ''' Offset.
    ''' </summary>
    Public Property Offset As Vector2 = Vector2.Zero
    Public Overrides Function Effect(source As IGraphicsEffectSource, creator As ICanvasResourceCreator) As IGraphicsEffectSource
        Dim cmdList = New CanvasCommandList(creator)
        Using ds = cmdList.CreateDrawingSession
            Using blur = New Effects.GaussianBlurEffect With {.Source = source, .BlurAmount = BlurAmount}
                ds.Clear(Microsoft.UI.Colors.Transparent)
                ds.DrawImage(blur, Offset)
                If IsDrawRaw Then
                    ds.DrawImage(CType(source, ICanvasImage))
                End If
            End Using
        End Using
        Return cmdList
    End Function
End Class
