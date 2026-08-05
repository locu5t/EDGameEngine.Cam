Imports System.Numerics
Imports EDGameEngine.Core
Imports EDGameEngine.Core.Graphics
Imports Microsoft.Graphics.Canvas
Imports Windows.Graphics.Effects
''' <summary>
''' [Experimental] Ghost-trail effect.
''' </summary>
Public Class GhostEffect
    Inherits CanvasEffectBase
    ''' <summary>
    ''' Gets or sets the opacity of the ghost trail.
    ''' </summary>
    Public Property Opacity As Single = 1.0F
    ''' <summary>
    ''' Gets or sets the offset of the ghost trail.
    ''' </summary>
    Public Property Offset As Vector2 = Vector2.Zero

    Public Overrides Function Effect(source As IGraphicsEffectSource, creator As ICanvasResourceCreator) As IGraphicsEffectSource
        Static LastSource As CanvasBitmap
        Dim rect As Rect = Target.Scene.Rect
        Dim cmdlist = New CanvasCommandList(creator)
        Using ds = cmdlist.CreateDrawingSession
            ds.Clear(Microsoft.UI.Colors.Transparent)
            If LastSource IsNot Nothing Then
                ds.DrawImage(LastSource, Offset, rect, Opacity)
            End If
            ds.DrawImage(CType(source, ICanvasImage))
        End Using
        LastSource = BitmapCacheHelper.CacheImageClip(creator, cmdlist, rect)
        Return cmdlist
    End Function
End Class
