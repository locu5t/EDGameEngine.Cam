Imports EDGameEngine.Visuals
''' <summary>
''' Rule contract.
''' </summary>
Public Interface IRule
    ''' <summary>
    ''' Priority.
    ''' </summary>
    Property Priority As Integer
    ''' <summary>
    ''' Target.
    ''' </summary>
    Property Target As Integer
    ''' <summary>
    ''' Spawns.
    ''' </summary>
    Function Generate(parent As State) As List(Of State)
End Interface
