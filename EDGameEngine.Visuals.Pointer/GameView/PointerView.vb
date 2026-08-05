Imports EDGameEngine.Core
Imports EDGameEngine.Core.Graphics
Imports Microsoft.Graphics.Canvas
Imports Microsoft.UI
Imports Windows.UI
''' <summary>
''' View for the pointer visual.
''' </summary>
Public Class PointerView
    Inherits TypedCanvasView(Of Pointer)
    Public Overrides Sub OnDraw(session As CanvasDrawingSession)
        Static col As Color = Colors.Black
        Dim index As Integer = 1
        For Each position In Target.LocQueue
            col.A = CByte(CInt(255 * (index / Target.LocQueue.Count)))
            session.FillCircle(position, CSng(10 * (index / Target.LocQueue.Count)), col)
            index += 1
        Next
    End Sub
End Class
