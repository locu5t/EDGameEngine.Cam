Imports EDGameEngine.Core
Imports System.IO
Imports System.Threading.Tasks
Imports Vortice.Multimedia
Imports Vortice.XAudio2

''' <summary>
''' Sound-effect component backed by XAudio2.
''' </summary>
''' <remarks>
''' <para>
''' Migration notes. This component previously used SharpDX.XAudio2, which was
''' archived in 2019 and no longer receives servicing. It now uses Vortice.Windows,
''' the maintained successor with an equivalent binding surface.
''' </para>
''' <para>
''' Asset loading no longer goes through <c>Package.Current.InstalledLocation</c>.
''' That API throws for unpackaged apps, which WinUI 3 fully supports, so files are
''' resolved relative to <see cref="AppContext.BaseDirectory"/> instead. That works
''' identically for packaged and unpackaged deployments.
''' </para>
''' </remarks>
Public NotInheritable Class Audio
    Implements IAudio, IDisposable

    ' The XAudio2 engine and mastering voice are process-wide and expensive to
    ' create, so they are shared by every Audio instance. Creation is guarded
    ' because components may be constructed from multiple threads during scene load.
    Private Shared ReadOnly s_deviceLock As New Object()
    Private Shared s_device As IXAudio2
    Private Shared s_masteringVoice As IXAudio2MasteringVoice

    Private m_voice As IXAudio2SourceVoice
    Private m_buffer As AudioBuffer
    Private m_disposed As Boolean

    ''' <summary>
    ''' Gets the component type discriminator.
    ''' </summary>
    Public Property ComponentType As ComponentType = ComponentType.Audio Implements IGameComponent.ComponentType

    ''' <summary>
    ''' Gets or sets the visual this component is attached to.
    ''' </summary>
    Public Property Target As IGameVisual Implements IGameComponent.Target

    ''' <summary>
    ''' Gets or sets the path of the sound file, relative to the app directory.
    ''' </summary>
    Public Property AudioFileName As String

    ''' <summary>
    ''' Gets the shared XAudio2 device, creating it on first use.
    ''' </summary>
    Public Shared ReadOnly Property Device As IXAudio2
        Get
            EnsureDevice()
            Return s_device
        End Get
    End Property

    ''' <summary>
    ''' Gets the source voice used to play this sound, if it has been loaded.
    ''' </summary>
    Public ReadOnly Property Voice As IXAudio2SourceVoice
        Get
            Return m_voice
        End Get
    End Property

    Private Shared Sub EnsureDevice()
        If s_device IsNot Nothing Then
            Return
        End If

        SyncLock s_deviceLock
            If s_device IsNot Nothing Then
                Return
            End If

            Dim device = XAudio2.XAudio2Create()
            device.StartEngine()

            ' The mastering voice must outlive every source voice, so it is held in a
            ' field. The original code dropped it into a local, leaving it eligible
            ' for collection while sounds were still playing.
            s_masteringVoice = device.CreateMasteringVoice()
            s_device = device
        End SyncLock
    End Sub

    ''' <summary>
    ''' Plays the sound at full volume.
    ''' </summary>
    Public Sub Play() Implements IMedia.Play
        Play(1.0F)
    End Sub

    ''' <summary>
    ''' Plays the sound at the given volume.
    ''' </summary>
    Public Sub Play(Optional volume As Single = 1.0F)
        If m_voice Is Nothing OrElse m_buffer Is Nothing Then
            Return
        End If

        m_voice.Stop()
        LoadBuffer()
        m_voice.SetVolume(volume)
        m_voice.Start()
    End Sub

    ''' <summary>
    ''' Pauses playback.
    ''' </summary>
    Public Sub Pause() Implements IMedia.Pause
        ' XAudio2 has no distinct pause: stopping a source voice without flushing its
        ' buffers leaves the play cursor in place, so Start resumes where it left off.
        m_voice?.Stop()
    End Sub

    ''' <summary>
    ''' Stops playback and rewinds.
    ''' </summary>
    Public Sub [Stop]() Implements IMedia.Stop
        If m_voice Is Nothing Then
            Return
        End If

        m_voice.Stop()
        m_voice.FlushSourceBuffers()
    End Sub

    ''' <summary>
    ''' Loads the configured audio file.
    ''' </summary>
    Public Async Sub Start() Implements IGameObject.Start
        Await LoadFileAsync(AudioFileName).ConfigureAwait(False)
    End Sub

    ''' <summary>
    ''' No per-frame work is required for audio playback.
    ''' </summary>
    Public Sub Update() Implements IGameObject.Update
    End Sub

    ''' <summary>
    ''' Loads a sound file and prepares a source voice for it.
    ''' </summary>
    ''' <returns><see langword="True"/> if the file was loaded successfully.</returns>
    Public Async Function LoadFileAsync(fileName As String) As Task(Of Boolean)
        If String.IsNullOrWhiteSpace(fileName) Then
            Return False
        End If

        Try
            m_voice = Await CreateVoiceFromFileAsync(fileName).ConfigureAwait(False)
            Return m_voice IsNot Nothing
        Catch ex As Exception When TypeOf ex Is IOException OrElse
                                   TypeOf ex Is UnauthorizedAccessException OrElse
                                   TypeOf ex Is InvalidDataException
            ' A missing or malformed sound file should not take the game down; the
            ' component simply stays silent. The original code swallowed *every*
            ' exception here, including out-of-memory and cancellation.
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Reads a wave file from disk and creates a matching source voice.
    ''' </summary>
    ''' <remarks>
    ''' SharpDX had a <c>SoundStream</c> helper that parsed the RIFF container and
    ''' handed back a format plus a data stream. Vortice deliberately does not port
    ''' it - it is a file-format concern, not a DirectX binding - so the container is
    ''' parsed here by <see cref="WaveFile"/>.
    ''' </remarks>
    Private Async Function CreateVoiceFromFileAsync(fileName As String) As Task(Of IXAudio2SourceVoice)
        EnsureDevice()

        Dim fullPath = Path.Combine(AppContext.BaseDirectory, fileName)

        ' Read the whole clip into memory: sound effects are small and this keeps the
        ' file handle from outliving the call.
        Dim bytes = Await File.ReadAllBytesAsync(fullPath).ConfigureAwait(False)

        Dim wave = WaveFile.Parse(bytes)

        ' AudioBuffer(Byte()) copies into unmanaged memory it owns, so the managed
        ' array does not have to be pinned or kept alive.
        m_buffer = New AudioBuffer(wave.Data, BufferFlags.EndOfStream)

        Return s_device.CreateSourceVoice(wave.Format, True)
    End Function

    ''' <summary>
    ''' Requeues the decoded buffer so the clip can be replayed.
    ''' </summary>
    Private Sub LoadBuffer()
        If m_voice Is Nothing OrElse m_buffer Is Nothing Then
            Return
        End If

        m_voice.FlushSourceBuffers()

        ' No decoded-packet info: that is an xWMA concern and these are plain PCM
        ' wave files. The cast is required because SubmitSourceBuffer is overloaded
        ' on UInteger() and BufferWma?, so a bare Nothing is ambiguous.
        m_voice.SubmitSourceBuffer(m_buffer, CType(Nothing, UInteger()))
    End Sub

    ''' <summary>
    ''' Releases the source voice and decoded buffer.
    ''' </summary>
    Public Sub Dispose() Implements IDisposable.Dispose
        ' The original implementation carried a finalizer and an inverted
        ' `If Not disposing Then Return` guard, which meant the finalizer path did
        ' nothing while still forcing every instance onto the finalizer queue. This
        ' type owns only IDisposable members, so the correct pattern is a plain
        ' Dispose with no finalizer at all.
        If m_disposed Then
            Return
        End If

        m_disposed = True

        If m_voice IsNot Nothing Then
            m_voice.Stop()
            m_voice.DestroyVoice()
            m_voice.Dispose()
            m_voice = Nothing
        End If

        m_buffer?.Dispose()
        m_buffer = Nothing
    End Sub

End Class
