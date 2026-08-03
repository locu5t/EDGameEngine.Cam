''' <summary>
''' Obsolete alias for <see cref="StrokePainterModel"/>.
''' </summary>
''' <remarks>
''' The "FastAI" name described an implementation detail - a fast path inside the old
''' <c>DrawingManager</c> that has since been replaced - rather than what the type
''' does. It is kept as a thin subclass so existing code and samples continue to
''' compile against the previous name.
''' </remarks>
<Obsolete("Renamed to StrokePainterModel. This alias will be removed in a future release.")>
Public Class AutoDrawByFastAIModel
    Inherits StrokePainterModel
End Class
