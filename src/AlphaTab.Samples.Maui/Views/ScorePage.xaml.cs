using AlphaTab.Samples.Maui.ViewModels;

namespace AlphaTab.Samples.Maui.Views;

public partial class ScorePage : ContentPage
{
    public ScorePage(PlayerViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
