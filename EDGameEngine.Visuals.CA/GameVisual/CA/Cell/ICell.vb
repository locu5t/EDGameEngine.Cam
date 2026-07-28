Imports System.Numerics
Imports Windows.UI
''' <summary>
''' Cell contract.
''' </summary>
Public Interface ICell
    ''' <summary>
    ''' Colour.
    ''' </summary>
    Property Color As Color
    ''' <summary>
    ''' Position.
    ''' </summary>
    Property Location As Vector2
    ''' <summary>
    ''' Size.
    ''' </summary>
    Property Size As Single
    ''' <summary>
    ''' Age.
    ''' </summary>
    Property Age As Integer
    ''' <summary>
    ''' Grows.
    ''' </summary>
    Sub Grow()
    ''' <summary>
    ''' Moves.
    ''' </summary>
    Sub Move()
End Interface
