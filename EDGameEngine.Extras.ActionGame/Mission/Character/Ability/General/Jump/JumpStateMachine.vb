''' <summary>
''' Describes how the jump state affects vertical velocity.
''' Short hop: standing -> hold jump for at most <see cref="MinFlyTime"/> -> release.
''' Medium jump: standing -> hold jump for longer than <see cref="MinFlyTime"/> but less than <see cref="MaxFlyTimeCountDown"/> -> release.
''' Long jump: standing -> hold jump for at least <see cref="MinFlyTime"/> -> release.
''' Multi-jump: when <see cref="MaxJumpCombo"/> is greater than 1, standing -> hold jump -> release before landing -> hold jump again before landing; once <see cref="JumpCombo"/> reaches <see cref="MaxJumpCombo"/> further presses are ignored until landing.
''' </summary>
''' <typeparam name="TCharacter">The character this jump state belongs to. Giving each character type its own Shared fields lets different characters jump differently.</typeparam>
Public Structure JumpStateMachine(Of TCharacter)
    ''' <summary>
    ''' Whether the jump button is currently held. Synchronised with keyboard or touch input.
    ''' </summary>
    Dim IsJumpButtonPressing As Boolean
    ''' <summary>
    ''' Whether the jump button was held last tick. Synchronised with keyboard or touch input.
    ''' </summary>
    Dim WasJumpButtonPressed As Boolean
    ''' <summary>
    ''' Which consecutive jump is in progress; 0 when not jumping.
    ''' </summary>
    Dim JumpCombo As Integer
    ''' <summary>
    ''' Current vertical velocity. Synchronised with the physics engine.
    ''' </summary>
    Dim VelocityY As Single
    ''' <summary>
    ''' Previous vertical velocity, mostly used to detect rest.
    ''' </summary>
    Dim LastVelocityY As Single
    ''' <summary>
    ''' Countdown for the minimum constant-speed ascent. -1 when not running; counts down from <see cref="MinFlyTime"/> to 0.
    ''' </summary>
    Dim MinFlyTimeCountDown As Integer
    ''' <summary>
    ''' Countdown for the maximum constant-speed ascent. -1 when not running; counts down from <see cref="MaxFlyTime"/> to 0.
    ''' </summary>
    Dim MaxFlyTimeCountDown As Integer

#Region "Jump ability"
    ''' <summary>
    ''' How many consecutive jumps this <typeparamref name="TCharacter"/> can perform.
    ''' </summary>
    Shared MaxJumpCombo As Integer = 3
    ''' <summary>
    ''' The constant upward speed of this <typeparamref name="TCharacter"/> while jumping. The y axis points down, so only negative values are meaningful.
    ''' </summary>
    Shared JumpStartVelocityY As Single = -5.0F
    ''' <summary>
    ''' The minimum constant-speed ascent time for this <typeparamref name="TCharacter"/>.
    ''' </summary>
    Shared MinFlyTime As Integer = 30
    ''' <summary>
    ''' The maximum constant-speed ascent time for this <typeparamref name="TCharacter"/>.
    ''' </summary>
    Shared MaxFlyTime As Integer = 120
#End Region
    ''' <summary>
    ''' Initialises the jump state.
    ''' </summary>
    Public Sub Initialize()
        MaxFlyTimeCountDown = -1
        MinFlyTimeCountDown = -1
    End Sub
End Structure
