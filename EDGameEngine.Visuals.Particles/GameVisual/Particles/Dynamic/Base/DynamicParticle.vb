Imports System.Numerics
Imports EDGameEngine.Core
Imports EDGameEngine.Core.Utilities
Imports Windows.UI
''' <summary>
''' A dynamic particle with acceleration, velocity and position.
''' </summary>
Public Class DynamicParticle
    Implements IParticle

    Public Property Location As Vector2 Implements IParticle.Location
    Public Property Size As Single = 1 Implements IParticle.Size
    Public Property Color As Color Implements IParticle.Color
    Public Property IsDead As Boolean Implements IParticle.IsDead
    Public Property Age As Single Implements IParticle.Age
    ''' <summary>
    ''' Velocity.
    ''' </summary>
    Public Property Velocity As Vector2 'Velocity
    ''' <summary>
    ''' Acceleration.
    ''' </summary>
    Public Property Acceleration As Vector2 'Acceleration
    ''' <summary>
    ''' Mass.
    ''' </summary>
    Public Property Mass As Single = 10.0F 'Mass
    ''' <summary>
    ''' Maximum speed.
    ''' </summary>
    Public Property VelocityUpon As Single = 5.0F
    ''' <summary>
    ''' Random-number generator.
    ''' </summary>
    Public Shared Rnd As New Random

    ''' <summary>
    ''' Initialises a particle.
    ''' </summary>
    Public Sub New(loc As Vector2)
        Location = loc
        Velocity = New Vector2(0, 0)
        Acceleration = New Vector2(0, 0)
    End Sub
    ''' <summary>
    ''' Applies the given force to this particle.
    ''' </summary>
    Public Sub ApplyForce(forceVec As Vector2)
        Acceleration = Acceleration + forceVec / Mass
    End Sub
    ''' <summary>
    ''' Updates the particle position. Called once per frame before drawing.
    ''' </summary>
    Public Sub Move()
        Velocity += Acceleration 'Update velocity
        Velocity.LimitMag(VelocityUpon) 'Clamp particle speed
        Location += Velocity 'Update position
        Acceleration = Vector2.Zero
    End Sub
    ''' <summary>
    ''' Moves to a new position.
    ''' </summary>
    Public Sub MoveTo(Loc As Vector2)
        Location = Loc
        Velocity.SetMag(0)
    End Sub

End Class
