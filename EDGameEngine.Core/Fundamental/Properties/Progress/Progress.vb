''' <summary>
''' Progress.
''' </summary>
Public Class Progress
    ''' <summary>
    ''' Progress value.
    ''' </summary>
    Public Property Value As Single = 0.0F
    ''' <summary>
    ''' Progress description.
    ''' </summary>
    Public Property Description As String
    ''' <summary>
    ''' Progress percentage.
    ''' </summary>
    Public ReadOnly Property Percent As String
        Get
            Return $"{Value * 100}%"
        End Get
    End Property
    ''' <summary>
    ''' Creates and initialises an instance.
    ''' </summary>
    Public Sub New(value As Single, description As String)
        Me.Value = value
        Me.Description = description
    End Sub
End Class
