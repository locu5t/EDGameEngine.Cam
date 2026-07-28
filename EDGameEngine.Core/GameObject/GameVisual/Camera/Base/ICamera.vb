Imports System.Numerics
Imports EDGameEngine.Core
''' <summary>
''' A scene camera.
''' </summary>
Public Interface ICamera
    Inherits IGameBody
    ''' <summary>
    ''' Camera position.
    ''' </summary>
    Property Position As Vector2
End Interface
