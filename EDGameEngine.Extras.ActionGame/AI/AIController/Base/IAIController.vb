''' <summary>
''' AI controller contract.
''' </summary>
Public Interface IAIController
    ''' <summary>
    ''' Starts.
    ''' </summary>
    Sub Start(mission As IMission)
    ''' <summary>
    ''' Updates.
    ''' </summary>
    Sub Update(mission As IMission)
End Interface
