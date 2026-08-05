Imports EDGameEngine.Core.Graphics
Imports Microsoft.Graphics.Canvas
Imports Microsoft.Graphics.Canvas.UI.Xaml
Imports Microsoft.UI.Xaml.Controls
Imports System.Numerics
Imports Windows.Foundation
Imports Windows.System

''' <summary>
''' A game world that renders onto a Win2D canvas hosted in a WinUI 3 XAML tree.
''' </summary>
Public MustInherit Class WorldWithUI
    Implements IGameWorld, IObjectWithResourceCreator

    ''' <summary>
    ''' Gets or sets the world width, in pixels.
    ''' </summary>
    Public Property Width As Integer Implements IGameWorld.Width

    ''' <summary>
    ''' Gets or sets the world height, in pixels.
    ''' </summary>
    Public Property Height As Integer Implements IGameWorld.Height

    ''' <summary>
    ''' Gets the scenes belonging to this world, keyed by name.
    ''' </summary>
    Public Property Scenes As New Dictionary(Of String, IScene) Implements IGameWorld.Scenes

    ''' <summary>
    ''' Gets or sets the scene currently being updated and drawn.
    ''' </summary>
    Public Property ActiveScene As IScene Implements IGameWorld.ActiveScene

    ''' <summary>
    ''' Gets or sets whether scene updates run on the update tick or the draw tick.
    ''' </summary>
    Public Property RenderMode As RenderMode Implements IGameWorld.RenderMode

    ''' <summary>
    ''' Gets or sets the Win2D resource creator used to allocate GPU resources.
    ''' </summary>
    Public Property ResourceCreator As ICanvasResourceCreator Implements IObjectWithResourceCreator.ResourceCreator

    ''' <summary>
    ''' Gets or sets the XAML panel that hosts any in-scene UI elements.
    ''' </summary>
    Public Property UIContainer As Grid

    ''' <summary>
    ''' Initialises a world sized to the given surface.
    ''' </summary>
    Protected Sub New(actualWidth As Double, actualHeight As Double)
        OnSizeChanged(CInt(actualWidth), CInt(actualHeight))
    End Sub

    ''' <summary>
    ''' Starts the world.
    ''' </summary>
    Public MustOverride Sub Start() Implements IGameWorld.Start

    ''' <summary>
    ''' Advances the world by one logical step.
    ''' </summary>
    Public MustOverride Sub Update() Implements IGameWorld.Update

    ''' <summary>
    ''' Win2D update tick.
    ''' </summary>
    Public Sub Update(sender As ICanvasAnimatedControl, args As CanvasAnimatedUpdateEventArgs)
        If RenderMode = RenderMode.Async Then
            ActiveScene?.Update()
        End If
    End Sub

    ''' <summary>
    ''' Win2D draw tick.
    ''' </summary>
    Public Sub Draw(sender As ICanvasAnimatedControl, args As CanvasAnimatedDrawEventArgs)
        If RenderMode = RenderMode.Sync Then
            ActiveScene?.Update()
        End If

        ' Guard the presenter access: a scene switch can null ActiveScene between the
        ' update and draw ticks, which previously threw here.
        Dim scene = ActiveScene
        If scene Is Nothing Then
            Return
        End If

        TryCast(scene.Presenter, ICanvasView)?.BeginDraw(args.DrawingSession)
    End Sub

    ''' <summary>
    ''' Switches to a named scene, starting it if it has not run yet.
    ''' </summary>
    Public Sub SwitchScene(key As String, Optional reStart As Boolean = False) Implements IGameWorld.SwitchScene
        ActiveScene = Scenes(key)
        If ActiveScene.State = SceneState.Wait OrElse reStart Then
            ActiveScene.Start()
        End If
    End Sub

    ''' <summary>
    ''' Resizes the world and the active scene.
    ''' </summary>
    Public Sub OnSizeChanged(sX As Integer, sY As Integer)
        Width = sX
        Height = sY
        If ActiveScene IsNot Nothing Then
            ActiveScene.Rect = New Rect(0, 0, sX, sY)
        End If
    End Sub

    ''' <summary>
    ''' Releases every scene and the resources they own.
    ''' </summary>
    ''' <remarks>
    ''' Called by <c>UserGameBox</c> when the control unloads. Without this the
    ''' Win2D render targets and audio voices held by scene objects survive until
    ''' the process exits, so navigating between game pages leaked steadily.
    ''' </remarks>
    Public Overridable Sub Teardown()
        ActiveScene = Nothing

        For Each scene In Scenes.Values
            TryCast(scene, SceneBase)?.Teardown()
            TryCast(scene, IDisposable)?.Dispose()
        Next

        Scenes.Clear()
        ResourceCreator = Nothing
        UIContainer = Nothing
    End Sub

    ''' <summary>
    ''' Routes a key press to the active scene.
    ''' </summary>
    Public Sub OnKeyDown(keycode As VirtualKey)
        ActiveScene?.Inputs.Keyboard.RaiseKeyDown(keycode)
    End Sub

    ''' <summary>
    ''' Routes a key release to the active scene.
    ''' </summary>
    Public Sub OnKeyUp(keycode As VirtualKey)
        ActiveScene?.Inputs.Keyboard.RaiseKeyUp(keycode)
    End Sub

    ''' <summary>
    ''' Routes a pointer press to the active scene.
    ''' </summary>
    Public Sub OnPointerPressed(loc As Vector2)
        ActiveScene?.Inputs.Mouse.OnPointerPressed(loc)
    End Sub

    ''' <summary>
    ''' Routes a pointer release to the active scene.
    ''' </summary>
    Public Sub OnPointerReleased(loc As Vector2)
        ActiveScene?.Inputs.Mouse.OnPointerReleased(loc)
    End Sub

    ''' <summary>
    ''' Routes pointer movement to the active scene.
    ''' </summary>
    Public Sub OnPointerMove(loc As Vector2)
        ActiveScene?.Inputs.Mouse.OnPointerMoved(loc)
    End Sub

End Class
