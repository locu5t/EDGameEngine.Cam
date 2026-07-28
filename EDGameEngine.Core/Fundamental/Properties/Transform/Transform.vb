Imports System.Numerics
''' <summary>
''' 2D transform.
''' </summary>
Public Class Transform
    ''' <summary>
    ''' Returns a <see cref="Transform"/> with default values.
    ''' </summary>
    Public Shared ReadOnly Property Normal As Transform
        Get
            Return New Transform(Vector2.Zero, Vector2.One, 0, Vector2.Zero)
        End Get
    End Property
    ''' <summary>
    ''' Translation.
    ''' </summary>
    Public Property Translation As Vector2
    ''' <summary>
    ''' Scale.
    ''' </summary>
    Public Property Scale As Vector2
    ''' <summary>
    ''' Rotation.
    ''' </summary>
    Public Property Rotation As Single
    ''' <summary>
    ''' Rotation centre.
    ''' </summary>
    Public Property Center As Vector2
    ''' <summary>
    ''' Creates and initialises an instance.
    ''' </summary>
    Public Sub New(position As Vector2, scale As Vector2, rotation As Single, center As Vector2)
        Me.Translation = position
        Me.Scale = scale
        Me.Rotation = rotation
        Me.Center = center
    End Sub
End Class