Imports EDGameEngine.Core
''' <summary>
''' A visual object in a scene.
''' </summary>
Public Interface IGameVisual
    Inherits IGameObject
    ''' <summary>
    ''' Transform.
    ''' </summary>
    Property Transform As Transform
    ''' <summary>
    ''' Appearance.
    ''' </summary>
    Property Appearance As Appearance
    ''' <summary>
    ''' The component manager for this visual.
    ''' </summary>
    Property GameComponents As GameComponents
    ''' <summary>
    ''' View.
    ''' </summary>
    Property Presenter As IGameView
    ''' <summary>
    ''' The scene this object belongs to.
    ''' </summary>
    Property Scene As IScene
    ''' <summary>
    ''' Bounding rectangle.
    ''' </summary>
    Property Rect As Rect

    Sub AttachGameView(view As IGameView)
End Interface
