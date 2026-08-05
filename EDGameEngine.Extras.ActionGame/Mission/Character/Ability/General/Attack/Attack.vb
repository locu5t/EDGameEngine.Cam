''' <summary>
''' Basic attack.
''' </summary>
Public Class Attack
    Inherits AbilityBase
    Public Overrides Property Name As String = "Attack"
    Protected Overrides Sub Perform(target As ICharacter)
        Throw New NotImplementedException()
    End Sub
End Class
