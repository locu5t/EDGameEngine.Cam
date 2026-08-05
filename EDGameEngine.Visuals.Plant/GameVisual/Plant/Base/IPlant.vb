Imports EDGameEngine.Core
''' <summary>
''' Plant model contract.
''' </summary>
Public Interface IPlant
    Inherits IGameBody
    ''' <summary>
    ''' Root node.
    ''' </summary>
    Property Root As TreeNode
End Interface
