''' <summary>
''' Level contract.
''' </summary>
Public Interface IHierarchy
    ''' <summary>
    ''' Clusters.
    ''' </summary>
    Property Clusters As List(Of Cluster)
    ''' <summary>
    ''' Layer level.
    ''' </summary>
    Property Rank As Integer
    ''' <summary>
    ''' Spawns.
    ''' </summary>
    Function Generate() As IHierarchy
End Interface
