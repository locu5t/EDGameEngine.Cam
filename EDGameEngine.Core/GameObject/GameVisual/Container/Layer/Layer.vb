Imports Microsoft.UI
Imports System.Numerics
Imports EDGameEngine.Core
Imports Windows.Graphics.Effects
Imports Windows.UI
''' <summary>
''' Layer.
''' </summary>
Public Class Layer
    Inherits GameVisualBase
    Implements ILayer
    Public Overridable Property GameBodys As New List(Of IGameBody) Implements ILayer.GameBodys
    Public Overridable Property Background As Color = Colors.Transparent Implements ILayer.Background

    Public Overrides Sub Start()
        For Each body In GameBodys
            body.Start()
        Next
        GameComponents.Start()
    End Sub
    Public Overrides Sub Update()
        For Each body In GameBodys
            body.Update()
        Next
        GameComponents.Update()
    End Sub
End Class
