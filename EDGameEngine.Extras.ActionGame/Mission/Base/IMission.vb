''' <summary>
''' Mission contract.
''' </summary>
Public Interface IMission
    Inherits IUpdateable
    ''' <summary>
    ''' Map blocks.
    ''' </summary>
    Property Blocks As List(Of IBlock)
    ''' <summary>
    ''' Characters.
    ''' </summary>
    Property Characters As List(Of ICharacter)
End Interface
