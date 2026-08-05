''' <summary>
''' Base class for game components.
''' </summary>
Public MustInherit Class GameComponentBase
    Implements IGameComponent
    ''' <summary>
    ''' Target object.
    ''' </summary>
    Public Property Target As IGameVisual Implements IGameComponent.Target
    ''' <summary>
    ''' Type discriminator.
    ''' </summary>
    Public MustOverride Property ComponentType As ComponentType Implements IGameComponent.ComponentType
    ''' <summary>
    ''' The scene the component's target belongs to.
    ''' </summary>
    Public Property Scene As IScene
        Get
            Return Target.Scene
        End Get
        Set(value As IScene)
            Target.Scene = value
        End Set
    End Property
    ''' <summary>
    ''' The camera of the scene the component's target belongs to.
    ''' </summary>
    Public Property Camera As ICamera
        Get
            Return Target.Scene.Camera
        End Get
        Set(value As ICamera)
            Target.Scene.Camera = value
        End Set
    End Property
    Public Shared Property Rnd As New Random
    Public MustOverride Sub Start() Implements IGameComponent.Start
    Public MustOverride Sub Update() Implements IGameComponent.Update
End Class
