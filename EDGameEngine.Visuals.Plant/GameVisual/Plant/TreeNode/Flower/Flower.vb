Imports System.Numerics
''' <summary>
''' Flower.
''' </summary>
Public Class Flower
    ''' <summary>
    ''' Parent node.
    ''' </summary>
    Public Property Parent As TreeNode
    ''' <summary>
    ''' Acceleration.
    ''' </summary>
    Public Property Acceleration As Vector2
    ''' <summary>
    ''' Velocity.
    ''' </summary>
    Public Property Velocity As Vector2
    ''' <summary>
    ''' Relative position.
    ''' </summary>
    Public Property Location As Vector2
    ''' <summary>
    ''' Rotation.
    ''' </summary>
    Public Property Rotation As Single
    ''' <summary>
    ''' Opacity.
    ''' </summary>
    Public Property Opacity As Single = 1.0F
    ''' <summary>
    ''' Absolute position.
    ''' </summary>
    Public ReadOnly Property RealLocation As Vector2
        Get
            If IsDrop Then
                Return DropLocation + Location
            Else
                Return Parent.RealLocation + Location
            End If
        End Get
    End Property
    ''' <summary>
    ''' Size.
    ''' </summary>
    Public Property Size As Single
    ''' <summary>
    ''' Whether the flower has fallen.
    ''' </summary>
    Public Property IsDrop As Boolean
    ''' <summary>
    ''' Position at which the flower fell.
    ''' </summary>
    Public Property DropLocation As Vector2
    ''' <summary>
    ''' Kind.
    ''' </summary>
    Public Property Kind As Integer
    ''' <summary>
    ''' Scale.
    ''' </summary>
    Public Property Scale As Vector2 = Vector2.One

    Public Property Trajectory As New List(Of Vector2)

    Public Shared Property Rnd As New Random

    ''' <summary>
    ''' Creates and initialises an instance.
    ''' </summary>
    Public Sub New()
        Me.Size = CSng(0.3F + Rnd.NextDouble * 0.3F)
        Me.Opacity = CSng(0.6F + Rnd.NextDouble * 0.4F)
        Me.Rotation = CSng(Math.PI * 2 * Rnd.NextDouble)
        Me.Acceleration = New Vector2(CSng(-0.5F * Rnd.NextDouble), CSng(Rnd.NextDouble * 0.5F - 0.1F))
        Me.Kind = If(Rnd.NextDouble < 0.8, 0, 1)
        Me.Scale = New Vector2(0.8F + CSng(Math.Sin(Rotation) * 0.2F), CSng(0.8F + Math.Cos(Rotation) * 0.2F))
    End Sub
    ''' <summary>
    ''' Grows.
    ''' </summary>
    Public Sub Grow()
        Size += 0.001F * CSng(Rnd.NextDouble)
        If Size > 1.0F OrElse Rnd.NextDouble > 0.999F Then
            Drop()
        End If
        Fly()
    End Sub
    ''' <summary>
    ''' Falls.
    ''' </summary>
    Private Sub Drop()
        If Me.IsDrop = False Then
            Me.IsDrop = True
            Me.DropLocation = Me.Parent.RealLocation
        End If
    End Sub
    ''' <summary>
    ''' Flutters.
    ''' </summary>
    Private Sub Fly()
        If Me.IsDrop Then
            Opacity = CSng(Math.Max(Opacity - 0.01F * Rnd.NextDouble, 0.0F))
            If RealLocation.Y >= 700 Then
                Location = New Vector2(RealLocation.X, 700) - DropLocation
            Else
                Acceleration += (New Vector2(-0.01F, 0.008F) * CSng(Rnd.NextDouble))
                Velocity += Acceleration * CSng(Rnd.NextDouble)
                Location += Velocity
                Rotation += CSng(Rnd.NextDouble) * 0.05F
                If Trajectory.Count = 0 Then
                    If Rnd.NextDouble > 0.995 Then
                        Trajectory.Add(RealLocation)
                    End If
                Else
                    If Trajectory.Count < 20 Then
                        Trajectory.Add(RealLocation)
                    End If
                End If
            End If
            Scale = New Vector2(0.8F + CSng(Math.Sin(Rotation) * 0.2F), CSng(0.8F + Math.Cos(Rotation) * 0.2F))
            If RealLocation.X < 0 OrElse Opacity <= 0.0F Then
                Dead()
            End If
        End If
    End Sub
    ''' <summary>
    ''' Dies.
    ''' </summary>
    Private Sub Dead()
        Me.Parent.Flowers.Remove(Me)
        Me.Parent = Nothing
    End Sub
End Class
