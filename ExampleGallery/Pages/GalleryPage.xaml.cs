using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace ExampleGallery;

/// <summary>
/// Browses a catalogue of samples and launches the selected one.
/// </summary>
public sealed partial class GalleryPage : Page
{
    public GalleryPage() => InitializeComponent();

    /// <inheritdoc />
    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        var kind = e.Parameter as GalleryKind? ?? GalleryKind.Visuals;
        Groups.ItemsSource = kind == GalleryKind.Components
            ? SampleCatalog.Components
            : SampleCatalog.Visuals;
    }

    private void OnSampleClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is SampleItem sample)
        {
            GameLauncher.Launch(sample);
        }
    }
}
