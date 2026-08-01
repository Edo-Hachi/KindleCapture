namespace ScrnCapter;

internal sealed class WindowSelectForm : Form
{
    private readonly ListBox _listBox;
    private readonly Button _okButton;
    private readonly Button _cancelButton;
    private readonly Button _refreshButton;

    public TargetWindow? SelectedWindow { get; private set; }

    public WindowSelectForm()
    {
        Text = "対象ウィンドウを選択";
        Width = 480;
        Height = 480;
        StartPosition = FormStartPosition.CenterScreen;
        MinimizeBox = false;
        MaximizeBox = false;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        ShowIcon = false;

        _listBox = new ListBox
        {
            Left = 12,
            Top = 12,
            Width = 440,
            Height = 320,
            IntegralHeight = false,
        };
        _listBox.DoubleClick += (_, _) => AcceptSelection();

        _refreshButton = new Button { Text = "更新", Left = 12, Top = 344, Width = 90, Height = 36 };
        _refreshButton.Click += (_, _) => LoadWindows();

        _okButton = new Button { Text = "選択", Left = 276, Top = 344, Width = 85, Height = 36, DialogResult = DialogResult.OK };
        _okButton.Click += (_, _) => AcceptSelection();

        _cancelButton = new Button { Text = "キャンセル", Left = 367, Top = 344, Width = 85, Height = 36, DialogResult = DialogResult.Cancel };

        Controls.Add(_listBox);
        Controls.Add(_refreshButton);
        Controls.Add(_okButton);
        Controls.Add(_cancelButton);

        AcceptButton = _okButton;
        CancelButton = _cancelButton;

        LoadWindows();
    }

    private void LoadWindows()
    {
        _listBox.Items.Clear();
        foreach (var window in WindowEnumerator.GetVisibleWindows())
        {
            _listBox.Items.Add(window);
        }
    }

    private void AcceptSelection()
    {
        if (_listBox.SelectedItem is TargetWindow window)
        {
            SelectedWindow = window;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
