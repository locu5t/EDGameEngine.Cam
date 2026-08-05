Imports EDGameEngine.Core
''' <summary>
''' Game world contract.
''' </summary>
Public Interface IGameWorld
    Inherits IGameObject
    ''' <summary>
    ''' Width.
    ''' </summary>
    Property Width As Integer
    ''' <summary>
    ''' Height.
    ''' </summary>
    Property Height As Integer
    ''' <summary>
    ''' Render mode.
    ''' </summary>
    Property RenderMode As RenderMode
    ''' <summary>
    ''' The currently active scene.
    ''' </summary>
    Property ActiveScene As IScene
    ''' <summary>
    ''' Scenes.
    ''' </summary>
    Property Scenes As Dictionary(Of String, IScene)
    ''' <summary>
    ''' Switches to another scene.
    ''' </summary>
    Sub SwitchScene(sceneName As String, Optional restart As Boolean = False)
End Interface
