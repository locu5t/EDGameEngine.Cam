Imports System.Numerics
''' <summary>
''' Game character contract.
''' </summary>
Public Interface ICharacter
    Inherits ITransform, ICollision, IUpdateable
    ''' <summary>
    ''' Name.
    ''' </summary>
    ''' <returns></returns>
    Property Name As String
    ''' <summary>
    ''' Character texture.
    ''' </summary>
    Property Image As ResourceId
    ''' <summary>
    ''' Hit points.
    ''' </summary>
    Property HP As RemainingCounter
    ''' <summary>
    ''' Ability manager.
    ''' </summary>
    Property AbilityManager As AbilityManager
End Interface
