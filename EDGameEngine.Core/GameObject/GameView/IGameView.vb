''' <summary>
''' The view for a game model.
''' </summary>
Public Interface IGameView
    Inherits IGameObject
    ''' <summary>
    ''' Whether bitmap caching is allowed.
    ''' </summary>
    Property CacheAllowed As Boolean
    ''' <summary>
    ''' The visual this view is attached to.
    ''' </summary>
    Property GameVisual As IGameVisual
    ''' <summary>
    ''' Attaches this view to the given <see cref="IGameVisual"/>.
    ''' </summary>
    Sub AttachToGameVisual(target As IGameVisual)
End Interface
