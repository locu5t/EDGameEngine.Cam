Imports System.Numerics
''' <summary>
''' Describes the current mouse state.
''' </summary>
Public Class MouseDescription
    ''' <summary>
    ''' Position.
    ''' </summary>
    Public Property Location As Vector2
        Set(value As Vector2)
            m_Location = value
            RaiseEvent MouseChanged(value)
        End Set
        Get
            Return m_Location
        End Get
    End Property
    ''' <summary>
    ''' Whether the left button is down.
    ''' </summary>
    Public Property LeftButton As Boolean
    ''' <summary>
    ''' Whether the right button is down.
    ''' </summary>
    Public Property RightButton As Boolean
    ''' <summary>
    ''' Raised when the mouse moves.
    ''' </summary>
    Public Event MouseChanged(ByVal loc As Vector2)
    ''' <summary>
    ''' Raised when the pointer is pressed.
    ''' </summary>
    Public Event PointerPressed(ByVal loc As Vector2)
    ''' <summary>
    ''' Raised when the pointer is released.
    ''' </summary>
    Public Event PointerReleased(ByVal loc As Vector2)

    Private m_Location As Vector2

    Public Sub OnPointerPressed(ByVal loc As Vector2)
        RaiseEvent PointerPressed(loc)
    End Sub
    Public Sub OnPointerReleased(ByVal loc As Vector2)
        RaiseEvent PointerReleased(loc)
    End Sub
    Public Sub OnPointerMoved(ByVal loc As Vector2)
        Location = loc
    End Sub
End Class
