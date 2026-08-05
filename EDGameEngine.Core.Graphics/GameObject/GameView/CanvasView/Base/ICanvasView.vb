Imports Microsoft.Graphics.Canvas
''' <summary>
''' A view rendered by Win2D.
''' </summary>
Public Interface ICanvasView
    Inherits IGameView
    ''' <summary>
    ''' Bitmap cache.
    ''' </summary>
    Property Cache As CanvasBitmap
    ''' <summary>
    ''' Drawing command list.
    ''' </summary>
    Property CommandList As CanvasCommandList
    ''' <summary>
    ''' Pre-draw pass.
    ''' </summary>
    Sub BeginDraw(session As CanvasDrawingSession)
    ''' <summary>
    ''' Draws.
    ''' </summary>
    Sub OnDraw(session As CanvasDrawingSession)
End Interface
