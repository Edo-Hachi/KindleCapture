namespace ScrnCapter;

internal readonly record struct TargetWindow(nint Handle, string Title, string ProcessName)
{
    public override string ToString() => $"{ProcessName} - {Title}";
}
