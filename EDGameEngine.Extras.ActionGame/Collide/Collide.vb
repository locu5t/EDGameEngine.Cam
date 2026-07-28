Imports FarseerPhysics.Dynamics
''' <summary>
''' [Experimental] Collider.
''' </summary>
Public Class Collide
    ''' <summary>
    ''' Collision rectangle.
    ''' </summary>
    Public Property Rect As Rect = New Rect(0, 0, 1, 1)
    ''' <summary>
    ''' [Disabled] Whether the collider is enabled.
    ''' </summary>
    Public Property Enabeld As Boolean = True
    ''' <summary>
    ''' Collision body.
    ''' </summary>
    Public Property Body As Body
    ''' <summary>
    ''' Synchronises the 2D transform.
    ''' </summary>
    Public Sub SyncTransform(target As ITransform)
        target.Location = Body.Position
        target.Rotation = Body.Rotation
    End Sub
End Class
