Imports EDGameEngine.Core
''' <summary>
''' Base class for visual game objects.
''' </summary>
Public MustInherit Class GameVisualBase
    Implements IGameVisual

    Public Overridable Property Transform As Transform = Transform.Normal Implements IGameVisual.Transform
    Public Overridable Property Appearance As Appearance = Appearance.Normal Implements IGameVisual.Appearance
    Public Overridable Property GameComponents As GameComponents = New GameComponents(Me) Implements IGameVisual.GameComponents
    Public Overridable Property Presenter As IGameView Implements IGameVisual.Presenter
    Public Overridable Property Scene As IScene Implements IGameVisual.Scene
    Public Overridable Property Rect As Rect Implements IGameVisual.Rect

    Public Sub AttachGameView(view As IGameView) Implements IGameVisual.AttachGameView
        'Detach the previous view
        If Me.Presenter IsNot Nothing Then
            Me.Presenter.GameVisual = Nothing

            ' Release the outgoing view's resources. Views such as AutoDrawView own
            ' GPU render targets; without this, replacing a view leaked them for the
            ' lifetime of the process. Detaching is the only point at which the
            ' engine can know a view is finished with.
            TryCast(Me.Presenter, IDisposable)?.Dispose()
        End If
        'Attach the new view
        Me.Presenter = view
        If view IsNot Nothing Then
            view.GameVisual = Me
        End If
    End Sub

    Public MustOverride Sub Start() Implements IGameObject.Start
    Public MustOverride Sub Update() Implements IGameObject.Update

End Class
