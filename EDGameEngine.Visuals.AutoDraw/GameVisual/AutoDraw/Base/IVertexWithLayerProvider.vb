''' <summary>
''' Vertex provider contract.
''' </summary>
Public Interface IVertexWithLayerProvider
    ''' <summary>
    ''' Whether iteration has finished.
    ''' </summary>
    Property IsOver As Boolean
    ''' <summary>
    ''' Returns the next vertex.
    ''' </summary>
    Function NextPoint() As VertexWithLayer
End Interface
