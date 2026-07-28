Imports Microsoft.Graphics.Canvas.Text
''' <summary>
''' Provides preset text formats.
''' </summary>
Public Class TextFormatHelper
    ''' <summary>
    ''' Centre aligned.
    ''' </summary>
    Public Shared Center As New CanvasTextFormat With {
        .VerticalAlignment = CanvasVerticalAlignment.Center,
        .HorizontalAlignment = CanvasHorizontalAlignment.Center}
    ''' <summary>
    ''' Centre aligned, 12pt.
    ''' </summary>
    Public Shared CenterAndSize12 As New CanvasTextFormat With {
        .FontSize = 12,
        .VerticalAlignment = CanvasVerticalAlignment.Center,
        .HorizontalAlignment = CanvasHorizontalAlignment.Center}
End Class
