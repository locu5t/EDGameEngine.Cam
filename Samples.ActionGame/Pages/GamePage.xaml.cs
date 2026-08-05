using EDGameEngine.Core.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace Samples.ActionGame;

/// <summary>
/// Hosts the action game. Replaces the UWP <c>Scenario2_Game</c>.
/// </summary>
public sealed partial class GamePage : Page
{
    private UserGameBox? _gameBox;

    public GamePage()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        _gameBox = new UserGameBox();
        Host.Children.Add(_gameBox);

        // ActualWidth/ActualHeight are only meaningful once layout has run, so the
        // world is created from the host panel's measured size.
        _gameBox.SizeChanged += OnGameBoxSizeChanged;
    }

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

        var world = new CustomWorld(e.NewSize.Width, e.NewSize.Height);
        _gameBox.World = world;
        world.Start();
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        // Dropping the reference lets UserGameBox tear down its Win2D canvas when it
        // is removed from the tree.
        if (_gameBox is not null)
        {
            _gameBox.SizeChanged -= OnGameBoxSizeChanged;
            Host.Children.Clear();
            _gameBox = null;
        }
    }

    /// <inheritdoc />
    protected override void OnNavigatedFrom(NavigationEventArgs e)
    {
        base.OnNavigatedFrom(e);
        Host.Children.Clear();
        _gameBox = null;
    }
}
