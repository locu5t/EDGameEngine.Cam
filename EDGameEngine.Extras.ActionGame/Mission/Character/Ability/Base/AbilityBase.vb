''' <summary>
''' An ability a character gains from an item or skill.
''' </summary>
Public MustInherit Class AbilityBase
    Implements IAbility
    ''' <summary>
    ''' Ability name.
    ''' </summary>
    Public Overridable Property Name As String Implements IAbility.Name
    ''' <summary>
    ''' Counter.
    ''' </summary>
    Public Property Counter As RemainingCounter Implements IAbility.Counter
    ''' <summary>
    ''' Executes the ability.
    ''' </summary>
    Protected MustOverride Sub Perform(target As ICharacter)

    Public Sub New()
        Counter = New RemainingCounter
    End Sub
    ''' <summary>
    ''' Initialises state.
    ''' </summary>
    Public Overridable Sub Start(target As ICharacter) Implements IAbility.Start
        'null
    End Sub
    ''' <summary>
    ''' Updates state.
    ''' </summary>
    Public Overridable Sub Update(target As ICharacter) Implements IAbility.Update
        'null
    End Sub
    ''' <summary>
    ''' Releases the ability.
    ''' </summary>
    Public Overridable Sub Release(target As ICharacter) Implements IAbility.Release
        If Counter.Availiable Then
            PerformBefore(target)
            Perform(target)
            PerformOver(target)
        End If
    End Sub
    ''' <summary>
    ''' Before execution.
    ''' </summary>
    Protected Overridable Sub PerformBefore(target As ICharacter)
        'null
    End Sub
    ''' <summary>
    ''' After execution.
    ''' </summary>
    Protected Overridable Sub PerformOver(target As ICharacter)
        'Decrement the counter
        Counter.Change(CounterTypes.Count, -1)
    End Sub
End Class
