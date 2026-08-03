Imports EDGameEngine.Core
''' <summary>
''' Manages the components attached to a game object.
''' </summary>
Public Class GameComponents
    Implements IGameObject
    ''' <summary>
    ''' Target model.
    ''' </summary>
    Public Property Target As IGameVisual
    ''' <summary>
    ''' Sound components.
    ''' </summary>
    Public Property Sounds As TypedComponent(Of IAudio)
    ''' <summary>
    ''' Effect components.
    ''' </summary>
    Public Property Effects As TypedComponent(Of IEffect)
    ''' <summary>
    ''' Behaviour components.
    ''' </summary>
    Public Property Behaviors As TypedComponent(Of IBehavior)
    ''' <summary>
    ''' Creates a component manager for the given visual.
    ''' </summary>
    Public Sub New(target As IGameVisual)
        Me.Target = target
        Sounds = New TypedComponent(Of IAudio) With {.Target = Me.Target}
        Effects = New TypedComponent(Of IEffect) With {.Target = Me.Target}
        Behaviors = New TypedComponent(Of IBehavior) With {.Target = Me.Target}
    End Sub
    ''' <summary>
    ''' Starts.
    ''' </summary>
    Public Sub Start() Implements IGameObject.Start
        Sounds.Start()
        Effects.Start()
        Behaviors.Start()
    End Sub
    ''' <summary>
    ''' Updates.
    ''' </summary>
    Public Sub Update() Implements IGameObject.Update
        Sounds.Update()
        Effects.Update()
        Behaviors.Update()
    End Sub

    ''' <summary>
    ''' Enumerates every attached component, regardless of kind.
    ''' </summary>
    ''' <remarks>
    ''' Used by scene teardown to dispose components that hold unmanaged resources,
    ''' such as the XAudio2 voices owned by <see cref="IAudio"/>.
    ''' </remarks>
    Public Iterator Function All() As IEnumerable(Of IGameComponent)
        For Each item In Sounds.Items
            Yield item
        Next
        For Each item In Effects.Items
            Yield item
        Next
        For Each item In Behaviors.Items
            Yield item
        Next
    End Function
End Class
