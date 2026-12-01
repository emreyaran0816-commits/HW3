using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using CetContact.Data;
using CetContact.Models;

namespace CetContact.ViewModels;

public partial class ContactViewModel : ObservableObject
{
    private readonly CetContactDatabase _database;
    private bool _isLoaded;

    public ContactViewModel(CetContactDatabase database)
    {
        _database = database;
    }

    // ObservableCollection tells the list on screen when items are added/removed.
    public ObservableCollection<PhoneContact> Contacts { get; } = [];

    // The phone rows in the form. There is always at least one row.
    public ObservableCollection<PhoneEntry> Phones { get; } = [new PhoneEntry()];

    // [ObservableProperty] generates the property-changed code for us.
    [ObservableProperty]
    public partial string Name { get; set; } = "";

    [ObservableProperty]
    public partial string Email { get; set; } = "";
    
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasPhoneWarning))]
    public partial string PhoneWarning { get; set; } = "";

    public bool HasPhoneWarning => PhoneWarning != "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SaveButtonText))]
    public partial PhoneContact? SelectedContact { get; set; }

    public string SaveButtonText => SelectedContact == null ? "Add" : "Update";

    // Runs automatically when SelectedContact changes: copy its values into the form.
    partial void OnSelectedContactChanged(PhoneContact? value)
    {
        try
        {
            FillForm(value);
        }
        catch (Exception ex)
        {
            _ = ShowErrorAsync(ex);
        }
    }

    // MainPage calls this when it appears, so alerts can be shown.
    public async Task InitializeAsync()
    {
        try
        {
            if (_isLoaded) return;

            LoadContacts();
            _isLoaded = true;
        }
        catch (Exception ex)
        {
            await ShowErrorAsync(ex);
        }
    }

    // [RelayCommand] generates a "SaveCommand" property that buttons can bind to.
    [RelayCommand]
    private async Task SaveAsync()
    {
        try
        {
                        var warning = ContactValidator.Validate(Name, Email, GetFormPhones());
            if (warning != null)
            {
                await ShowAlertAsync("Invalid input", warning);
                return;
            }

            var contact = new PhoneContact
            {
                Name = Name.Trim(),
                Email = Email.Trim(),
                Phones = GetFormPhones()
            };

            if (SelectedContact == null)
            {
                _database.AddContact(contact);
            }
            else
            {
                contact.Id = SelectedContact.Id;
                _database.Update(contact);
            }

            ResetForm();
            LoadContacts();
        }
        catch (Exception ex)
        {
            await ShowErrorAsync(ex);
        }
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        try
        {
                        if (SelectedContact == null)
            {
                await ShowAlertAsync("No contact selected", "Please select a contact to delete.");
                return;
            }

            _database.Delete(SelectedContact.Id);
            ResetForm();
            LoadContacts();
        }
        catch (Exception ex)
        {
            await ShowErrorAsync(ex);
        }
    }

    [RelayCommand]
    private async Task ClearAsync()
    {
        try
        {
            ResetForm();
        }
        catch (Exception ex)
        {
            await ShowErrorAsync(ex);
        }
    }

    [RelayCommand]
    private async Task AddPhoneAsync()
    {
        try
        {
            Phones.Add(new PhoneEntry());
        }
        catch (Exception ex)
        {
            await ShowErrorAsync(ex);
        }
    }

    [RelayCommand]
    private async Task RemovePhoneAsync(PhoneEntry? phone)
    {
        try
        {
            if (phone == null) return;

            Phones.Remove(phone);
            if (Phones.Count == 0)
                Phones.Add(new PhoneEntry());
        }
        catch (Exception ex)
        {
            await ShowErrorAsync(ex);
        }
    }

    // The helpers below are called inside the try-catch blocks above.
    private void LoadContacts()
    {
        var contacts = _database.GetAll();

        Contacts.Clear();
        foreach (var contact in contacts)
            Contacts.Add(contact);
    }

    // Empty rows are skipped.
    private List<PhoneEntry> GetFormPhones()
    {
        return Phones
            .Where(p => !string.IsNullOrWhiteSpace(p.Number))
            .Select(p => new PhoneEntry { Number = p.Number.Trim() })
            .ToList();
    }

    private void ResetForm()
    {
        SelectedContact = null;
        FillForm(null);
    }

    private void FillForm(PhoneContact? contact)
    {
        Name = contact?.Name ?? "";
        Email = contact?.Email ?? "";
        PhoneWarning = "";

        Phones.Clear();
        if (contact != null)
        {
            // Use copies, so the saved contact does not change before Update is pressed.
            foreach (var phone in contact.Phones)
                Phones.Add(new PhoneEntry { Number = phone.Number });
        }

        if (Phones.Count == 0)
            Phones.Add(new PhoneEntry());
    }

    public static async Task ShowErrorAsync(Exception ex)
    {
        Debug.WriteLine(ex);

        // Database errors already have a clear message for the user.
        var message = ex is InvalidOperationException
            ? ex.Message
            : "Something went wrong. Please try again.";

        await ShowAlertAsync("Error", message);
    }

    private static async Task ShowAlertAsync(string title, string message)
    {
        try
        {
            if (Shell.Current != null)
                await Shell.Current.DisplayAlertAsync(title, message, "OK");
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
        }
    }
}