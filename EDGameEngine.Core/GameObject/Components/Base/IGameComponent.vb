''' <summary>
''' A component that can be attached to a game object.
''' </summary>
Public Interface IGameComponent
    Inherits IGameObject
    ''' <summary>
    ''' Target model.
    ''' </summary>
    Property Target As IGameVisual
    ''' <summary>
    ''' Type discriminator.
    ''' </summary>
    Property ComponentType As ComponentType
End Interface
