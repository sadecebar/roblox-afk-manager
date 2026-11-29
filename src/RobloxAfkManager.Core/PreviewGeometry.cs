namespace RobloxAfkManager.Core;

public readonly record struct PreviewPlacement(PixelRect Destination, PixelRect Source)
{
    public bool IsVisible => Destination.Width > 0 && Destination.Height > 0;
}

// Only thumbnail coordinates. Never changes the source window's size or placement.
public static class PreviewGeometry
{
    public static PreviewPlacement Map(PixelRect viewport, int sourceWidth, int sourceHeight, bool fill, PixelRect visibleClip)
    {
        if (viewport.Width <= 0 || viewport.Height <= 0 || sourceWidth <= 0 || sourceHeight <= 0) return default;
        double sx = (double)viewport.Width / sourceWidth, sy = (double)viewport.Height / sourceHeight;
        double scale = fill ? Math.Max(sx, sy) : Math.Min(sx, sy);
        // Round out for Fill so fractional scaling cannot leave a one-pixel bar.
        int width = Math.Max(1, (int)(fill ? Math.Ceiling(sourceWidth * scale) : Math.Floor(sourceWidth * scale)));
        int height = Math.Max(1, (int)(fill ? Math.Ceiling(sourceHeight * scale) : Math.Floor(sourceHeight * scale)));
        var full = new PixelRect(viewport.X + (viewport.Width - width) / 2, viewport.Y + (viewport.Height - height) / 2, width, height);
        // DWM does not inherit WPF clipping. Limit to the preview itself, not just
        // the outer card, so a zoomed image cannot cover headers or ignore buttons.
        var destination = Intersect(Intersect(full, viewport), visibleClip);
        if (destination.Width <= 0 || destination.Height <= 0) return default;
        int left = Math.Clamp((int)Math.Floor((destination.X - full.X) * (double)sourceWidth / full.Width), 0, sourceWidth - 1);
        int top = Math.Clamp((int)Math.Floor((destination.Y - full.Y) * (double)sourceHeight / full.Height), 0, sourceHeight - 1);
        int right = Math.Clamp((int)Math.Ceiling((destination.Right - full.X) * (double)sourceWidth / full.Width), left + 1, sourceWidth);
        int bottom = Math.Clamp((int)Math.Ceiling((destination.Bottom - full.Y) * (double)sourceHeight / full.Height), top + 1, sourceHeight);
        return new(destination, new(left, top, right - left, bottom - top));
    }

    // Like Map, but shows only `content`, a part of the source (the game area), as if it were the whole source.
    public static PreviewPlacement Map(PixelRect viewport, PixelRect content, bool fill, PixelRect visibleClip)
    {
        var placement = Map(viewport, content.Width, content.Height, fill, visibleClip);
        return placement.IsVisible ? placement with { Source = placement.Source with { X = placement.Source.X + content.X, Y = placement.Source.Y + content.Y } } : placement;
    }

    // Roblox's own top bar (Roblox button, menu, chat) at 96 DPI; it scales with the window's DPI.
    public const int RobloxTopBar = 58;

    // The gameplay part of a client's thumbnail, in thumbnail coordinates: the client area without the Windows frame and title bar,
    // and without Roblox's top bar. `window` is the window rectangle and `frame` its visible frame (both on screen), `client` the
    // client area on screen. DWM sizes the thumbnail source like one of the two; that one is its origin. Falls back to the whole
    // source when the numbers don't fit, so a preview is never lost to a bad crop.
    public static PixelRect GameArea(PixelRect window, PixelRect frame, PixelRect client, int sourceWidth, int sourceHeight, int topBar)
    {
        var whole = new PixelRect(0, 0, sourceWidth, sourceHeight);
        if (sourceWidth <= 0 || sourceHeight <= 0 || client.Width <= 0 || client.Height <= 0) return whole;
        var origin = frame.Width == sourceWidth && frame.Height == sourceHeight && (window.Width != sourceWidth || window.Height != sourceHeight) ? frame : window;
        // A window too short to lose the top bar keeps it.
        if (topBar < 0 || client.Height - topBar < Math.Max(60, topBar * 2)) topBar = 0;
        var area = Intersect(new(client.X - origin.X, client.Y - origin.Y + topBar, client.Width, client.Height - topBar), whole);
        return area.Width >= 16 && area.Height >= 16 ? area : whole;
    }

    public static PixelRect Intersect(PixelRect a, PixelRect b)
    {
        int x = Math.Max(a.X, b.X), y = Math.Max(a.Y, b.Y);
        return new(x, y, Math.Max(0, Math.Min(a.Right, b.Right) - x), Math.Max(0, Math.Min(a.Bottom, b.Bottom) - y));
    }
}
