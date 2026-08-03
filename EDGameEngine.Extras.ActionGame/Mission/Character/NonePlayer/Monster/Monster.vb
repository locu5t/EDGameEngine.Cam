''' <summary>
''' Monster.
''' </summary>
Public Class Monster
    Inherits NPC
    Public Overrides Property Camp As Camp = Camp.Enemy

    Public Sub New()
        'Add basic movement
        AbilityManager.Add(New Jump)
        AbilityManager.Add(New MoveLeft)
        AbilityManager.Add(New MoveRight)
        'Add a basic attack
        AbilityManager.Add(New Attack)
    End Sub

End Class
