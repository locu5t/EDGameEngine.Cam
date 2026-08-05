Imports Microsoft.UI
Imports Windows.UI
''' <summary>
''' Describes a fill style.
''' </summary>
Public Class FillStyle
    ''' <summary>
    ''' Whether the style is enabled.
    ''' </summary>
    Public Property State As Boolean = True
    ''' <summary>
    ''' Fill colour.
    ''' </summary>
    Public Property Color As Color = Colors.Black
    ''' <summary>
    ''' Creates and initialises an instance from the given parameters.
    ''' </summary>
    Public Sub New(state As Boolean, Optional color As Color = Nothing)
        Me.State = state
        Me.Color = If(color = Nothing, Colors.Black, color)
    End Sub
End Class
