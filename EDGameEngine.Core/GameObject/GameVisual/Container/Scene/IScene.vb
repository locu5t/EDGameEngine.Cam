''' <summary>
''' A game scene.
''' </summary>
Public Interface IScene
    Inherits IGameVisual
    ''' <summary>
    ''' Scene width.
    ''' </summary>
    ReadOnly Property Width As Single
    ''' <summary>
    ''' Scene height.
    ''' </summary>
    ReadOnly Property Height As Single
    ''' <summary>
    ''' The world this scene belongs to.
    ''' </summary>
    Property World As IGameWorld
    ''' <summary>
    ''' Camera.
    ''' </summary>
    Property Camera As ICamera
    ''' <summary>
    ''' User input.
    ''' </summary>
    Property Inputs As Inputs
    ''' <summary>
    ''' Game layers.
    ''' </summary>
    Property GameLayers As List(Of ILayer)
    ''' <summary>
    ''' Scene state.
    ''' </summary>
    ''' <returns></returns>
    Property State As SceneState
    ''' <summary>
    ''' Load progress.
    ''' </summary>
    Property Progress As Progress
    ''' <summary>
    ''' Adds an object to the scene.
    ''' </summary>
    Sub AddGameVisual(model As IGameBody, view As IGameView, Optional layerIndex As Integer = 0)
End Interface
