using System.Diagnostics;
using System.Text;

namespace ScrnCapter;

internal static class WindowEnumerator
{
    public static List<TargetWindow> GetVisibleWindows()
    {
        var results = new List<TargetWindow>();
        var shellWindow = NativeMethods.GetShellWindow();

        NativeMethods.EnumWindows((hWnd, _) =>
        {
            if (hWnd == shellWindow || !NativeMethods.IsWindowVisible(hWnd))
            {
                return true;
            }

            var length = NativeMethods.GetWindowTextLength(hWnd);
            if (length == 0)
            {
                return true;
            }

            var exStyle = (int)NativeMethods.GetWindowLong(hWnd, NativeMethods.GWL_EXSTYLE);
            var isToolWindow = (exStyle & NativeMethods.WS_EX_TOOLWINDOW) != 0;
            var isAppWindow = (exStyle & NativeMethods.WS_EX_APPWINDOW) != 0;
            if (isToolWindow && !isAppWindow)
            {
                return true;
            }

            var sb = new StringBuilder(length + 1);
            NativeMethods.GetWindowText(hWnd, sb, sb.Capacity);
            var title = sb.ToString();
            if (string.IsNullOrWhiteSpace(title))
            {
                return true;
            }

            NativeMethods.GetWindowThreadProcessId(hWnd, out var pid);
            var processName = "unknown";
            try
            {
                using var process = Process.GetProcessById((int)pid);
                processName = process.ProcessName;
            }
            catch
            {
                // Process may have exited or be inaccessible; keep the placeholder name.
            }

            results.Add(new TargetWindow(hWnd, title, processName));
            return true;
        }, 0);

        results.Sort((a, b) =>
        {
            var byProcess = string.Compare(a.ProcessName, b.ProcessName, StringComparison.OrdinalIgnoreCase);
            return byProcess != 0 ? byProcess : string.Compare(a.Title, b.Title, StringComparison.OrdinalIgnoreCase);
        });

        return results;
    }
}
