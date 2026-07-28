Imports System.Numerics
Imports EDGameEngine.Core
Imports Windows.System
''' <summary>
''' Behaviour script that moves an object with the keyboard.
''' </summary>
Public Class KeyControlScript
    Inherits BehaviorBase

    ' Directions matched to KeyArr below; negated when applied so that pressing
    ' Down moves the target down in screen space.
    Private Shared ReadOnly VecArr As Vector2() =
        {New Vector2(0, -1), New Vector2(-1, 0), New Vector2(0, 1), New Vector2(1, 0)}

    Private Shared ReadOnly KeyArr As VirtualKey() =
        {VirtualKey.Down, VirtualKey.Right, VirtualKey.Up, VirtualKey.Left}

    ' Per-key momentum, carried between frames. This was a Static local, which VB
    ' compiles to a hidden instance field; making it an explicit field keeps the same
    ' per-instance lifetime while being visible to readers and to the debugger.
    Private ReadOnly m_speeds As Single() = New Single(3) {}

    Public Property MaxSpeed As Single = 5.0F

    Public Overrides Sub Start()
    End Sub

    Public Overrides Sub Update()
        Dim tempVec As Vector2 = Vector2.Zero

        For i = 0 To KeyArr.Length - 1
            If Scene.Inputs.Keyboard.IsKeyDown(KeyArr(i)) Then
                m_speeds(i) = 1.0F
            Else
                ' Ease back to rest so movement decays instead of stopping dead.
                m_speeds(i) *= 0.96F
            End If

            tempVec += -VecArr(i) * m_speeds(i) * MaxSpeed
        Next

        Target.Transform.Translation += tempVec
    End Sub

End Class
