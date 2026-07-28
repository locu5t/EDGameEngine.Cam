Imports System.Numerics
Imports Windows.UI
''' <summary>
''' Particle contract.
''' </summary>
Public Interface IParticle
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
    Property Age As Single
    ''' <summary>
    ''' Whether the particle is dead.
    ''' </summary>
    Property IsDead As Boolean
End Interface
