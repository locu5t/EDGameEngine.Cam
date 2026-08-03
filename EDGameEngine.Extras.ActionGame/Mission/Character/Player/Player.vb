''' <summary>
''' Player character.
''' </summary>
Public Class Player
    Inherits CharacterBase
    Public Sub New()
        'Add basic movement
        AbilityManager.Add(New Jump)
        AbilityManager.Add(New MoveLeft)
        AbilityManager.Add(New MoveRight)
        'Add a basic attack
        AbilityManager.Add(New Attack)
    End Sub
End Class
