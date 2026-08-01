namespace ScrnCapter;

internal static class TrayIconFactory
{
    public static Icon CreateIcon()
    {
        using var bitmap = new Bitmap(32, 32);
        using (var g = Graphics.FromImage(bitmap))
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            using var bodyBrush = new SolidBrush(Color.FromArgb(255, 45, 45, 48));
            g.FillRoundedRectangle(bodyBrush, new Rectangle(2, 8, 28, 20), 4);

            using var bumpBrush = new SolidBrush(Color.FromArgb(255, 45, 45, 48));
            g.FillRectangle(bumpBrush, 11, 4, 10, 6);

            using var lensOuter = new SolidBrush(Color.FromArgb(255, 90, 170, 255));
            g.FillEllipse(lensOuter, 9, 12, 14, 14);

            using var lensInner = new SolidBrush(Color.FromArgb(255, 20, 20, 22));
            g.FillEllipse(lensInner, 12, 15, 8, 8);
        }

        var handle = bitmap.GetHicon();
        return Icon.FromHandle(handle);
    }

    private static void FillRoundedRectangle(this Graphics g, Brush brush, Rectangle rect, int radius)
    {
        using var path = new System.Drawing.Drawing2D.GraphicsPath();
        var d = radius * 2;
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        g.FillPath(brush, path);
    }
}
