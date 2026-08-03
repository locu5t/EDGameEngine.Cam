Imports Microsoft.Graphics.Canvas.UI
Imports Microsoft.Graphics.Canvas.UI.Xaml
Imports Microsoft.UI.Xaml
Imports Microsoft.UI.Xaml.Controls
Imports Microsoft.UI.Xaml.Input
Imports System.Numerics
Imports System.Threading.Tasks

''' <summary>
''' Hosts a game world on a Win2D animated canvas and forwards pointer and keyboard
''' input into the engine.
''' </summary>
''' <remarks>
''' <para>
''' <b>Why this control has no XAML file.</b> The WinUI 3 XAML compiler supports C#
''' and C++/WinRT only; it does not generate code-behind for Visual Basic. A
''' <c>.xaml</c> + <c>.xaml.vb</c> pair therefore cannot build under the Windows App
''' SDK. Because this control's tree is trivial - a canvas and an overlay panel - it
''' is now composed in code, which keeps the engine's public API and behaviour
''' unchanged while remaining fully buildable from VB.
''' </para>
''' <para>
''' <b>Input.</b> Under UWP this control observed <c>Window.Current.CoreWindow</c>
''' for key events. Neither <c>Window.Current</c> nor <c>CoreWindow</c> exists in the
''' Windows App SDK, so keyboard input now arrives through the standard
''' <see cref="UIElement.KeyDown"/> and <see cref="UIElement.KeyUp"/> routed events.
''' Those only fire for a focused element, which is why <see cref="Control.IsTabStop"/>
''' is enabled and the control takes focus on pointer press.
''' </para>
''' </remarks>
Public NotInheritable Class UserGameBox
    Inherits UserControl

    Private ReadOnly m_animBox As CanvasAnimatedControl
    Private ReadOnly m_uiLayer As Grid

    Private m_world As WorldWithUI
    Private m_treeDraw As Action(Of ICanvasAnimatedControl, CanvasAnimatedDrawEventArgs)
    Private m_treeUpdate As Action(Of ICanvasAnimatedControl, CanvasAnimatedUpdateEventArgs)

    ''' <summary>
    ''' Initialises the control and builds its visual tree.
    ''' </summary>
    Public Sub New()
        m_animBox = New CanvasAnimatedControl()
        m_uiLayer = New Grid()

        Dim root As New Grid()
        root.Children.Add(m_animBox)
        root.Children.Add(m_uiLayer)
        Content = root

        ' Required so the control can receive keyboard focus, and therefore KeyDown
        ' and KeyUp routed events.
        IsTabStop = True
        UseSystemFocusVisuals = False

        AddHandler m_animBox.CreateResources, AddressOf OnCreateResources
        AddHandler m_animBox.Update, AddressOf OnUpdate
        AddHandler m_animBox.Draw, AddressOf OnDraw
        AddHandler m_animBox.SizeChanged, AddressOf OnCanvasSizeChanged
        AddHandler m_animBox.PointerMoved, AddressOf OnCanvasPointerMoved
        AddHandler m_animBox.PointerPressed, AddressOf OnCanvasPointerPressed
        AddHandler m_animBox.PointerReleased, AddressOf OnCanvasPointerReleased

        AddHandler KeyDown, AddressOf OnGameKeyDown
        AddHandler KeyUp, AddressOf OnGameKeyUp
        AddHandler Unloaded, AddressOf OnUnloaded
    End Sub

    ''' <summary>
    ''' Gets or sets the game world rendered by this control.
    ''' </summary>
    Public Property World As WorldWithUI
        Get
            Return m_world
        End Get
        Set(value As WorldWithUI)
            m_world = value
            If m_world IsNot Nothing Then
                m_world.UIContainer = m_uiLayer
            End If
        End Set
    End Property

    ''' <summary>
    ''' Gets the underlying Win2D animated canvas.
    ''' </summary>
    Public ReadOnly Property Canvas As CanvasAnimatedControl
        Get
            Return m_animBox
        End Get
    End Property

    ''' <summary>
    ''' Waits for a world to be assigned, then hands it the Win2D resource creator.
    ''' </summary>
    ''' <remarks>
    ''' The hosting page may assign <see cref="World"/> after the canvas has already
    ''' raised CreateResources, so this polls until a world appears.
    ''' </remarks>
    Private Async Sub OnCreateResources(sender As CanvasAnimatedControl, args As CanvasCreateResourcesEventArgs)
        While World Is Nothing
            Await Task.Delay(10)
        End While

        World.ResourceCreator = sender
        m_treeUpdate = AddressOf World.Update
        m_treeDraw = AddressOf World.Draw
    End Sub

    Private Sub OnUpdate(sender As ICanvasAnimatedControl, args As CanvasAnimatedUpdateEventArgs)
        m_treeUpdate?.Invoke(sender, args)
    End Sub

    Private Sub OnDraw(sender As ICanvasAnimatedControl, args As CanvasAnimatedDrawEventArgs)
        m_treeDraw?.Invoke(sender, args)
    End Sub

    Private Sub OnCanvasSizeChanged(sender As Object, e As SizeChangedEventArgs)
        World?.OnSizeChanged(CInt(m_animBox.ActualWidth), CInt(m_animBox.ActualHeight))
    End Sub

    Private Sub OnCanvasPointerMoved(sender As Object, e As PointerRoutedEventArgs)
        Dim p = e.GetCurrentPoint(m_animBox).Position
        World?.OnPointerMove(New Vector2(CSng(p.X), CSng(p.Y)))
    End Sub

    Private Sub OnCanvasPointerPressed(sender As Object, e As PointerRoutedEventArgs)
        ' Take focus so that subsequent key events are routed to this control.
        Focus(FocusState.Pointer)
        Dim p = e.GetCurrentPoint(m_animBox).Position
        World?.OnPointerPressed(New Vector2(CSng(p.X), CSng(p.Y)))
    End Sub

    Private Sub OnCanvasPointerReleased(sender As Object, e As PointerRoutedEventArgs)
        Dim p = e.GetCurrentPoint(m_animBox).Position
        World?.OnPointerReleased(New Vector2(CSng(p.X), CSng(p.Y)))
    End Sub

    ''' <summary>
    ''' Forwards key presses to the world, filtering out auto-repeat.
    ''' </summary>
    Private Sub OnGameKeyDown(sender As Object, e As KeyRoutedEventArgs)
        If Not e.KeyStatus.WasKeyDown Then
            World?.OnKeyDown(e.Key)
        End If
        e.Handled = True
    End Sub

    Private Sub OnGameKeyUp(sender As Object, e As KeyRoutedEventArgs)
        World?.OnKeyUp(e.Key)
        e.Handled = True
    End Sub

    ''' <summary>
    ''' Detaches the canvas so its render thread and GPU resources are released.
    ''' </summary>
    ''' <summary>
    ''' Tears the game down when the control leaves the tree.
    ''' </summary>
    ''' <remarks>
    ''' Safe to release scene resources here: CanvasAnimatedControl shuts its game
    ''' loop thread down as part of unloading and does not raise its own Unloaded
    ''' event until GameLoopStopped has completed, so no Update or Draw can be in
    ''' flight by the time this runs.
    ''' </remarks>
    Private Sub OnUnloaded(sender As Object, e As RoutedEventArgs)
        ' Breaks the reference-count cycle between the control and its swap chain
        ' panel; without it the control and everything it holds is leaked.
        m_animBox.RemoveFromVisualTree()
        m_treeDraw = Nothing
        m_treeUpdate = Nothing

        ' Release the scenes' GPU and audio resources. Nothing else in the engine
        ' owns a teardown point, so a world that is never torn down here leaks.
        m_world?.Teardown()
        m_world = Nothing
    End Sub

End Class
