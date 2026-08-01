namespace ScrnCapter;

internal sealed class PromptForm : Form
{
    private readonly TextBox _textBox;

    public string InputText => _textBox.Text;

    public PromptForm(string title, string label, string initialValue)
    {
        Text = title;
        Width = 380;
        Height = 170;
        StartPosition = FormStartPosition.CenterScreen;
        MinimizeBox = false;
        MaximizeBox = false;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        ShowIcon = false;

        var promptLabel = new Label { Text = label, Left = 12, Top = 15, Width = 340 };

        _textBox = new TextBox { Left = 12, Top = 40, Width = 340, Text = initialValue };

        var okButton = new Button { Text = "OK", Left = 176, Top = 75, Width = 85, Height = 36, DialogResult = DialogResult.OK };
        var cancelButton = new Button { Text = "キャンセル", Left = 267, Top = 75, Width = 85, Height = 36, DialogResult = DialogResult.Cancel };

        Controls.Add(promptLabel);
        Controls.Add(_textBox);
        Controls.Add(okButton);
        Controls.Add(cancelButton);

        AcceptButton = okButton;
        CancelButton = cancelButton;
    }
}
