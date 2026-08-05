Imports EDGameEngine.Core
''' <summary>
''' Base class for game scenes.
''' </summary>
Public MustInherit Class SceneBase
    Inherits GameVisualBase
    Implements IScene
    Public Property GameLayers As New List(Of ILayer) Implements IScene.GameLayers
    Public ReadOnly Property Width As Single Implements IScene.Width
        Get
            Return CSng(Rect.Width)
        End Get
    End Property
    Public ReadOnly Property Height As Single Implements IScene.Height
        Get
            Return CSng(Rect.Height)
        End Get
    End Property
    Public Property World As IGameWorld Implements IScene.World
    Public Property Camera As ICamera Implements IScene.Camera
    Public Property Inputs As Inputs Implements IScene.Inputs
    Public Property State As SceneState Implements IScene.State
    Public Property Progress As Progress Implements IScene.Progress
    Public Overrides Property Transform As Transform
        Get
            Return Camera.Transform
        End Get
        Set(value As Transform)
            If Camera IsNot Nothing Then
                Camera.Transform = value
            End If
        End Set
    End Property
    Public Overrides Property Appearance As Appearance
        Get
            Return Camera.Appearance
        End Get
        Set(value As Appearance)
            If Camera IsNot Nothing Then
                Camera.Appearance = value
            End If
        End Set
    End Property

    Protected MustOverride Async Function CreateGameObjectsAsync() As Task
    Protected MustOverride Sub CreateSceneView()
    Protected MustOverride Function GetDefaultLayer() As ILayer

    Private ModifiedActions As New List(Of Action)

    Public Sub New(world As IGameWorld, size As Size)
        Me.World = world
        Me.Inputs = New Inputs
        Me.Camera = New Camera With {.Scene = Me}
        Me.Progress = New Progress(0, "")
        Me.State = SceneState.Wait
        Rect = New Rect(0, 0, size.Width, size.Height)
        CreateSceneView()
    End Sub

    Public Overrides Async Sub Start()
        Await Task.Run(Async Function()
                           Progress = New Progress(0, "Creating objects")
                           Await CreateGameObjectsAsync()
                           Progress.Description = "Initialising scene"
                           State = SceneState.Initialize
                           For Each layer In GameLayers
                               layer.Start()
                           Next
                           Camera.Start()
                           Progress.Description = "Initialising components"
                           GameComponents.Start()
                       End Function)
        State = SceneState.Loop
    End Sub
    Public Overrides Sub Update()
        If State = SceneState.Loop Then
            'Apply deferred changes
            For Each action In ModifiedActions
                action.Invoke()
            Next
            ModifiedActions.Clear()
            'Update layers
            For Each layer In GameLayers
                layer.Update()
            Next
            Camera.Update()
            GameComponents.Update()
        End If
    End Sub
    Public Sub AddGameVisual(model As IGameBody, view As IGameView, Optional LayerIndex As Integer = 0) Implements IScene.AddGameVisual
        model.Scene = Me
        model.AttachGameView(view)
        Dim modifiedAction = Sub()
                                 While (GameLayers.Count <= LayerIndex)
                                     GameLayers.Add(GetDefaultLayer())
                                 End While
                                 GameLayers(LayerIndex).GameBodys.Add(model)
                                 If State = SceneState.Initialize OrElse State = SceneState.Loop Then
                                     model.Start()
                                 End If
                             End Sub
        If State = SceneState.Initialize OrElse State = SceneState.Loop Then
            ModifiedActions.Add(modifiedAction)
        Else
            modifiedAction.Invoke()
        End If
    End Sub

    ''' <summary>
    ''' Releases every disposable object the scene owns: bodies, their views, their
    ''' components, and the layers themselves.
    ''' </summary>
    ''' <remarks>
    ''' The engine previously had no teardown path at all. Objects that hold GPU
    ''' resources - Win2D render targets in a view, XAudio2 voices in a sound
    ''' component - stayed alive until the process exited, so switching scenes leaked
    ''' steadily. <see cref="IGameWorld"/> implementations should call this when a
    ''' scene is discarded.
    ''' </remarks>
    Public Overridable Sub Teardown()
        State = SceneState.Wait
        ModifiedActions.Clear()

        For Each layer In GameLayers
            For Each body In layer.GameBodys
                DisposeVisual(body)
            Next
            layer.GameBodys.Clear()
            DisposeVisual(layer)
        Next

        GameLayers.Clear()

        DisposeVisual(Camera)
        TryCast(Presenter, IDisposable)?.Dispose()
    End Sub

    ''' <summary>
    ''' Disposes a visual, its attached view and its components, ignoring any that
    ''' are not disposable.
    ''' </summary>
    Private Shared Sub DisposeVisual(visual As IGameVisual)
        If visual Is Nothing Then
            Return
        End If

        TryCast(visual.Presenter, IDisposable)?.Dispose()

        Dim components = visual.GameComponents
        If components IsNot Nothing Then
            For Each component In components.All()
                TryCast(component, IDisposable)?.Dispose()
            Next
        End If

        TryCast(visual, IDisposable)?.Dispose()
    End Sub

End Class
