''' <summary>
''' Base class for game resources.
''' </summary>
Public MustInherit Class GameResourceBase(Of TResourceId, TResource)
    Implements IGameResource(Of TResourceId, TResource)
    Protected Resources As New Dictionary(Of TResourceId, TResource)
    ''' <summary>
    ''' Adds a resource.
    ''' </summary>
    Public MustOverride Function Add(id As TResourceId, fileName As String) As Task Implements IGameResource(Of TResourceId, TResource).Add
    ''' <summary>
    ''' Returns the requested resource.
    ''' </summary>
    Public Function GetResource(id As TResourceId) As TResource Implements IGameResource(Of TResourceId, TResource).GetResource
        Return Resources(id)
    End Function
    ''' <summary>
    ''' Releases the resources.
    ''' </summary>
    Public Sub Dispose() Implements IDisposable.Dispose
        Resources.Clear()
    End Sub
End Class
