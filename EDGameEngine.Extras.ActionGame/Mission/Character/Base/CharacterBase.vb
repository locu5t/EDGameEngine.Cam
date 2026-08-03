Imports System.Numerics
''' <summary>
''' Base class for game characters.
''' </summary>
Public Class CharacterBase
    Implements ICharacter
    ''' <summary>
    ''' Raised when the character dies.
    ''' </summary>
    Public Event Died(sender As Object, e As EventArgs)
    ''' <summary>
    ''' Character name.
    ''' </summary>
    Public Property Name As String Implements ICharacter.Name
    ''' <summary>
    ''' Character texture.
    ''' </summary>
    Public Property Image As ResourceId Implements ICharacter.Image
    ''' <summary>
    ''' Character facing.
    ''' </summary>
    Public Property Location As Vector2 Implements ICharacter.Location
    ''' <summary>
    ''' Character angle.
    ''' </summary>
    Public Property Rotation As Single Implements ICharacter.Rotation
    ''' <summary>
    ''' Hit points.
    ''' </summary>
    Public Property HP As RemainingCounter Implements ICharacter.HP
    ''' <summary>
    ''' Ability manager.
    ''' </summary>
    Public Property AbilityManager As AbilityManager Implements ICharacter.AbilityManager
    ''' <summary>
    ''' Physics collider.
    ''' </summary>
    Public Property Collide As Collide Implements ICharacter.Collide

    Public Sub New()
        Collide = New Collide
        'Initialise the ability manager
        AbilityManager = New AbilityManager
        'Initialise hit points
        HP = New RemainingCounter
        'Wire up events
        AddHandler HP.Expired, AddressOf HP_Expired
    End Sub

    Private Sub HP_Expired(sender As Object, e As ExpiredEventArgs)
        RaiseEvent Died(Me, Nothing)
    End Sub

    Public Sub Start() Implements IUpdateable.Start
        For Each ability In AbilityManager.Abilities.Values
            ability.Start(Me)
        Next
        Collide.SyncTransform(Me)
    End Sub

    Public Sub Update() Implements IUpdateable.Update
        For Each ability In AbilityManager.Abilities.Values
            ability.Update(Me)
        Next
        Collide.SyncTransform(Me)
    End Sub
End Class
