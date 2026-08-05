Imports System.Numerics

Public Interface IBlock
    Inherits ITransform, ICollision, IUpdateable
    ''' <summary>
    ''' Direction.
    ''' </summary>
    Property Direction As Directions
    ''' <summary>
    ''' Texture.
    ''' </summary>
    Property Image As ResourceId
    ''' <summary>
    ''' Visibility.
    ''' </summary>
    Property Visible As Boolean
End Interface
