using AlphaTab.Samples.Maui.ViewModels;

namespace AlphaTab.Samples.Maui;

public partial class App : Application
{
    private readonly PlayerViewModel _player;

    public App(PlayerViewModel player)
    {
        InitializeComponent();
        _player = player;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(new AppShell()) { Title = "alphaTab MAUI Sample" };
        window.Destroying += (_, _) => _player.Dispose();
        return window;
    }
}
