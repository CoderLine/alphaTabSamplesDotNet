using AlphaTab.Samples.Maui.ViewModels;

namespace AlphaTab.Samples.Maui.Views;

public partial class DetailsPage : ContentPage
{
    public DetailsPage(PlayerViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
