Imports Microsoft.Graphics.Canvas
''' <summary>
''' Implemented by objects that expose a Win2D resource creator.
''' </summary>
Public Interface IObjectWithResourceCreator
    ''' <summary>
    ''' Win2D graphics resource creator.
    ''' </summary>
    Property ResourceCreator As ICanvasResourceCreator
End Interface
