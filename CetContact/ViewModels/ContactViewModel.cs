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
        private List<PhoneContact> _allContacts = [];

    public ContactViewModel(CetContactDatabase database)
    {
        _database = database;
    }

    public ObservableCollection<PhoneContact> Contacts { get; } = [];

    public ObservableCollection<PhoneEntry> Phones { get; } = [new PhoneEntry()];

    [ObservableProperty]
    public partial string Name { get; set; } = "";

    [ObservableProperty]
    public partial string Email { get; set; } = "";
    
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasPhoneWarning))]
    public partial string PhoneWarning { get; set; } = "";

    public bool HasPhoneWarning => PhoneWarning != "";
    
    [ObservableProperty]
    public partial string SearchText { get; set; } = "";

    partial void OnSearchTextChanged(string value)
    {
        try
        {
            ApplyFilter();
        }
        catch (Exception ex)
        {
            _ = ShowErrorAsync(ex);
        }
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SaveButtonText))]
    public partial PhoneContact? SelectedContact { get; set; }

    public string SaveButtonText => SelectedContact == null ? "Add" : "Update";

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
            
            SearchText = ""; 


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

    private void LoadContacts()
    {
        _allContacts = _database.GetAll();
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        var matches = _allContacts
            .Where(c => ContactSearch.Matches(c, SearchText))
            .ToList();

        if (SelectedContact != null && !matches.Contains(SelectedContact))
            ResetForm();

        for (int i = Contacts.Count - 1; i >= 0; i--)
        {
            if (!matches.Contains(Contacts[i]))
                Contacts.RemoveAt(i);
        }

        for (int i = 0; i < matches.Count; i++)
        {
            if (i >= Contacts.Count || Contacts[i] != matches[i])
                Contacts.Insert(i, matches[i]);
        }
    }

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
            foreach (var phone in contact.Phones)
                Phones.Add(new PhoneEntry { Number = phone.Number });
        }

        if (Phones.Count == 0)
            Phones.Add(new PhoneEntry());
    }

    public static async Task ShowErrorAsync(Exception ex)
    {
        Debug.WriteLine(ex);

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