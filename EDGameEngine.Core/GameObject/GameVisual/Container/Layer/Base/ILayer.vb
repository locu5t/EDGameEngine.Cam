Imports Windows.UI
''' <summary>
''' A game layer.
''' </summary>
Public Interface ILayer
    Inherits IGameVisual
    ''' <summary>
    ''' The visuals contained in this layer.
    ''' </summary>
    Property GameBodys As List(Of IGameBody)
    ''' <summary>
    ''' Background colour.
    ''' </summary>
    Property Background As Color
End Interface
