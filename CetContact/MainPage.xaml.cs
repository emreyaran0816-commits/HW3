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
    
    private void OnPhoneTextChanged(object? sender, TextChangedEventArgs e)
    {
        try
        {
            if (sender is not Entry entry) return;

            var text = e.NewTextValue ?? "";
            var digits = new string(text.Where(char.IsAsciiDigit).ToArray());

            if (text == digits)
            {
                var oldText = e.OldTextValue ?? "";
                if (oldText.All(char.IsAsciiDigit))
                    _viewModel.PhoneWarning = "";

                return;
            }

            _viewModel.PhoneWarning = "Phone numbers can contain digits only.";
            entry.Text = digits; // This runs the method again.
        }
        catch (Exception ex)
        {
            _ = ContactViewModel.ShowErrorAsync(ex);
        }
    }
}