Imports Microsoft.UI
Imports Windows.UI
''' <summary>
''' Describes a border style.
''' </summary>
Public Class BorderStyle
    ''' <summary>
    ''' Whether the style is enabled.
    ''' </summary>
    Public Property State As Boolean = True
    ''' <summary>
    ''' Border width.
    ''' </summary>
    Public Property Width As Single = 1.0F
    ''' <summary>
    ''' Border colour.
    ''' </summary>
    Public Property Color As Color = Colors.Black
    ''' <summary>
    ''' Creates and initialises an instance from the given parameters.
    ''' </summary>
    Public Sub New(state As Boolean, Optional width As Single = 1.0F, Optional color As Color = Nothing)
        Me.State = state
        Me.Width = width
        Me.Color = If(color = Nothing, Colors.Black, color)
    End Sub
End Class
