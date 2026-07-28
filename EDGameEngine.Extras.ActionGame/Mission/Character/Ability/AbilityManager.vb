''' <summary>
''' Ability manager.
''' </summary>
Public Class AbilityManager
    Implements ITypedUpdateable(Of ICharacter)
    ''' <summary>
    ''' Abilities.
    ''' </summary>
    Public Property Abilities As Dictionary(Of String, IAbility)

    Public Sub New()
        Abilities = New Dictionary(Of String, IAbility)
    End Sub

    Public Sub Start(target As ICharacter) Implements ITypedUpdateable(Of ICharacter).Start
        For Each ability In Abilities.Values
            ability.Start(target)
        Next
    End Sub

    Public Sub Update(target As ICharacter) Implements ITypedUpdateable(Of ICharacter).Update
        For Each ability In Abilities.Values
            ability.Update(target)
        Next
    End Sub
    ''' <summary>
    ''' Adds an ability.
    ''' </summary>
    Public Sub Add(ability As IAbility)
        Abilities.Add(ability.Name, ability)
    End Sub
    ''' <summary>
    ''' Removes the ability with the given name.
    ''' </summary>
    Public Sub Remove(name As String)
        Abilities.Remove(name)
    End Sub
    ''' <summary>
    ''' Returns the ability with the given name.
    ''' </summary>
    Public Function FindAbilityByName(name As String) As IAbility
        Return Abilities.Item(name)
    End Function

End Class
