using EDGameEngine.Core.UI;
using Windows.Foundation;

namespace Samples.ActionGame;

/// <summary>
/// The sample's game world. Hosts a single scene.
/// </summary>
public sealed class CustomWorld : WorldWithUI
{
    public CustomWorld(double actualWidth, double actualHeight)
        : base(actualWidth, actualHeight)
    {
    }

    /// <inheritdoc />
    public override void Start()
    {
        Scenes.Add("Main", new Scene1(this, new Size(Width, Height)));
        SwitchScene("Main");
    }

    /// <inheritdoc />
    public override void Update()
    {
        // Per-scene updates are driven by the active scene.
    }
}
