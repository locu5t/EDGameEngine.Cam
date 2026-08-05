''' <summary>
''' Converts a cluster level into lines.
''' </summary>
Public Interface IHierarchyToLinesConverter
    ''' <summary>
    ''' Transform.
    ''' </summary>
    Function Convert(hierarchy As IHierarchy) As List(Of ILine)
End Interface
