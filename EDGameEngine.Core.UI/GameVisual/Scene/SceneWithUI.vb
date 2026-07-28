Imports EDGameEngine.Core.Graphics
Imports Microsoft.Graphics.Canvas
Imports Microsoft.UI.Dispatching
Imports Microsoft.UI.Xaml
Imports System.Threading.Tasks

''' <summary>
''' Base class for scenes that own both engine objects and XAML UI.
''' </summary>
''' <remarks>
''' WinUI 3 migration note: UWP marshalled work back to the UI thread with
''' <c>UIElement.Dispatcher.RunAsync(CoreDispatcherPriority, ...)</c>.
''' <c>CoreDispatcher</c> is not available in the Windows App SDK; the replacement is
''' <see cref="DispatcherQueue"/>, obtained from any <see cref="UIElement"/> via
''' <c>DispatcherQueue</c>. <c>DispatcherQueue.TryEnqueue</c> is fire-and-forget, so a
''' <see cref="TaskCompletionSource"/> is used to preserve the original await
''' semantics: <see cref="CreateGameObjectsAsync"/> must not complete until
''' <see cref="CreateUI"/> has actually run.
''' </remarks>
Public MustInherit Class SceneWithUI
    Inherits SceneBase
    Implements IObjectWithImageResource

    ''' <summary>
    ''' Gets or sets the image resources loaded for this scene.
    ''' </summary>
    Public Property ImageResource As ImageResource Implements IObjectWithImageResource.ImageResource

    ''' <summary>
    ''' Creates the XAML UI for this scene. Always invoked on the UI thread.
    ''' </summary>
    Protected MustOverride Sub CreateUI()

    ''' <summary>
    ''' Creates the engine objects for this scene.
    ''' </summary>
    Protected MustOverride Sub CreateObject()

    ''' <summary>
    ''' Loads the bitmaps and other GPU resources this scene needs.
    ''' </summary>
    Protected MustOverride Function CreateResourcesAsync(imageResource As ImageResource) As Task

    Protected Sub New(world As WorldWithUI, size As Size)
        MyBase.New(world, size)
    End Sub

    Protected Overrides Sub CreateSceneView()
        AttachGameView(New SceneView())
    End Sub

    Protected Overrides Function GetDefaultLayer() As ILayer
        Dim layer As New Layer With {.Scene = Me}
        layer.AttachGameView(New LayerView())
        Return layer
    End Function

    Protected Overrides Async Function CreateGameObjectsAsync() As Task
        Dim worldWithUI = CType(World, WorldWithUI)

        ' The Win2D resource creator is published by UserGameBox once the canvas has
        ' created its device resources; wait for it before loading any bitmaps.
        While worldWithUI.ResourceCreator Is Nothing
            Await Task.Delay(10)
        End While

        Await LoadAsync(worldWithUI.ResourceCreator)
        CreateObject()

        Dim container As UIElement = worldWithUI.UIContainer
        If container Is Nothing Then
            Return
        End If

        Await RunOnUIThreadAsync(container.DispatcherQueue, AddressOf CreateUI)
    End Function

    Private Async Function LoadAsync(creator As ICanvasResourceCreator) As Task
        ImageResource = New ImageResource(creator)
        Await CreateResourcesAsync(ImageResource)
    End Function

    ''' <summary>
    ''' Awaitable equivalent of the UWP <c>CoreDispatcher.RunAsync</c> pattern.
    ''' </summary>
    Private Shared Function RunOnUIThreadAsync(queue As DispatcherQueue, action As Action) As Task
        If queue Is Nothing Then
            action()
            Return Task.CompletedTask
        End If

        ' Already on the UI thread: run inline and avoid a needless queue round-trip.
        If queue.HasThreadAccess Then
            action()
            Return Task.CompletedTask
        End If

        Dim tcs As New TaskCompletionSource()

        Dim enqueued = queue.TryEnqueue(
            Sub()
                Try
                    action()
                    tcs.SetResult()
                Catch ex As Exception
                    tcs.SetException(ex)
                End Try
            End Sub)

        If Not enqueued Then
            tcs.SetException(New InvalidOperationException(
                "Unable to schedule scene UI creation on the UI thread."))
        End If

        Return tcs.Task
    End Function

End Class
