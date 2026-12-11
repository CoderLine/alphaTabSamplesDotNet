using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using AlphaTab.Samples.Avalonia.ViewModels;

namespace AlphaTab.Samples.Avalonia.Views;

public partial class MainWindow : Window
{
    private static readonly FilePickerFileType MusicFiles = new("Music files")
    {
        Patterns = ["*.gp", "*.gp3", "*.gp4", "*.gp5", "*.gpx", "*.musicxml", "*.mxl", "*.xml", "*.cap", "*.atex"]
    };

    public MainWindow()
    {
        InitializeComponent();
    }

    private async void OnOpenFileClick(object? sender, RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Open music sheet",
            FileTypeFilter = [MusicFiles, FilePickerFileTypes.All]
        });
        if (files.Count > 0 && DataContext is MainViewModel viewModel)
        {
            viewModel.OpenFile(files[0].Path);
        }
    }
}
