''' <summary>
''' A geometric primitive in the game world.
''' </summary>
Public Interface IGeometry
    Inherits IGameBody
    Property Fill As FillStyle
    Property Border As BorderStyle
End Interface
