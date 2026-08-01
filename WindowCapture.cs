using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace ScrnCapter;

internal enum CaptureStatus
{
    Success,
    WindowClosed,
    WindowMinimized,
    Failed,
}

internal readonly record struct CaptureResult(CaptureStatus Status, string? SavedPath, string? Error);

internal static class WindowCapture
{
    public static CaptureResult Capture(nint handle, string saveFolder, string filePrefix)
    {
        if (handle == 0 || !NativeMethods.IsWindow(handle))
        {
            return new CaptureResult(CaptureStatus.WindowClosed, null, null);
        }

        if (NativeMethods.IsIconic(handle))
        {
            return new CaptureResult(CaptureStatus.WindowMinimized, null, null);
        }

        try
        {
            if (!TryGetWindowBounds(handle, out var rect))
            {
                return new CaptureResult(CaptureStatus.Failed, null, "ウィンドウの位置・サイズを取得できませんでした。");
            }

            var width = rect.Right - rect.Left;
            var height = rect.Bottom - rect.Top;
            if (width <= 0 || height <= 0)
            {
                return new CaptureResult(CaptureStatus.Failed, null, "ウィンドウのサイズが不正です。");
            }

            using var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            using (var graphics = Graphics.FromImage(bitmap))
            {
                var hdc = graphics.GetHdc();
                bool printed;
                try
                {
                    printed = NativeMethods.PrintWindow(handle, hdc, NativeMethods.PW_RENDERFULLCONTENT);
                }
                finally
                {
                    graphics.ReleaseHdc(hdc);
                }

                if (!printed)
                {
                    return new CaptureResult(CaptureStatus.Failed, null, "PrintWindow に失敗しました。");
                }
            }

            Directory.CreateDirectory(saveFolder);
            var path = BuildNextFilePath(saveFolder, filePrefix);
            bitmap.Save(path, ImageFormat.Png);
            return new CaptureResult(CaptureStatus.Success, path, null);
        }
        catch (Exception ex)
        {
            return new CaptureResult(CaptureStatus.Failed, null, ex.Message);
        }
    }

    private static bool TryGetWindowBounds(nint handle, out NativeMethods.RECT rect)
    {
        var hr = NativeMethods.DwmGetWindowAttribute(
            handle,
            NativeMethods.DWMWA_EXTENDED_FRAME_BOUNDS,
            out rect,
            Marshal.SizeOf<NativeMethods.RECT>());

        if (hr == 0 && rect.Right > rect.Left && rect.Bottom > rect.Top)
        {
            return true;
        }

        return NativeMethods.GetWindowRect(handle, out rect);
    }

    private static string BuildNextFilePath(string folder, string prefix)
    {
        var pattern = new Regex($"^{Regex.Escape(prefix)}_(\\d+)\\.png$", RegexOptions.IgnoreCase);
        var max = 0;

        if (Directory.Exists(folder))
        {
            foreach (var file in Directory.EnumerateFiles(folder))
            {
                var match = pattern.Match(Path.GetFileName(file));
                if (match.Success && int.TryParse(match.Groups[1].Value, out var n) && n > max)
                {
                    max = n;
                }
            }
        }

        var next = max + 1;
        var fileName = $"{prefix}_{next:D4}.png";
        return Path.Combine(folder, fileName);
    }
}
