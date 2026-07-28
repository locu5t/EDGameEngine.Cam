namespace ExampleGallery;

/// <summary>
/// Opens a sample in its own window.
/// </summary>
/// <remarks>
/// Replaces the UWP <c>MultiWindow</c> helper and <c>GameStarter</c>. The UWP
/// implementation relied on <c>CoreApplication.CreateNewView</c>,
/// <c>ApplicationView.GetForCurrentView</c> and
/// <c>ApplicationViewSwitcher.TryShowAsStandaloneAsync</c> - an entire multi-view
/// model that does not exist in the Windows App SDK. WinUI 3 desktop apps simply
/// construct another <c>Window</c>, which is both simpler and synchronous.
/// </remarks>
public static class GameLauncher
{
    /// <summary>
    /// Opens the given sample in a new window.
    /// </summary>
    public static void Launch(SampleItem sample)
    {
        ArgumentNullException.ThrowIfNull(sample);

        var window = new GameWindow(sample);
        window.Activate();
    }
}
