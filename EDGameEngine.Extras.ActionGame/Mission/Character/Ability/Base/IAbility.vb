''' <summary>
''' Ability contract.
''' </summary>
Public Interface IAbility
    Inherits ITypedUpdateable(Of ICharacter)
    ''' <summary>
    ''' Name.
    ''' </summary>
    Property Name As String
    ''' <summary>
    ''' Counter.
    ''' </summary>
    Property Counter As RemainingCounter
    ''' <summary>
    ''' Releases the skill.
    ''' </summary>
    Sub Release(target As ICharacter)

End Interface
