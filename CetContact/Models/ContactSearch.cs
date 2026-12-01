namespace CetContact.Models;

public static class ContactSearch
{
    // Returns true if the name, email or any phone number contains the search text.
    public static bool Matches(PhoneContact contact, string? searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
            return true;

        var term = searchText.Trim();
        var phoneTerm = term.Replace(" ", ""); // "0555 000" also finds "0555000..."

        return ContainsText(contact.Name, term)
            || ContainsText(contact.Email, term)
            || contact.Phones.Any(p => p.Number.Contains(phoneTerm));
    }

    // Ignores upper/lower case. The first check uses the device language (e.g., Turkish i/İ).
    private static bool ContainsText(string? text, string term)
    {
        if (text == null) return false;

        return text.Contains(term, StringComparison.CurrentCultureIgnoreCase)
            || text.Contains(term, StringComparison.OrdinalIgnoreCase);
    }
}