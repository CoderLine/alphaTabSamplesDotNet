using System.Windows;
using Microsoft.Win32;

namespace AlphaTab.Samples.Wpf.Data;

public class DialogService : IDialogService
{
    public string? OpenFile()
    {
        var dialog = new OpenFileDialog
        {
            Filter = "Music files|*.gp;*.gp3;*.gp4;*.gp5;*.gpx;*.musicxml;*.mxl;*.xml;*.cap;*.atex|All files|*.*"
        };
        return dialog.ShowDialog(Application.Current.MainWindow) == true ? dialog.FileName : null;
    }
}
