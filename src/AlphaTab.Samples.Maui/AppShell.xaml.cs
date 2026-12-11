using AlphaTab.Samples.Maui.Views;

namespace AlphaTab.Samples.Maui;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("details", typeof(DetailsPage));
    }
}
