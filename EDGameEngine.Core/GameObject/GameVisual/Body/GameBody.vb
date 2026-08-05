''' <summary>
''' Base class for visual game bodies.
''' </summary>
Public MustInherit Class GameBody
    Inherits GameVisualBase
    Implements IGameBody
    ''' <summary>
    ''' Shared <see cref="Random"/> instance.
    ''' </summary>
    Public Shared Property Rnd As New Random

    Public Overrides Sub Start()
        StartEx()
        GameComponents.Start()
    End Sub
    Public Overrides Sub Update()
        UpdateEx()
        GameComponents.Update()
    End Sub

    Public MustOverride Sub StartEx()
    Public MustOverride Sub UpdateEx()

End Class
