''' <summary>
''' Data for the counter-exhausted event.
''' </summary>
Public Class ExpiredEventArgs
    ''' <summary>
    ''' Which counter was exhausted.
    ''' </summary>
    Public Flag As CounterTypes
    ''' <summary>
    ''' Creates an instance for the given counter type.
    ''' </summary>
    Public Sub New(flag As CounterTypes)
        Me.Flag = flag
    End Sub
End Class
