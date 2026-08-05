''' <summary>
''' Tracks the remaining uses of a stat, item or skill.
''' </summary>
Public Class RemainingCounter
    ''' <summary>
    ''' Raised when the counter is exhausted.
    ''' </summary>
    Public Event Expired(sender As Object, e As ExpiredEventArgs)
    ''' <summary>
    ''' Remaining uses; invalid means unlimited.
    ''' </summary>
    Public Quantity As AvaliableValue(Of Integer)
    ''' <summary>
    ''' Remaining time; invalid means permanent.
    ''' </summary>
    Public Time As AvaliableValue(Of TimeSpan)
    ''' <summary>
    ''' Returns whether the counter is still usable.
    ''' </summary>
    Public ReadOnly Property Availiable As Boolean
        Get
            Return (Not Quantity.Enabled OrElse Quantity.Value > 0) AndAlso
                   (Not Time.Enabled OrElse Time.Value.TotalMilliseconds > 0)
        End Get
    End Property
    ''' <summary>
    ''' Changes the count.
    ''' </summary>
    Public Sub Change(type As CounterTypes, count As Integer)
        If type = CounterTypes.Count Then
            If Quantity.Enabled Then
                Quantity.Value += count
                If Quantity.Value <= 0 Then
                    RaiseEvent Expired(Me, New ExpiredEventArgs(CounterTypes.Count))
                End If
            End If
        ElseIf type = CounterTypes.Time Then
            If Time.Enabled Then
                Time.Value = TimeSpan.FromMilliseconds(Time.Value.TotalMilliseconds + count)
                If Time.Value.TotalMilliseconds <= 0 Then
                    RaiseEvent Expired(Me, New ExpiredEventArgs(CounterTypes.Time))
                End If
            End If
        End If
    End Sub
End Class
