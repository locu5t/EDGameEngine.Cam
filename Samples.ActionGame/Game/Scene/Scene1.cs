using EDGameEngine.Components.Behavior;
using EDGameEngine.Core.Graphics;
using EDGameEngine.Core.UI;
using Windows.Foundation;

namespace Samples.ActionGame;

/// <summary>
/// The sample's single gameplay scene.
/// </summary>
public sealed class Scene1 : SceneWithUI
{
    public Scene1(WorldWithUI world, Size windowSize)
        : base(world, windowSize)
    {
    }

    /// <inheritdoc />
    protected override void CreateObject()
    {
        var model = new ActionGameModel();
        AddGameVisual(model, new ActionGameView());

        // Keeps the rendered map centred in the viewport.
        model.GameComponents.Behaviors.Add(new TransformScript());
    }

    /// <inheritdoc />
    protected override void CreateUI()
    {
        // This scene draws entirely on the canvas; no XAML overlay is needed.
    }

    /// <inheritdoc />
    protected override async Task CreateResourcesAsync(ImageResource imageResource)
    {
        await imageResource.Add((int)BlockImageId.Blank, "Images/Brick_Blank.png");
        await imageResource.Add((int)BlockImageId.Question, "Images/Brick_Question.png");
        await imageResource.Add((int)CharacterImageId.Default, "Images/Hero.png");
    }
}
