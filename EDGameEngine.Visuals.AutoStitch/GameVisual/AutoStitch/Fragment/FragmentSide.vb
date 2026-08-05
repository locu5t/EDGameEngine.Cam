Imports Windows.UI
''' <summary>
''' Fragment side.
''' </summary>
Public Class FragmentSide
    ''' <summary>
    ''' Colour.
    ''' </summary>
    Public Property Colors As Color()
    ''' <summary>
    ''' Threshold.
    ''' </summary>
    Public Property Threshold As Integer()
    ''' <summary>
    ''' Edge length.
    ''' </summary>
    Public Property Length As Integer
    ''' <summary>
    ''' Whether the side is blank.
    ''' </summary>
    Public Property IsBlank As Boolean
    ''' <summary>
    ''' Creates a fragment side of the given length.
    ''' </summary>
    Public Sub New(len As Integer)
        ReDim Colors(len - 1)
        ReDim Threshold(len - 1)
        Length = len
        IsBlank = True
    End Sub
End Class
