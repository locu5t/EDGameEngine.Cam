''' <summary>
''' Mission.
''' </summary>
Public Class Mission
    Implements IMission
    ''' <summary>
    ''' Map blocks.
    ''' </summary>
    Public Property Blocks As List(Of IBlock) Implements IMission.Blocks
    ''' <summary>
    ''' Characters.
    ''' </summary>
    Public Property Characters As List(Of ICharacter) Implements IMission.Characters
    ''' <summary>
    ''' Background music.
    ''' </summary>
    Public Property Music As ResourceId
    ''' <summary>
    ''' Background texture.
    ''' </summary>
    Public Property Background As ResourceId
    ''' <summary>
    ''' Creates and initialises an instance.
    ''' </summary>
    Public Sub New()
        Characters = New List(Of ICharacter)
    End Sub

    Public Sub Start() Implements IUpdateable.Start
        For Each block In Blocks
            block.Start()
        Next
        For Each character In Characters
            character.Start()
        Next
    End Sub
    Public Sub Update() Implements IUpdateable.Update
        For Each block In Blocks
            block.Update()
        Next
        For Each character In Characters
            character.Update()
        Next
    End Sub
    ''' <summary>
    ''' Returns the character with the given name.
    ''' </summary>
    Public Function FindCharacterByName(name As String) As ICharacter
        For Each character In Characters
            If character.Name = name Then
                Return character
            End If
        Next
        Return Nothing
    End Function

End Class
