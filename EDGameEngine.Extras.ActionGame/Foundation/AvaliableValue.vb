''' <summary>
''' A value that can be marked valid or invalid.
''' </summary>
Public Structure AvaliableValue(Of T)
    ''' <summary>
    ''' Value.
    ''' </summary>
    Public Property Value As T
    ''' <summary>
    ''' Whether the value is valid.
    ''' </summary>
    Public Property Enabled As Boolean
End Structure
