Imports EDGameEngine.Visuals
''' <summary>
''' State.
''' </summary>
Public Class State
    ''' <summary>
    ''' Identifier.
    ''' </summary>
    Public Property Id As Integer
    ''' <summary>
    ''' Parent generation.
    ''' </summary>
    Public Property Parent As State
    ''' <summary>
    ''' Child generation.
    ''' </summary>
    Public Property Children As List(Of State)
    ''' <summary>
    ''' Generation number.
    ''' </summary>
    Public Property Generation As Integer

    ''' <summary>
    ''' Creates and initialises an instance.
    ''' </summary>
    Public Sub New(id As Integer, parent As State, generation As Integer)
        Me.Id = id
        Me.Parent = parent
        Me.Generation = generation
        Me.Children = New List(Of State)
    End Sub
End Class
