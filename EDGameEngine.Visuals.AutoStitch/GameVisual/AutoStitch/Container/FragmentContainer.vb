Imports System.Numerics
''' <summary>
''' Fragment container.
''' </summary>
Public Class FragmentContainer
    ''' <summary>
    ''' Fragments.
    ''' </summary>
    Public Property Fragments As New List(Of Fragment)
    ''' <summary>
    ''' Container map.
    ''' </summary>
    Public Map As FragmentContainerMap
    Public Sub New(MapX As Integer, MapY As Integer)
        Map = New FragmentContainerMap(MapX, MapY)
    End Sub
    ''' <summary>
    ''' Adds a fragment.
    ''' </summary>
    Public Sub Add(fragment As Fragment, x As Integer, y As Integer)
        Fragments.Add(fragment)
        fragment.Location = New Vector2(x, y)
        Map.Value(x, y) = True
    End Sub
    ''' <summary>
    ''' Removes a fragment.
    ''' </summary>
    Public Sub Remove(fragment As Fragment, x As Integer, y As Integer)
        Fragments.Remove(fragment)
        fragment.Location = New Vector2(0, 0)
        Map.Value(x, y) = False
    End Sub
    ''' <summary>
    ''' Moves the fragment at the given position into another container.
    ''' </summary>
    Public Sub MoveTo(ByRef target As FragmentContainer, x As Integer, y As Integer)
        For Each scrip In Fragments
            If scrip.Location.X = x And scrip.Location.Y = y Then
                scrip.Location = New Vector2(0, 0)
                Map.Value(x, y) = False
                Fragments.Remove(scrip)
                target.Add(scrip, x, y)
                Exit For
            End If
        Next
    End Sub
End Class
