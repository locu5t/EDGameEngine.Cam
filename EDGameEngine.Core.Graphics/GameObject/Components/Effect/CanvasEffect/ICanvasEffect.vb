Imports Microsoft.Graphics.Canvas
Imports Windows.Graphics.Effects
''' <summary>
''' An effect rendered by Win2D.
''' </summary>
Public Interface ICanvasEffect
    Inherits IEffect
    Function EffectWithCanvasResourceCreator(source As IGraphicsEffectSource, creator As ICanvasResourceCreator) As IGraphicsEffectSource
End Interface
