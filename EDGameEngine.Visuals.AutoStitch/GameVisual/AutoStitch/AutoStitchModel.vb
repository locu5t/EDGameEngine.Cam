Imports EDGameEngine.Core
Imports Microsoft.Graphics.Canvas
''' <summary>
''' Fragment model.
''' </summary>
Public Class AutoStitchModel
    Inherits GameBody
    ''' <summary>
    ''' Fragments.
    ''' </summary>
    ''' <returns></returns>
    Public Property Fragments As New List(Of Fragment)
    ''' <summary>
    ''' Fragment stitcher.
    ''' </summary>
    Public Property Splicer As FragmentSplicer
    Public Sub New(images As CanvasBitmap())
        For Each image In images
            Fragments.Add(New Fragment(image))
        Next
    End Sub
    Public Overrides Sub StartEx()
        Throw New NotImplementedException()
    End Sub

    Public Overrides Sub UpdateEx()
        Throw New NotImplementedException()
    End Sub
End Class
