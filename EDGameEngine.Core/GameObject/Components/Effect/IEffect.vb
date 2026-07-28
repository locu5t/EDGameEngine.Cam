Imports Windows.Graphics.Effects
''' <summary>
''' Effect.
''' </summary>
Public Interface IEffect
    Inherits IGameComponent
    ''' <summary>
    ''' Returns the effect graph for the current source.
    ''' </summary>
    Function Effect(source As IGraphicsEffectSource) As IGraphicsEffectSource
End Interface
