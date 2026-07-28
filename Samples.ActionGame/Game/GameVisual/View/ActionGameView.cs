using System.Numerics;
using EDGameEngine.Core.Graphics;
using Microsoft.Graphics.Canvas;
using Windows.Foundation;

namespace Samples.ActionGame;

/// <summary>
/// Draws the action-game map and characters onto the Win2D surface.
/// </summary>
public sealed class ActionGameView : TypedCanvasView<ActionGameModel>
{
    private static readonly Rect SourceRect = new(0, 0, 128, 128);

    /// <inheritdoc />
    public override void OnDraw(CanvasDrawingSession session)
    {
        if (Target?.Mission is null)
        {
            return;
        }

        var imageResource = ((IObjectWithImageResource)Target.Scene).ImageResource;

        foreach (var block in Target.Mission.Blocks)
        {
            if (block is null)
            {
                continue;
            }

            DrawSprite(
                session,
                imageResource,
                block.Image.Value,
                block.Location,
                block.Collide.Rect,
                block.Rotation);
        }

        foreach (var character in Target.Mission.Characters)
        {
            if (character is null)
            {
                continue;
            }

            DrawSprite(
                session,
                imageResource,
                character.Image.Value,
                character.Location,
                character.Collide.Rect,
                character.Rotation);
        }
    }

    /// <summary>
    /// Draws one world-space sprite, centred on its location and rotated in place.
    /// </summary>
    private void DrawSprite(
        CanvasDrawingSession session,
        ImageResource imageResource,
        int imageId,
        Vector2 location,
        Rect collideRect,
        float rotation)
    {
        Vector2 centre = location * Target!.Scale;
        Vector2 size = new Vector2((float)collideRect.Width, (float)collideRect.Height) * Target.Scale;

        var destRect = new Rect(
            centre.X - (size.X / 2),
            centre.Y - (size.Y / 2),
            size.X,
            size.Y);

        session.Transform = Matrix3x2.CreateRotation(rotation, centre);
        session.DrawImage(imageResource.GetResource(imageId), destRect, SourceRect);
    }
}
