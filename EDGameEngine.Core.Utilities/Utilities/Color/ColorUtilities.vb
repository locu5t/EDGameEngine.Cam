Imports System.Numerics
Imports Windows.UI
''' <summary>
''' Colour helpers.
''' </summary>
Public Class ColorUtilities
    Public Shared Rnd As New Random
    ''' <summary>
    ''' Creates a <see cref="Color"/> from single-precision RGB components.
    ''' </summary>
    Public Shared Function CreateFromScRGB(r As Single, g As Single, b As Single) As Color
        Return Color.FromArgb(255, CByte(255 * r), CByte(255 * g), CByte(255 * b))
    End Function
    ''' <summary>
    ''' Returns the average of a set of colours.
    ''' </summary>
    Public Shared Function GetAverageColor(colors As IEnumerable(Of Color)) As Color
        Dim result As Color
        Dim a As Integer = CInt(colors.Sum(Function(c As Color) c.A) / colors.Count)
        Dim r As Integer = CInt(colors.Sum(Function(c As Color) c.R) / colors.Count)
        Dim g As Integer = CInt(colors.Sum(Function(c As Color) c.G) / colors.Count)
        Dim b As Integer = CInt(colors.Sum(Function(c As Color) c.B) / colors.Count)
        result = Color.FromArgb(CByte(a), CByte(r), CByte(g), CByte(b))
        Return result
    End Function
    ''' <summary>
    ''' Returns the average of two colours.
    ''' </summary>
    Public Shared Function GetAverageColor(color1 As Color, color2 As Color) As Color
        Dim result As Color
        Dim a As Integer = CInt((CInt(color1.A) + CInt(color2.A)) / 2)
        Dim r As Integer = CInt((CInt(color1.R) + CInt(color2.R)) / 2)
        Dim g As Integer = CInt((CInt(color1.G) + CInt(color2.G)) / 2)
        Dim b As Integer = CInt((CInt(color1.B) + CInt(color2.B)) / 2)
        result = Color.FromArgb(CByte(a), CByte(r), CByte(g), CByte(b))
        Return result
    End Function
    ''' <summary>
    ''' Returns how similar two colours are.
    ''' </summary>
    Public Shared Function GetColorSimilarity(color1 As Color, color2 As Color) As Single
        Dim result As Single = 0
        Dim vec1 As New Vector3(color1.R, color1.G, color1.B)
        Dim vec2 As New Vector3(color2.R, color2.G, color2.B)
        result = 1 / (1 + (vec1 - vec2).LengthSquared)
        Return result
    End Function
    ''' <summary> 
    ''' Returns the greyscale value of a colour.
    ''' </summary> 
    Public Shared Function GetGrayOfColor(color As Color) As Integer
        Dim mid, r, g, b As Integer
        r = color.R
        g = color.G
        b = color.B
        mid = CInt((r + g + b) / 3)
        Return mid
    End Function
    ''' <summary>
    ''' Returns a random colour.
    ''' </summary>
    Public Shared Function GetRandomColor() As Color
        Return Color.FromArgb(CByte(Rnd.Next(1, 256)), CByte(Rnd.Next(0, 256))， CByte(Rnd.Next(0, 256))， CByte(Rnd.Next(0, 256)))
    End Function
    ''' <summary>
    ''' Returns a random opaque colour.
    ''' </summary>
    Public Shared Function GetRandomRGB() As Color
        Return Color.FromArgb(255, CByte(Rnd.Next(0, 256))， CByte(Rnd.Next(0, 256))， CByte(Rnd.Next(0, 256)))
    End Function
End Class

