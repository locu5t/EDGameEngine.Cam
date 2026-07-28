Imports System.Numerics
Imports FarseerPhysics.Dynamics
Imports FarseerPhysics.Factories
Imports Windows.System
''' <summary>
''' [Experimental] World.
''' </summary>
Public Class GameWorld
    ''' <summary>
    ''' The active mission.
    ''' </summary>
    Public Property Mission As IMission
    ''' <summary>
    ''' Physics world.
    ''' </summary>
    Public Property PhysicWorld As World
    ''' <summary>
    ''' [Disabled] Physics world time step.
    ''' </summary>
    Public Property TimeStep As Single = 1 / 50.0F
    ''' <summary>
    ''' Physics world gravity.
    ''' </summary>
    Public Property Gravity As Vector2 = New Vector2(0, 10)
    ''' <summary>
    ''' AI manager.
    ''' </summary>
    Public Property AIManager As AIManager

    Public Sub New()
        AIManager = New AIManager
        AIManager.AIControllers.Add(New RandomMoveAI)
    End Sub
    ''' <summary>
    ''' Starts.
    ''' </summary>
    Public Sub Start()
        PhysicWorld = New World(Gravity)
        For Each block In Mission.Blocks
            If block IsNot Nothing Then
                CreateRectangle(PhysicWorld, block, block.Location, BodyType.Static)
            End If
        Next
        For Each character In Mission.Characters
            If character IsNot Nothing Then
                CreateRectangle(PhysicWorld, character, character.Location, BodyType.Dynamic)
            End If
        Next
        Mission.Start()
        AIManager.Start(Mission)
    End Sub
    ''' <summary>
    ''' Updates.
    ''' </summary>
    Public Sub Update()
        Static Last As Date = Date.Now
        Dim steping As Single = CSng(Date.Now.Subtract(Last).TotalMilliseconds / 1000)
        PhysicWorld.Step(steping)
        Last = Date.Now

        Mission.Update()
        AIManager.Update(Mission)
    End Sub
    ''' <summary>
    ''' [Experimental] Key test.
    ''' </summary>
    Public Sub KeyDown(key As Char)
        Dim player As ICharacter = Mission.Characters.First
        Dim body As Body = player.Collide.Body
        Select Case key
            Case CChar("W")
                player.AbilityManager.FindAbilityByName("Jump").Release(player)
            Case CChar("S")
                'player.AbilityManager.FindAbilityByName("Jump").Release(player)
            Case CChar("A")
                player.AbilityManager.FindAbilityByName("MoveLeft").Release(player)
            Case CChar("D")
                player.AbilityManager.FindAbilityByName("MoveRight").Release(player)
        End Select
        If body.LinearVelocity.X > 2 Then
            body.LinearVelocity = New Vector2(2, body.LinearVelocity.Y)
        End If
        If body.LinearVelocity.X < -2 Then
            body.LinearVelocity = New Vector2(-2, body.LinearVelocity.Y)
        End If
        If body.LinearVelocity.Y < -10 Then
            body.LinearVelocity = New Vector2(body.LinearVelocity.X, -10)
        End If

    End Sub

    ''' <summary>
    ''' Creates a rectangular physics body.
    ''' </summary>
    Private Sub CreateRectangle(world As World, target As ICollision, loc As Vector2, t As BodyType, Optional r As Single = 0)
        Dim w As Single = CSng(target.Collide.Rect.Width)
        Dim h As Single = CSng(target.Collide.Rect.Height)
        target.Collide.Body = BodyFactory.CreateRectangle(world, w, h, 1.0F, loc, r, t)
        target.Collide.Body.Friction = 0.5F
        target.Collide.Body.SleepingAllowed = False
        target.Collide.Body.FixedRotation = True
    End Sub

End Class
