using System.Collections.ObjectModel;

namespace ExampleGallery;

/// <summary>
/// A single runnable sample.
/// </summary>
/// <param name="Id">Identifier passed to <c>CustomWorld</c> to select the scene.</param>
/// <param name="Title">Display title.</param>
/// <param name="Description">Short description.</param>
/// <param name="ImagePath">Thumbnail path, or <see langword="null"/> for the default.</param>
public sealed record SampleItem(int Id, string Title, string Description, string? ImagePath = null)
{
    /// <summary>
    /// Gets the thumbnail URI, falling back to the store logo.
    /// </summary>
    public Uri Thumbnail => new(ImagePath is null
        ? "ms-appx:///Assets/StoreLogo.png"
        : $"ms-appx:///Assets/SampleImages/{ImagePath}");
}

/// <summary>
/// A titled group of samples.
/// </summary>
public sealed class SampleGroup
{
    public required string Title { get; init; }

    public required IReadOnlyList<SampleItem> Samples { get; init; }
}

/// <summary>
/// The gallery's sample catalogue.
/// </summary>
/// <remarks>
/// Replaces the UWP <c>GalleryVisualsViewModel</c> and
/// <c>GalleryCompnentsViewModel</c> pair. The sample titles, which were Simplified
/// Chinese in the original, are given in English here to match the rest of the
/// migrated public surface; the identifiers are unchanged so they still map onto the
/// same scenes in ExampleGallery.Content.
/// </remarks>
public static class SampleCatalog
{
    /// <summary>
    /// Gets the visual (rendering) samples.
    /// </summary>
    public static ObservableCollection<SampleGroup> Visuals { get; } =
    [
        new SampleGroup
        {
            Title = "Geometry",
            Samples =
            [
                new SampleItem(10000, "Line", "Randomised polylines you can move with the arrow keys.", "Line.png"),
                new SampleItem(10001, "Rectangle", "Randomised rectangles with a ghost trail.", "Rectangle.png"),
                new SampleItem(10002, "Circle", "Randomised circles with a ghost trail.", "Circle.png"),
                new SampleItem(10003, "Polygon", "Randomised regular polygons.", "Polygon.png"),
            ],
        },
        new SampleGroup
        {
            Title = "Particle systems",
            Samples =
            [
                new SampleItem(20000, "Particle cluster", "Wandering particles drawn toward the centre.", "ParticlesCluster.png"),
                new SampleItem(20001, "Splish splash", "Particles that follow the pointer.", "ParticlesWater.png"),
                new SampleItem(20002, "Smoke", "Textured smoke particles."),
                new SampleItem(20003, "Brilliant light", "Light-emitting particles (not implemented).", "ParticlesLight.png"),
                new SampleItem(20004, "Flourishing tree", "A particle tree that grows over time.", "ParticlesTree.png"),
            ],
        },
        new SampleGroup
        {
            Title = "Fractals",
            Samples =
            [
                new SampleItem(30000, "Gaston Julia", "The Julia set."),
                new SampleItem(30001, "Mandelbrot", "The Mandelbrot set."),
                new SampleItem(30002, "IFS tree", "Iterated function system tree."),
            ],
        },
        new SampleGroup
        {
            Title = "Simulating nature",
            Samples =
            [
                new SampleItem(40000, "Game of life", "Conway's Game of Life on a square grid."),
                new SampleItem(40001, "Ink infection", "Ink spreading across a bitmap."),
                new SampleItem(40002, "Swaying plant", "A procedural plant that sways."),
            ],
        },
        new SampleGroup
        {
            Title = "Game intelligence",
            Samples =
            [
                new SampleItem(50000, "Automatic drawing", "Evolves strokes to approximate an image."),
                new SampleItem(50001, "Automatic stitching", "Image stitching (experimental)."),
            ],
        },
        new SampleGroup
        {
            Title = "State machines",
            Samples = [new SampleItem(60000, "L-system tree", "A tree grown from an L-system.")],
        },
    ];

    /// <summary>
    /// Gets the component (effect and behaviour) samples.
    /// </summary>
    public static ObservableCollection<SampleGroup> Components { get; } =
    [
        new SampleGroup
        {
            Title = "Effects",
            Samples =
            [
                new SampleItem(1000, "Gaussian blur", "Gaussian blur over a sprite."),
                new SampleItem(1001, "Frosted glass", "Frosted-glass distortion."),
                new SampleItem(1002, "Ghost trail", "Motion trail; move with the arrow keys."),
                new SampleItem(1003, "Lighting", "Directional lighting."),
                new SampleItem(1004, "Pixelate", "Pixel-block transform."),
                new SampleItem(1005, "Ripple", "Water ripple distortion."),
                new SampleItem(1006, "Shadow", "Drop shadow."),
                new SampleItem(1007, "Stream", "Flowing-water distortion."),
                new SampleItem(1008, "Threshold", "Two-tone threshold."),
                new SampleItem(1009, "Wave", "Sine-wave distortion."),
                new SampleItem(1010, "Contrast", "Contrast adjustment."),
                new SampleItem(1011, "Test", "Scratch effect used for testing."),
            ],
        },
        new SampleGroup
        {
            Title = "Behaviours",
            Samples =
            [
                new SampleItem(4000, "Audio control", "Press Num0-Num6 to play sounds."),
                new SampleItem(4001, "Create bodies", "Click to spawn objects."),
                new SampleItem(4002, "Physics", "Click to spawn physics bodies."),
            ],
        },
    ];
}
