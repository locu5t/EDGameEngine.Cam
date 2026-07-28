''' <summary>
''' Resource identifier.
''' </summary>
Public Class ResourceId
    ''' <summary>
    ''' Value.
    ''' </summary>
    Public Value As Integer

    Public Shared Function Create(value As Integer) As ResourceId
        Return New ResourceId With {.Value = value}
    End Function

End Class
