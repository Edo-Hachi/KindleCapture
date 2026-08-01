namespace ScrnCapter;

internal sealed class HotkeyWindow : Form
{
    public event Action? HotkeyPressed;

    public HotkeyWindow()
    {
        // Force the window handle to exist so RegisterHotKey has a target,
        // without ever showing this form.
        _ = Handle;
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == NativeMethods.WM_HOTKEY)
        {
            HotkeyPressed?.Invoke();
        }

        base.WndProc(ref m);
    }

    protected override void SetVisibleCore(bool value) => base.SetVisibleCore(false);
}
