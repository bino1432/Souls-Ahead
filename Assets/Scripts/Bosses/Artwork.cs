using UnityEngine;

/// <summary>Converts measures taken on the artwork, in pixels from the pivot, to the game world.</summary>
public static class Artwork
{
    public const float PixelsPerUnit = 108f;

    public static Vector2 Point(Transform drawing, float x, float y)
    {
        return drawing.TransformPoint(new Vector2(x, y) / PixelsPerUnit);
    }

    /// <summary>Also mirrors the area when the drawing is mirrored by its scale.</summary>
    public static Rect Area(Transform drawing, Rect pixels)
    {
        Vector2 a = Point(drawing, pixels.xMin, pixels.yMin), b = Point(drawing, pixels.xMax, pixels.yMax);
        Vector2 min = Vector2.Min(a, b);
        return new Rect(min, Vector2.Max(a, b) - min);
    }
}
