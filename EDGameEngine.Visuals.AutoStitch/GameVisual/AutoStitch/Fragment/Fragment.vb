Imports System.Numerics
Imports EDGameEngine.Core.Graphics
Imports Microsoft.Graphics.Canvas
''' <summary>
''' A fragment, used to represent and pre-process image pieces.
''' </summary>
Public Class Fragment
    ''' <summary>
    ''' Position.
    ''' </summary>
    Public Property Location As Vector2
    ''' <summary>
    ''' Edge.
    ''' </summary>
    Public Property Border As FragmentBorder
    ''' <summary>
    ''' Image.
    ''' </summary>
    Public Property Image As CanvasBitmap
    ''' <summary>
    ''' Threshold data.
    ''' </summary>
    ''' <returns></returns>
    Public Property ThresholdArray As Integer(,)
    ''' <summary>
    ''' Width.
    ''' </summary>
    Public ReadOnly Property Width As Integer
        Get
            Return CInt(Image.Bounds.Width)
        End Get
    End Property
    ''' <summary>
    ''' Height.
    ''' </summary>
    Public ReadOnly Property Height As Integer
        Get
            Return CInt(Image.Bounds.Height)
        End Get
    End Property

    Public Property SplitNum As Integer = 127
    Public Sub New(image As CanvasBitmap)
        Me.Image = image
        ThresholdArray = BitmapPixelHelper.GetImageBol(Me.Image, SplitNum)
        Border = New FragmentBorder(ThresholdArray)
    End Sub
End Class
