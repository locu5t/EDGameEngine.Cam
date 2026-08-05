using EDGameEngine.Core.UI;
using Microsoft.UI.Xaml;

namespace ExampleGallery;

/// <summary>
/// Hosts a single running sample.
/// </summary>
public sealed partial class GameWindow : Window
{
    private readonly SampleItem _sample;
    private UserGameBox? _gameBox;

    public GameWindow(SampleItem sample)
    {
        _sample = sample ?? throw new ArgumentNullException(nameof(sample));

        InitializeComponent();
        Title = sample.Title;

        _gameBox = new UserGameBox();
        _gameBox.SizeChanged += OnGameBoxSizeChanged;
        Host.Children.Add(_gameBox);

        Closed += OnClosed;
    }

    /// <summary>
    /// Creates the world once the canvas has a real size.
    /// </summary>
    private void OnGameBoxSizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (_gameBox is null || _gameBox.World is not null)
        {
            return;
        }

        if (e.NewSize.Width <= 0 || e.NewSize.Height <= 0)
        {
            return;
        }

        // CustomWorld starts itself in its constructor, mirroring the original
        // gallery behaviour.
        _gameBox.World = new CustomWorld(e.NewSize.Width, e.NewSize.Height, _sample.Id);
    }

    private void OnClosed(object sender, WindowEventArgs args)
    {
        if (_gameBox is not null)
        {
            _gameBox.SizeChanged -= OnGameBoxSizeChanged;
            Host.Children.Clear();
            _gameBox = null;
        }
    }
}
