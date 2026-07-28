Imports System.Numerics
''' <summary>
''' Map block.
''' </summary>
Public Class Block
    Implements IBlock
    ''' <summary>
    ''' Map block texture.
    ''' </summary>
    Public Property Image As ResourceId Implements IBlock.Image
    ''' <summary>
    ''' Position.
    ''' </summary>
    Public Property Location As Vector2 Implements IBlock.Location
    ''' <summary>
    ''' Angle.
    ''' </summary>
    Public Property Rotation As Single Implements IRotateble.Rotation
    ''' <summary>
    ''' Direction.
    ''' </summary>
    Property Direction As Directions Implements IBlock.Direction
    ''' <summary>
    ''' Whether the block is visible.
    ''' </summary>
    Public Property Visible As Boolean Implements IBlock.Visible
    ''' <summary>
    ''' Physics collider.
    ''' </summary>
    Public Property Collide As Collide Implements IBlock.Collide

    Public Sub New()
        Collide = New Collide
    End Sub

    Public Sub Start() Implements IUpdateable.Start
        Collide.SyncTransform(Me)
    End Sub

    Public Sub Update() Implements IUpdateable.Update
        Collide.SyncTransform(Me)
    End Sub
End Class
