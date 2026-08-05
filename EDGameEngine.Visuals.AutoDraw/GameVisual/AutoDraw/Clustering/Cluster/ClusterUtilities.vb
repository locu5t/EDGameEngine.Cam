Imports System.Numerics
''' <summary>
''' Shared clustering helpers.
''' </summary>
Public Class ClusterUtilities
    ''' <summary>
    ''' Returns the convex hull of a cluster.
    ''' </summary>
    ''' <param name="cluster"></param>
    Public Shared Sub GetConvexHullOfCluster(cluster As Cluster)
        Dim positions = cluster.Leaves.Select(Of Vector2)(Function(c) c.Position).ToList()

    End Sub

    Public Shared Function CombinedAllCluster(clusters As IEnumerable(Of Cluster)) As Cluster
        Dim first = clusters.First
        For Each cluster In clusters
            Cluster.Combine(first, cluster)
        Next
        Return first.Parent
    End Function
End Class
