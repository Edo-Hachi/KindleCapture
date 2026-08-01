using System.Diagnostics;

namespace ScrnCapter;

internal sealed class TrayApplicationContext : ApplicationContext
{
    private const int HotkeyId = 1;

    private readonly NotifyIcon _notifyIcon;
    private readonly HotkeyWindow _hotkeyWindow;
    private readonly ToolStripMenuItem _targetMenuItem;

    private readonly Settings _settings;
    private TargetWindow? _target;

    public TrayApplicationContext()
    {
        _settings = Settings.Load();

        try
        {
            Directory.CreateDirectory(_settings.SaveFolder);
        }
        catch
        {
            // Reported to the user at capture time if it turns out to be unusable.
        }

        _hotkeyWindow = new HotkeyWindow();
        _hotkeyWindow.HotkeyPressed += CaptureNow;

        _targetMenuItem = new ToolStripMenuItem("対象ウィンドウ: (未選択)") { Enabled = false };
        var selectItem = new ToolStripMenuItem("対象ウィンドウを選択...", null, (_, _) => SelectTargetWindow());
        var captureItem = new ToolStripMenuItem("今すぐキャプチャ", null, (_, _) => CaptureNow());
        var openFolderItem = new ToolStripMenuItem("保存先フォルダを開く", null, (_, _) => OpenSaveFolder());
        var changeFolderItem = new ToolStripMenuItem("保存先フォルダを変更...", null, (_, _) => ChangeSaveFolder());
        var changePrefixItem = new ToolStripMenuItem("ファイル名プレフィックスを変更...", null, (_, _) => ChangePrefix());
        var hotkeyMenuItem = new ToolStripMenuItem($"ホットキー: {_settings.HotkeyDisplayText()}") { Enabled = false };
        var sendLeftArrowItem = new ToolStripMenuItem("キャプチャ後に ← キーを送信")
        {
            CheckOnClick = true,
            Checked = _settings.SendLeftArrowAfterCapture,
        };
        sendLeftArrowItem.CheckedChanged += (_, _) =>
        {
            _settings.SendLeftArrowAfterCapture = sendLeftArrowItem.Checked;
            _settings.Save();
        };
        var showNotificationItem = new ToolStripMenuItem("キャプチャ成功時に通知を表示")
        {
            CheckOnClick = true,
            Checked = _settings.ShowSuccessNotification,
        };
        showNotificationItem.CheckedChanged += (_, _) =>
        {
            _settings.ShowSuccessNotification = showNotificationItem.Checked;
            _settings.Save();
        };
        var exitItem = new ToolStripMenuItem("終了", null, (_, _) => ExitApplication());

        var menu = new ContextMenuStrip();
        menu.Items.Add(_targetMenuItem);
        menu.Items.Add(selectItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(captureItem);
        menu.Items.Add(sendLeftArrowItem);
        menu.Items.Add(showNotificationItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(openFolderItem);
        menu.Items.Add(changeFolderItem);
        menu.Items.Add(changePrefixItem);
        menu.Items.Add(hotkeyMenuItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(exitItem);

        _notifyIcon = new NotifyIcon
        {
            Icon = TrayIconFactory.CreateIcon(),
            Text = "ScrnCapter",
            Visible = true,
            ContextMenuStrip = menu,
        };
        _notifyIcon.DoubleClick += (_, _) => SelectTargetWindow();

        RegisterHotkey();
    }

    private void RegisterHotkey()
    {
        NativeMethods.UnregisterHotKey(_hotkeyWindow.Handle, HotkeyId);
        var ok = NativeMethods.RegisterHotKey(
            _hotkeyWindow.Handle,
            HotkeyId,
            _settings.HotkeyModifiers | NativeMethods.MOD_NOREPEAT,
            _settings.HotkeyKey);
        if (!ok)
        {
            _notifyIcon.ShowBalloonTip(
                4000,
                "ScrnCapter",
                $"ホットキー({_settings.HotkeyDisplayText()})の登録に失敗しました。他のアプリと競合している可能性があります。",
                ToolTipIcon.Warning);
        }
    }

    private void SelectTargetWindow()
    {
        using var form = new WindowSelectForm();
        if (form.ShowDialog() == DialogResult.OK && form.SelectedWindow is { } window)
        {
            _target = window;
            _targetMenuItem.Text = $"対象ウィンドウ: {window}";
            _notifyIcon.Text = Truncate($"ScrnCapter - {window}", 63);
        }
    }

    private void CaptureNow()
    {
        if (_target is not { } target)
        {
            _notifyIcon.ShowBalloonTip(3000, "ScrnCapter", "対象ウィンドウが選択されていません。トレイメニューから選択してください。", ToolTipIcon.Warning);
            return;
        }

        var result = WindowCapture.Capture(target.Handle, _settings.SaveFolder, _settings.FilePrefix);
        switch (result.Status)
        {
            case CaptureStatus.Success:
                if (_settings.ShowSuccessNotification)
                {
                    _notifyIcon.ShowBalloonTip(2500, "ScrnCapter", $"保存しました: {Path.GetFileName(result.SavedPath)}", ToolTipIcon.Info);
                }
                if (_settings.SendLeftArrowAfterCapture)
                {
                    KeyInputSender.SendLeftArrow(target.Handle);
                }
                break;

            case CaptureStatus.WindowClosed:
                _notifyIcon.ShowBalloonTip(3000, "ScrnCapter", "対象ウィンドウが見つかりません。選択し直してください。", ToolTipIcon.Warning);
                _target = null;
                _targetMenuItem.Text = "対象ウィンドウ: (未選択)";
                break;

            case CaptureStatus.WindowMinimized:
                _notifyIcon.ShowBalloonTip(3000, "ScrnCapter", "対象ウィンドウが最小化されているためキャプチャできません。", ToolTipIcon.Warning);
                break;

            case CaptureStatus.Failed:
                _notifyIcon.ShowBalloonTip(4000, "ScrnCapter", $"キャプチャに失敗しました: {result.Error}", ToolTipIcon.Error);
                break;
        }
    }

    private void OpenSaveFolder()
    {
        Directory.CreateDirectory(_settings.SaveFolder);
        Process.Start(new ProcessStartInfo(_settings.SaveFolder) { UseShellExecute = true });
    }

    private void ChangeSaveFolder()
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = "保存先フォルダを選択",
            SelectedPath = Directory.Exists(_settings.SaveFolder)
                ? _settings.SaveFolder
                : Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
            ShowNewFolderButton = true,
        };

        if (dialog.ShowDialog() == DialogResult.OK)
        {
            _settings.SaveFolder = dialog.SelectedPath;
            _settings.Save();
        }
    }

    private void ChangePrefix()
    {
        using var form = new PromptForm(
            "ファイル名プレフィックス",
            "保存されるファイル名の接頭辞 (例: capture → capture_0001.png)",
            _settings.FilePrefix);

        if (form.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        var value = form.InputText.Trim();
        if (value.Length == 0 || value.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            _notifyIcon.ShowBalloonTip(3000, "ScrnCapter", "使用できない文字が含まれています。", ToolTipIcon.Warning);
            return;
        }

        _settings.FilePrefix = value;
        _settings.Save();
    }

    private static string Truncate(string value, int maxLength) => value.Length <= maxLength ? value : value[..maxLength];

    private void ExitApplication()
    {
        NativeMethods.UnregisterHotKey(_hotkeyWindow.Handle, HotkeyId);
        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();
        _hotkeyWindow.Close();
        ExitThread();
    }
}
