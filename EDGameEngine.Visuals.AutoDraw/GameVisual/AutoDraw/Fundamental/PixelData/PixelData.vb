Imports Windows.UI
''' <summary>
''' Pixel data.
''' </summary>
Public Structure PixelData
    ''' <summary>
    ''' Colour array.
    ''' </summary>
    Public Colors() As Color
    ''' <summary>
    ''' Width.
    ''' </summary>
    Public Width As Integer
    ''' <summary>
    ''' Height.
    ''' </summary>
    Public Height As Integer
    ''' <summary>
    ''' Creates and initialises an instance.
    ''' </summary>
    Sub New(col As Color(), w As Integer, h As Integer)
        Colors = col
        Width = w
        Height = h
    End Sub
End Structure
