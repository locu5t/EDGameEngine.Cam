Imports System.Numerics
Imports EDGameEngine.Core
Imports Windows.UI
''' <summary>
''' Text visual contract.
''' </summary>
Public Interface IVisualText
    Inherits IGameBody
    ''' <summary>
    ''' Text.
    ''' </summary>
    Property Text As String
    ''' <summary>
    ''' Offset.
    ''' </summary>
    Property Offset As Vector2
    ''' <summary>
    ''' Colour.
    ''' </summary>
    Property Color As Color
End Interface
