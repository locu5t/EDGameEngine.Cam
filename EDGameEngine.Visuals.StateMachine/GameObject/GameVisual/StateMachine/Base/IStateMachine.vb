Imports EDGameEngine.Core
''' <summary>
''' State machine model contract.
''' </summary>
Public Interface IStateMachine
    Inherits IGameBody
    ''' <summary>
    ''' State set.
    ''' </summary>
    Property States As List(Of State)
End Interface
