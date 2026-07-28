Imports Microsoft.Graphics.Canvas
Imports Microsoft.Graphics.Canvas.Text
''' <summary>
''' View for text.
''' </summary>
Public Class TextView
    Inherits TypedCanvasView(Of IVisualText)
    ''' <summary>
    ''' Text layout.
    ''' </summary>
    Public Property Format As CanvasTextFormat = TextFormatHelper.Center

    Public Overrides Sub OnDraw(session As CanvasDrawingSession)
        session.DrawText(Target.Text, Target.Offset, Target.Color, Format)
    End Sub
End Class
