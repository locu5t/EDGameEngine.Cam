using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;

namespace Samples.ActionGame;

/// <summary>
/// Shell window hosting the sample's navigation pane and content frame.
/// </summary>
/// <remarks>
/// Replaces the UWP <c>MainPage</c>, <c>HamburgerBox</c> and
/// <c>SampleConfiguration</c> trio. The menu is now declared in
/// <c>MainWindow.xaml</c> and mapped to page types here, so the separate
/// HamburgerMenuItemCollection configuration file is no longer needed.
/// </remarks>
public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ContentFrame.Navigate(typeof(StartPage));
    }

    private void Nav_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItem is not NavigationViewItem item)
        {
            return;
        }

        Type target = item.Tag switch
        {
            "game" => typeof(GamePage),
            "help" => typeof(HelpPage),
            _ => typeof(StartPage),
        };

        if (ContentFrame.CurrentSourcePageType != target)
        {
            ContentFrame.Navigate(target, null, new EntranceNavigationTransitionInfo());
        }
    }
}
