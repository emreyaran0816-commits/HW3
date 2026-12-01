namespace CetContact.Models;

public static class ContactSearch
{
    public static bool Matches(PhoneContact contact, string? searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
            return true;

        var term = searchText.Trim();
        var phoneTerm = term.Replace(" ", ""); 

        return ContainsText(contact.Name, term)
            || ContainsText(contact.Email, term)
            || contact.Phones.Any(p => p.Number.Contains(phoneTerm));
    }

    private static bool ContainsText(string? text, string term)
    {
        if (text == null) return false;

        return text.Contains(term, StringComparison.CurrentCultureIgnoreCase)
            || text.Contains(term, StringComparison.OrdinalIgnoreCase);
    }
}