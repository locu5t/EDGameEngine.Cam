Imports System.Numerics
''' <summary>
''' Appearance.
''' </summary>
Public Class Appearance
    ''' <summary>
    ''' Returns an <see cref="Appearance"/> with default values.
    ''' </summary>
    Public Shared ReadOnly Property Normal As Appearance
        Get
            Return New Appearance(True, 1.0F)
        End Get
    End Property
    ''' <summary>
    ''' Visibility.
    ''' </summary>
    Public Property Visible As Boolean
    ''' <summary>
    ''' Opacity.
    ''' </summary>
    Public Property Opcacity As Single
    ''' <summary>
    ''' Creates and initialises an instance from the given parameters.
    ''' </summary>
    Public Sub New(visible As Boolean, opcacity As Single)
        Me.Visible = visible
        Me.Opcacity = opcacity
    End Sub
End Class
