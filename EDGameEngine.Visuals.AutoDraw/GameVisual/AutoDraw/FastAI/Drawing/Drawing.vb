Imports System.Numerics
Imports Windows.UI
''' <summary>
''' Line drawing.
''' </summary>
Public Class Drawing
    ''' <summary>
    ''' Lines.
    ''' </summary>
    Public Property Lines As New List(Of Line)
    ''' <summary>
    ''' Brush size.
    ''' </summary>
    Public Property PenSize As Single = 1
    ''' <summary>
    ''' Brush alpha channel.
    ''' </summary>
    Public Property PenAlpha As Integer = 255
    ''' <summary>
    ''' Layer index.
    ''' </summary>
    Public Property LayerIndex As Integer = 0
    ''' <summary>
    ''' Creates and initialises an instance.
    ''' </summary>
    Public Sub New(pixels As PixelData, split As Integer, index As Integer, Optional mode As ScanMode = ScanMode.Rect, Optional isCheckAround As Boolean = False)
        LayerIndex = index
        Dim temp As Integer = CInt(256 / split)
        For i = 0 To split
            Using tempAI = New SequenceAI(GetImageBolLimit(pixels.Colors, pixels.Width, pixels.Height, CInt(i * temp - temp / 1.6), CInt(i * temp + temp / 1.6)), mode, isCheckAround)
                Lines.AddRange(tempAI.Lines)
            End Using
        Next
        UpdateLinesColor(pixels)
        UpdateLinesIndexAndLocation()
    End Sub
    ''' <summary>
    ''' Returns the lines near the given position.
    ''' </summary>
    Public Function GetLinesByLocation(loc As Vector2, distance As Single) As List(Of Line)
        Dim result As New List(Of Line)
        result.AddRange(Lines.Where(Function(line As Line)
                                        Return line.IsNear(loc, distance)
                                    End Function))
        result.ForEach(Sub(line As Line)
                           Lines.Remove(line)
                       End Sub)
        Return result
    End Function
    ''' <summary>
    ''' Removes noise.
    ''' </summary>
    Public Sub Denoising(Optional amount As Integer = 10)
        Lines.RemoveAll(Function(line As Line)
                            Return line.Points.Count <= amount
                        End Function)
    End Sub

    ''' <summary>
    ''' Updates line sizes.
    ''' </summary>
    Public Sub UpdatePointsSizeOfLine(split As Integer)
        For Each line In Lines
            LineHelper.Resize(line, split)
        Next
    End Sub
    ''' <summary>
    ''' Updates line colours.
    ''' </summary>
    Public Sub UpdatePointsColorOfLine(isAverage As Boolean)
        For Each line In Lines
            line.CalcAverageColor(isAverage)
        Next
    End Sub


    ''' <summary>
    ''' Updates the palette.
    ''' </summary>
    Private Sub UpdateLinesColor(pixels As PixelData)
        For Each line In Lines
            For Each point In line.Points
                point.Color = pixels.Colors(CInt(point.Position.Y) * pixels.Width + CInt(point.Position.X))
            Next
        Next
    End Sub
    ''' <summary>
    ''' Updates the layer index and position of each point.
    ''' </summary>
    Private Sub UpdateLinesIndexAndLocation()
        For Each line In Lines
            line.UpdateLayerIndex(Me.LayerIndex)
            line.CalcLocation()
        Next
        Lines.RemoveAll(Function(line)
                            Return line.Points.Count = 0
                        End Function)
    End Sub

    ''' <summary>
    ''' Returns a thresholded range from the given colour array.
    ''' </summary>
    Private Shared Function GetImageBolLimit(rawColors As Color(), w As Integer, h As Integer, Optional lower As Integer = 128, Optional upper As Integer = 129) As Integer(,)
        Dim result(w - 1, h - 1) As Integer
        For i = 0 To w - 1
            For j = 0 To h - 1
                Dim temp As Integer = GetColorAverage(rawColors(CInt(w * j + i)))
                result(i, j) = If(temp >= lower AndAlso temp <= upper, 1, 0)
            Next
        Next
        Return result
    End Function
    ''' <summary> 
    ''' Returns the mean of a colour's RGB channels.
    ''' </summary> 
    Private Shared Function GetColorAverage(col As Color) As Integer
        Return CInt((CInt(col.R) + CInt(col.G) + CInt(col.B)) / 3)
    End Function
End Class
