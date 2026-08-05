Imports System.Buffers.Binary
Imports System.IO
Imports Vortice.Multimedia

''' <summary>
''' Minimal RIFF/WAVE container parser: pulls the format header and PCM payload out
''' of a <c>.wav</c> file.
''' </summary>
''' <remarks>
''' <para>
''' SharpDX shipped a <c>SoundStream</c> class that did this. Vortice.Windows
''' deliberately does not port it, since parsing a file container is not a DirectX
''' binding concern, so the engine supplies its own.
''' </para>
''' <para>
''' Handles the two layouts that actually turn up in practice: canonical 44-byte PCM
''' headers, and files with extra chunks (<c>LIST</c>, <c>fact</c>, metadata) between
''' <c>fmt </c> and <c>data</c> - which the naive "skip 44 bytes" approach silently
''' corrupts. <c>WAVE_FORMAT_EXTENSIBLE</c> is unwrapped to its underlying format tag.
''' </para>
''' </remarks>
Friend NotInheritable Class WaveFile

    ' Chunk and format identifiers, little-endian ASCII read as UInt32.
    Private Const RiffId As UInteger = &H46464952UI    ' "RIFF"
    Private Const WaveId As UInteger = &H45564157UI    ' "WAVE"
    Private Const FmtId As UInteger = &H20746D66UI     ' "fmt "
    Private Const DataId As UInteger = &H61746164UI    ' "data"

    ' WAVE_FORMAT_EXTENSIBLE. Written as the negative Short it actually is: 0xFFFE
    ' does not fit a signed 16-bit literal, and `&HFFFES` is rejected by the compiler.
    Private Const FormatExtensible As Short = -2S

    ''' <summary>
    ''' Format description of the clip.
    ''' </summary>
    Public ReadOnly Property Format As WaveFormat

    ''' <summary>
    ''' Raw sample bytes from the <c>data</c> chunk.
    ''' </summary>
    Public ReadOnly Property Data As Byte()

    Private Sub New(format As WaveFormat, data As Byte())
        Me.Format = format
        Me.Data = data
    End Sub

    ''' <summary>
    ''' Parses a WAVE file held in memory.
    ''' </summary>
    ''' <exception cref="InvalidDataException">
    ''' The bytes are not a well-formed RIFF/WAVE file.
    ''' </exception>
    Public Shared Function Parse(bytes As Byte()) As WaveFile
        ArgumentNullException.ThrowIfNull(bytes)

        If bytes.Length < 12 Then
            Throw New InvalidDataException("File is too short to be a RIFF container.")
        End If

        ' Explicitly ReadOnlySpan: VB does not apply the Span -> ReadOnlySpan
        ' widening conversion as freely as C# does when binding method arguments.
        Dim span As ReadOnlySpan(Of Byte) = bytes

        If ReadUInt32(span, 0) <> RiffId Then
            Throw New InvalidDataException("Missing RIFF header.")
        End If

        If ReadUInt32(span, 8) <> WaveId Then
            Throw New InvalidDataException("RIFF container is not a WAVE file.")
        End If

        Dim format As WaveFormat = Nothing
        Dim data As Byte() = Nothing

        ' Walk the chunk list rather than assuming a fixed header size.
        Dim offset = 12
        While offset + 8 <= bytes.Length
            Dim chunkId = ReadUInt32(span, offset)
            Dim chunkSize = CInt(ReadUInt32(span, offset + 4))
            Dim body = offset + 8

            If chunkSize < 0 OrElse body + chunkSize > bytes.Length Then
                ' Truncated final chunk: clamp rather than throw, since some encoders
                ' write a stale size into the last chunk.
                chunkSize = bytes.Length - body
            End If

            If chunkId = FmtId Then
                format = ParseFormatChunk(span.Slice(body, chunkSize))
            ElseIf chunkId = DataId Then
                data = span.Slice(body, chunkSize).ToArray()
            End If

            ' Chunks are word-aligned: an odd size is followed by a pad byte.
            offset = body + chunkSize + (chunkSize And 1)
        End While

        If format Is Nothing Then
            Throw New InvalidDataException("WAVE file has no 'fmt ' chunk.")
        End If

        If data Is Nothing Then
            Throw New InvalidDataException("WAVE file has no 'data' chunk.")
        End If

        Return New WaveFile(format, data)
    End Function

    ''' <summary>
    ''' Builds a <see cref="WaveFormat"/> from the body of a <c>fmt </c> chunk.
    ''' </summary>
    Private Shared Function ParseFormatChunk(chunk As ReadOnlySpan(Of Byte)) As WaveFormat
        If chunk.Length < 16 Then
            Throw New InvalidDataException("'fmt ' chunk is too short.")
        End If

        Dim formatTag = BinaryPrimitives.ReadInt16LittleEndian(chunk.Slice(0, 2))
        Dim channels = BinaryPrimitives.ReadInt16LittleEndian(chunk.Slice(2, 2))
        Dim sampleRate = BinaryPrimitives.ReadInt32LittleEndian(chunk.Slice(4, 4))
        Dim bytesPerSecond = BinaryPrimitives.ReadInt32LittleEndian(chunk.Slice(8, 4))
        Dim blockAlign = BinaryPrimitives.ReadInt16LittleEndian(chunk.Slice(12, 2))
        Dim bitsPerSample = BinaryPrimitives.ReadInt16LittleEndian(chunk.Slice(14, 2))

        ' WAVE_FORMAT_EXTENSIBLE wraps the real tag in the first two bytes of its
        ' SubFormat GUID, 24 bytes into the extension block.
        If formatTag = FormatExtensible AndAlso chunk.Length >= 40 Then
            formatTag = BinaryPrimitives.ReadInt16LittleEndian(chunk.Slice(24, 2))
        End If

        Return WaveFormat.CreateCustomFormat(
            CType(formatTag, WaveFormatEncoding),
            sampleRate,
            channels,
            bytesPerSecond,
            blockAlign,
            bitsPerSample)
    End Function

    Private Shared Function ReadUInt32(span As ReadOnlySpan(Of Byte), offset As Integer) As UInteger
        Return BinaryPrimitives.ReadUInt32LittleEndian(span.Slice(offset, 4))
    End Function

End Class
