using System.Windows;
using AlphaTab.Samples.Wpf.Data;
using AlphaTab.Samples.Wpf.ViewModel;

namespace AlphaTab.Samples.Wpf;

public partial class App
{
    private MainViewModel? _viewModel;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // The view model owns the engine: it lives as long as the application, the views only display it.
        _viewModel = new MainViewModel(new DialogService());
        MainWindow = new MainWindow { DataContext = _viewModel };
        MainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _viewModel?.Dispose();
        base.OnExit(e);
    }
}
