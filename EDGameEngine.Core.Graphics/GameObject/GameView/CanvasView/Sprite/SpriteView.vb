Imports Microsoft.Graphics.Canvas
''' <summary>
''' View for a sprite.
''' </summary>
Public Class SpriteView
    Inherits TypedCanvasView(Of ISprite)
    Public Overrides Sub OnDraw(session As CanvasDrawingSession)
        If Target.Image IsNot Nothing Then
            session.DrawImage(Target.Image)
        End If
    End Sub
End Class

