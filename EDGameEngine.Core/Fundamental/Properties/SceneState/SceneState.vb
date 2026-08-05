''' <summary>
''' Describes the current state of a scene.
''' </summary>
Public Enum SceneState
    ''' <summary>
    ''' Waiting to initialise.
    ''' </summary>
    Wait
    ''' <summary>
    ''' Initialising.
    ''' </summary>
    Initialize
    ''' <summary>
    ''' Paused.
    ''' </summary>
    Pause
    ''' <summary>
    ''' Running.
    ''' </summary>
    [Loop]
End Enum
