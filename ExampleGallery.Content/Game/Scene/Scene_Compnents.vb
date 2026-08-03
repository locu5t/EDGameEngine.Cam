Imports System.Numerics
Imports EDGameEngine.Components
Imports EDGameEngine.Components.Behavior
Imports EDGameEngine.Components.Effect
Imports EDGameEngine.Components.Audio
Imports EDGameEngine.Core
Imports EDGameEngine.Core.Graphics
Imports EDGameEngine.Core.UI
Imports EDGameEngine.Visuals
Imports Microsoft.Graphics.Canvas
Imports Windows.UI

Public Class Scene_Compnents
    Inherits SceneWithUI
    Public Property Id As Integer
    Public Sub New(world As WorldWithUI, WindowSize As Size, id As Integer)
        MyBase.New(world, WindowSize)
        Me.Id = id
    End Sub

    Protected Overrides Sub CreateObject()
        Select Case Id
            Case 1000 'Gaussian blur
                Dim image As ICanvasImage = ImageResource.GetResource(ImageResourceId.Scenery_Anime)
                Dim tempModel As New Sprite() With {.Image = CType(image, CanvasBitmap)}
                tempModel.GameComponents.Effects.Add(New GaussianBlurEffect)
                tempModel.GameComponents.Behaviors.Add(New TransformScript)
                Me.AddGameVisual(tempModel, New SpriteView())
            Case 1001 'Frosted glass
                Dim image As ICanvasImage = ImageResource.GetResource(ImageResourceId.Scenery_Anime)
                Dim tempModel As New Sprite() With {.Image = CType(image, CanvasBitmap)}
                tempModel.GameComponents.Effects.Add(New FrostedEffect)
                tempModel.GameComponents.Behaviors.Add(New TransformScript)
                Me.AddGameVisual(tempModel, New SpriteView())
            Case 1002 'Ghost trail
                Dim image As ICanvasImage = ImageResource.GetResource(ImageResourceId.Scenery_Anime)
                Dim tempModel As New Sprite() With {.Image = CType(image, CanvasBitmap)}
                tempModel.GameComponents.Behaviors.Add(New KeyControlScript With {.MaxSpeed = 5.0F})
                Me.AddGameVisual(tempModel, New SpriteView())
                GameLayers.First.GameComponents.Effects.Add(New GhostEffect() With {.Offset = New Vector2(1, 1), .Opacity = 0.96F})
            Case 1003 'Lighting
                Dim image As ICanvasImage = ImageResource.GetResource(ImageResourceId.Scenery_Anime)
                Dim tempModel As New Sprite() With {.Image = CType(image, CanvasBitmap)}
                tempModel.GameComponents.Effects.Add(New LightEffect)
                tempModel.GameComponents.Behaviors.Add(New TransformScript)
                Me.AddGameVisual(tempModel, New SpriteView())
            Case 1004 'Pixelate
                Dim image As ICanvasImage = ImageResource.GetResource(ImageResourceId.Scenery_Anime)
                Dim tempModel As New Sprite() With {.Image = CType(image, CanvasBitmap)}
                tempModel.GameComponents.Effects.Add(New PixelEffect)
                tempModel.GameComponents.Behaviors.Add(New TransformScript)
                Me.AddGameVisual(tempModel, New SpriteView())
            Case 1005 'Ripple
                Dim image As ICanvasImage = ImageResource.GetResource(ImageResourceId.Scenery_Anime)
                Dim bmp As CanvasBitmap = CType(image, CanvasBitmap)
                Dim tempModel As New Sprite() With {.Image = bmp}
                tempModel.GameComponents.Effects.Add(New RippleEffect(CInt(bmp.Bounds.Width), CInt(bmp.Bounds.Height)))
                tempModel.GameComponents.Behaviors.Add(New TransformScript)
                Me.AddGameVisual(tempModel, New SpriteView())
            Case 1006 'Shadow
                Dim image As ICanvasImage = ImageResource.GetResource(ImageResourceId.Scenery_Anime)
                Dim tempModel As New Sprite() With {.Image = CType(image, CanvasBitmap)}
                tempModel.GameComponents.Effects.Add(New ShadowEffect With {.IsDrawRaw = True, .Offset = New Vector2(1, 1)})
                tempModel.GameComponents.Behaviors.Add(New TransformScript)
                Me.AddGameVisual(tempModel, New SpriteView())
            Case 1007 'Stream
                Dim image As ICanvasImage = ImageResource.GetResource(ImageResourceId.Scenery_Anime)
                Dim tempModel As New Sprite() With {.Image = CType(image, CanvasBitmap)}
                tempModel.GameComponents.Effects.Add(New StreamEffect)
                tempModel.GameComponents.Behaviors.Add(New TransformScript)
                Me.AddGameVisual(tempModel, New SpriteView())
            Case 1008 'Threshold
                Dim image As ICanvasImage = ImageResource.GetResource(ImageResourceId.Scenery_Anime)
                Dim tempModel As New Sprite() With {.Image = CType(image, CanvasBitmap)}
                tempModel.GameComponents.Effects.Add(New ThresholdEffect)
                tempModel.GameComponents.Behaviors.Add(New TransformScript)
                Me.AddGameVisual(tempModel, New SpriteView())
            Case 1009 'Wave
                Dim image As ICanvasImage = ImageResource.GetResource(ImageResourceId.Scenery_Anime)
                Dim tempModel As New Sprite() With {.Image = CType(image, CanvasBitmap)}
                tempModel.GameComponents.Effects.Add(New WaveEffect)
                tempModel.GameComponents.Behaviors.Add(New TransformScript)
                Me.AddGameVisual(tempModel, New SpriteView())
            Case 1010 'Contrast
                Dim image As ICanvasImage = ImageResource.GetResource(ImageResourceId.Scenery_Anime)
                Dim tempModel As New Sprite() With {.Image = CType(image, CanvasBitmap)}
                tempModel.GameComponents.Effects.Add(New ContrastEffect)
                tempModel.GameComponents.Behaviors.Add(New TransformScript)
                Me.AddGameVisual(tempModel, New SpriteView())
            Case 1011 'Test effect
                Dim image As ICanvasImage = ImageResource.GetResource(ImageResourceId.Scenery_Anime)
                Dim tempModel As New Sprite() With {.Image = CType(image, CanvasBitmap)}
                tempModel.GameComponents.Effects.Add(New TestEffect)
                tempModel.GameComponents.Behaviors.Add(New TransformScript)
                Me.AddGameVisual(tempModel, New SpriteView())
            Case 4000 'Audio control
                Dim tempModel As New EmptyBody
                tempModel.GameComponents.Sounds.Add(New Audio With {.AudioFileName = "Game/Resources/Sounds/c1.wav"})
                tempModel.GameComponents.Sounds.Add(New Audio With {.AudioFileName = "Game/Resources/Sounds/c2.wav"})
                tempModel.GameComponents.Sounds.Add(New Audio With {.AudioFileName = "Game/Resources/Sounds/c3.wav"})
                tempModel.GameComponents.Sounds.Add(New Audio With {.AudioFileName = "Game/Resources/Sounds/c4.wav"})
                tempModel.GameComponents.Sounds.Add(New Audio With {.AudioFileName = "Game/Resources/Sounds/c5.wav"})
                tempModel.GameComponents.Sounds.Add(New Audio With {.AudioFileName = "Game/Resources/Sounds/c6.wav"})
                tempModel.GameComponents.Sounds.Add(New Audio With {.AudioFileName = "Game/Resources/Sounds/c7.wav"})
                tempModel.GameComponents.Behaviors.Add(New AudioControlScript())
                Me.AddGameVisual(tempModel, Nothing)
                Dim text As New VisualText With {.Text = "Press the Num0~Num6 keys to play sounds."}
                text.GameComponents.Behaviors.Add(New TransformScript)
                Me.AddGameVisual(text, New TextView(), 1)
            Case 4001 'Create objects
                Dim tempModel As New EmptyBody
                tempModel.GameComponents.Behaviors.Add(New CreateBodyScript)
                Me.AddGameVisual(tempModel, Nothing)
                Dim text As New VisualText With {.Text = "Click left mouse button to create objects."}
                text.GameComponents.Behaviors.Add(New TransformScript)
                Me.AddGameVisual(text, New TextView(), 1)
            Case 4002 'Physics simulation
                Dim tempModel As New EmptyBody
                tempModel.GameComponents.Behaviors.Add(New PhysicsScript With {.IgnoreGravity = True})
                Me.AddGameVisual(tempModel, Nothing)
                Dim text As New VisualText With {.Text = "Click left mouse button to create objects."}
                text.GameComponents.Behaviors.Add(New TransformScript)
                Me.AddGameVisual(text, New TextView(), 1)

                GameLayers.First.GameComponents.Effects.Add(New GhostEffect() With {.Offset = New Vector2(0, 0), .Opacity = 0.96F})
            Case 4003 'Keyboard input
            Case 4004 '2D transform
        End Select
    End Sub

    Protected Overrides Sub CreateUI()
        Return
    End Sub

    Protected Overrides Async Function CreateResourcesAsync(imageResourceManager As ImageResource) As Task
        Await imageResourceManager.Add(ImageResourceId.Scenery_Anime, "Game/Resources/Images/Scenery14.png")
    End Function
End Class

