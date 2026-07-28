using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;

namespace ExampleGallery;

/// <summary>
/// Shell window hosting the gallery's navigation pane and content frame.
/// </summary>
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

        switch (item.Tag)
        {
            case "visuals":
                ContentFrame.Navigate(typeof(GalleryPage), GalleryKind.Visuals, new EntranceNavigationTransitionInfo());
                break;
            case "components":
                ContentFrame.Navigate(typeof(GalleryPage), GalleryKind.Components, new EntranceNavigationTransitionInfo());
                break;
            case "help":
                ContentFrame.Navigate(typeof(HelpPage), null, new EntranceNavigationTransitionInfo());
                break;
            default:
                ContentFrame.Navigate(typeof(StartPage), null, new EntranceNavigationTransitionInfo());
                break;
        }
    }
}

/// <summary>
/// Which catalogue a <see cref="GalleryPage"/> should display.
/// </summary>
public enum GalleryKind
{
    Visuals,
    Components,
}
