Imports EDGameEngine.Core
''' <summary>
''' Cellular automaton.
''' </summary>
Public Interface ICellularAutomata
    Inherits IGameBody
    ''' <summary>
    ''' Cells.
    ''' </summary>
    Property Cells As ICell(,)
End Interface
