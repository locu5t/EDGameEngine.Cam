''' <summary>
''' Base contract for media components such as animation and audio.
''' </summary>
Public Interface IMedia
    Inherits IGameComponent
    ''' <summary>
    ''' Plays.
    ''' </summary>
    Sub Play()
    ''' <summary>
    ''' Stops.
    ''' </summary>
    Sub [Stop]()
    ''' <summary>
    ''' Pauses.
    ''' </summary>
    Sub Pause()
End Interface
