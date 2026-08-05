''' <summary>
''' Render mode.
''' </summary>
Public Enum RenderMode
    ''' <summary>
    ''' Updated asynchronously from the world tick.
    ''' </summary>
    Async = 0
    ''' <summary>
    ''' Updated synchronously with the world tick.
    ''' </summary>
    Sync = 1
End Enum
