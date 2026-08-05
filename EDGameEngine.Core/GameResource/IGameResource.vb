''' <summary>
''' Game resource contract.
''' </summary>
Public Interface IGameResource(Of TResourceId, TResource)
    Inherits IDisposable
    ''' <summary>
    ''' Adds a resource.
    ''' </summary>
    Function Add(id As TResourceId, fileName As String) As Task
    ''' <summary>
    ''' Returns the requested resource.
    ''' </summary>
    Function GetResource(id As TResourceId) As TResource
End Interface
