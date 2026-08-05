Imports Microsoft.Graphics.Canvas
''' <summary>
''' Sprite.
''' </summary>
Public Interface ISprite
    Inherits IGameBody
    ''' <summary>
    ''' Texture.
    ''' </summary>
    Property Image As CanvasBitmap
End Interface
