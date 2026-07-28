using Microsoft.UI.Xaml;

namespace ExampleGallery;

/// <summary>
/// Application entry point for the example gallery.
/// </summary>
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
