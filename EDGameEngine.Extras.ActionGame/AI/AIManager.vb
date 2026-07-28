''' <summary>
''' AI manager.
''' </summary>
Public Class AIManager
    ''' <summary>
    ''' AI controllers.
    ''' </summary>
    Public Property AIControllers As List(Of IAIController)
    ''' <summary>
    ''' Creates and initialises an instance.
    ''' </summary>
    Public Sub New()
        AIControllers = New List(Of IAIController)
    End Sub
    ''' <summary>
    ''' Starts.
    ''' </summary>
    Public Sub Start(mission As IMission)
        For Each controller In AIControllers
            controller.Start(CType(mission, Mission))
        Next
    End Sub
    ''' <summary>
    ''' Updates.
    ''' </summary>
    Public Sub Update(mission As IMission)
        For Each controller In AIControllers
            controller.Update(CType(mission, Mission))
        Next
    End Sub
End Class
