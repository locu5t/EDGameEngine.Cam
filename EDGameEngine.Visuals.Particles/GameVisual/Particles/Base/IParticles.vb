Imports EDGameEngine.Core
''' <summary>
''' Particle system contract.
''' </summary>
Public Interface IParticles
    Inherits IGameBody
    ''' <summary>
    ''' Particle count.
    ''' </summary>
    Property Count As Integer
    ''' <summary>
    ''' Particles.
    ''' </summary>
    Property Particles As IEnumerable(Of IParticle)
End Interface
