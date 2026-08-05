using System.Numerics;
using EDGameEngine.Core;
using EDGameEngine.Extras.ActionGame;
using Windows.Foundation;
using Windows.System;

namespace Samples.ActionGame;

/// <summary>
/// Game body that owns the action-game simulation and bridges engine input to it.
/// </summary>
public sealed class ActionGameModel : GameBody
{
    private const int MapWidth = 20;
    private const int MapHeight = 10;

    // Keys polled every frame for continuous movement.
    private static readonly VirtualKey[] HeldKeys = [VirtualKey.A, VirtualKey.D];

    // Keys handled as discrete presses.
    private static readonly VirtualKey[] PressedKeys = [VirtualKey.W, VirtualKey.S];

    private KeyboardDescription? _keyboard;

    /// <summary>Gets the action-game world driving the simulation.</summary>
    public GameWorld? ActionGame { get; private set; }

    /// <summary>Gets the active mission.</summary>
    public Mission? Mission { get; private set; }

    /// <summary>Gets or sets the world-to-pixel scale factor.</summary>
    public float Scale { get; set; } = 32f;

    /// <summary>Gets or sets whether the camera tracks the player.</summary>
    public bool IsCameraFollow { get; set; }

    /// <inheritdoc />
    public override void StartEx()
    {
        Rect = new Rect(0, 0, MapWidth * Scale, MapHeight * Scale);

        Mission = new Mission();

        var blocks = new List<IBlock>();
        for (int i = 0; i < MapWidth; i++)
        {
            for (int j = 0; j < MapHeight; j++)
            {
                if (Rnd.NextDouble() <= 0.618)
                {
                    continue;
                }

                var block = new Block { Location = new Vector2(i, j) };
                block.Image = ResourceId.Create(Rnd.NextDouble() > 0.618
                    ? (int)BlockImageId.Question
                    : (int)BlockImageId.Blank);
                blocks.Add(block);
            }
        }

        Mission.Blocks = blocks;

        var player = new Player
        {
            Location = new Vector2(2, -2),
            Image = ResourceId.Create((int)CharacterImageId.Default),
        };
        player.Collide.Rect = new Rect(0, 0, 0.5, 0.5);
        Mission.Characters.Add(player);

        for (int i = 0; i <= 5; i++)
        {
            var monster = new Monster
            {
                Location = new Vector2(5 + i, -2),
                Image = ResourceId.Create((int)CharacterImageId.Default),
            };
            double extent = 0.5 + (Rnd.NextDouble() * 0.5);
            monster.Collide.Rect = new Rect(0, 0, extent, extent);
            Mission.Characters.Add(monster);
        }

        ActionGame = new GameWorld { Mission = Mission };
        ActionGame.Start();

        _keyboard = Scene.Inputs.Keyboard;
        _keyboard.KeyDown += OnKeyDown;
    }

    /// <inheritdoc />
    public override void UpdateEx()
    {
        if (ActionGame is null)
        {
            return;
        }

        ActionGame.Update();

        if (IsCameraFollow && ActionGame.Mission.Characters.Count > 0)
        {
            CameraFollowTarget(ActionGame.Mission.Characters[0].Location);
        }

        PollHeldKeys();
    }

    /// <summary>
    /// Feeds continuously-held movement keys into the simulation each frame.
    /// </summary>
    private void PollHeldKeys()
    {
        foreach (VirtualKey key in HeldKeys)
        {
            if (Scene.Inputs.Keyboard.IsKeyDown(key))
            {
                ActionGame?.KeyDown((char)key);
            }
        }
    }

    private void OnKeyDown(VirtualKey keyCode)
    {
        if (Array.IndexOf(PressedKeys, keyCode) >= 0)
        {
            ActionGame?.KeyDown((char)keyCode);
        }
    }

    private void CameraFollowTarget(Vector2 location)
    {
        Scene.Camera.Transform.Translation =
            (new Vector2(Scene.Width, Scene.Height) / 2) - (location * Scale);
    }
}
