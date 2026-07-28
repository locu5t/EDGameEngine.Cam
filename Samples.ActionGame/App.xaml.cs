using Microsoft.UI.Xaml;

namespace Samples.ActionGame;

/// <summary>
/// Application entry point.
/// </summary>
/// <remarks>
/// WinUI 3 migration notes. Under UWP the framework owned the window and the app
/// reached it through <c>Window.Current</c>. In the Windows App SDK there is no
/// ambient current window: the app creates and owns its own <see cref="Window"/>,
/// which is why <see cref="MainWindow"/> is exposed here for code that needs the
/// window bounds. The UWP <c>OnSuspending</c> and <c>PrelaunchActivated</c> hooks
/// have no desktop equivalent and were removed rather than ported.
/// </remarks>
public partial class App : Application
{
    /// <summary>
    /// Gets the application's main window.
    /// </summary>
    public static Window? MainWindow { get; private set; }

    public App() => InitializeComponent();

    /// <inheritdoc />
    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        MainWindow = new MainWindow();
        MainWindow.Activate();
    }
}
