namespace AlphaTab.Samples.Wpf.Data;

public interface IDialogService
{
    /// <summary>Asks the user for a music file to open.</summary>
    /// <returns>The path of the file, or <c>null</c> when the user cancels.</returns>
    string? OpenFile();
}
