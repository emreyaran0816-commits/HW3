using CetContact.ViewModels;

namespace CetContact;

public partial class MainPage : ContentPage
{
    private readonly ContactViewModel _viewModel;

    public MainPage(ContactViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.InitializeAsync(); // Errors are handled inside this method.
    }
}