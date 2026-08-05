Imports Windows.System

''' <summary>
''' Describes the current keyboard state.
''' </summary>
Public Class KeyboardDescription

    ' VirtualKey values run from 0 to 255, so a fixed 256-entry table covers every
    ' key without bounds arithmetic at the call site.
    Private Const KeyCount As Integer = 256

    ''' <summary>
    ''' Which keys are currently held, indexed by <see cref="VirtualKey"/>.
    ''' </summary>
    Public Property KeyStatus As Boolean()

    ''' <summary>
    ''' Raised when a key is pressed.
    ''' </summary>
    Public Event KeyDown(ByVal keyCode As VirtualKey)

    ''' <summary>
    ''' Raised when a key is released.
    ''' </summary>
    Public Event KeyUp(ByVal keyCode As VirtualKey)

    ''' <summary>
    ''' Creates and initialises an instance.
    ''' </summary>
    Public Sub New()
        KeyStatus = New Boolean(KeyCount - 1) {}
    End Sub

    ''' <summary>
    ''' Returns whether the given key is currently held.
    ''' </summary>
    ''' <remarks>
    ''' Prefer this over indexing <see cref="KeyStatus"/> directly: it performs the
    ''' <see cref="VirtualKey"/> to index conversion that Option Strict On requires,
    ''' and it ignores keys outside the table rather than throwing.
    ''' </remarks>
    Public Function IsKeyDown(ByVal keyCode As VirtualKey) As Boolean
        Dim index = CInt(keyCode)
        Return index >= 0 AndAlso index < KeyCount AndAlso KeyStatus(index)
    End Function

    ''' <summary>
    ''' Raises the key-down event.
    ''' </summary>
    Public Sub RaiseKeyDown(ByVal keyCode As VirtualKey)
        SetKeyState(keyCode, True)
        RaiseEvent KeyDown(keyCode)
    End Sub

    ''' <summary>
    ''' Raises the key-up event.
    ''' </summary>
    Public Sub RaiseKeyUp(ByVal keyCode As VirtualKey)
        SetKeyState(keyCode, False)
        RaiseEvent KeyUp(keyCode)
    End Sub

    Private Sub SetKeyState(ByVal keyCode As VirtualKey, ByVal isDown As Boolean)
        ' Guard the write: the original indexed KeyStatus with the raw VirtualKey,
        ' which threw IndexOutOfRangeException for any key above 255.
        Dim index = CInt(keyCode)
        If index >= 0 AndAlso index < KeyCount Then
            KeyStatus(index) = isDown
        End If
    End Sub

End Class
