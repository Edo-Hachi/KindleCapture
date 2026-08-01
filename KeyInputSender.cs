using System.Runtime.InteropServices;

namespace ScrnCapter;

internal static class KeyInputSender
{
    public static void SendLeftArrow(nint targetWindow)
    {
        if (targetWindow == 0 || !NativeMethods.IsWindow(targetWindow))
        {
            return;
        }

        var previousForeground = NativeMethods.GetForegroundWindow();

        // SendInput delivers to whichever window currently has focus, so the
        // target must be brought to the foreground first.
        if (!NativeMethods.SetForegroundWindow(targetWindow))
        {
            return;
        }

        Thread.Sleep(50);

        var inputs = new[]
        {
            new NativeMethods.INPUT
            {
                type = NativeMethods.INPUT_KEYBOARD,
                U = new NativeMethods.InputUnion { ki = new NativeMethods.KEYBDINPUT { wVk = NativeMethods.VK_LEFT } },
            },
            new NativeMethods.INPUT
            {
                type = NativeMethods.INPUT_KEYBOARD,
                U = new NativeMethods.InputUnion
                {
                    ki = new NativeMethods.KEYBDINPUT { wVk = NativeMethods.VK_LEFT, dwFlags = NativeMethods.KEYEVENTF_KEYUP },
                },
            },
        };

        NativeMethods.SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<NativeMethods.INPUT>());

        if (previousForeground != 0 && previousForeground != targetWindow)
        {
            Thread.Sleep(30);
            NativeMethods.SetForegroundWindow(previousForeground);
        }
    }
}
