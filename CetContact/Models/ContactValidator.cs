using System.Text.RegularExpressions;

namespace CetContact.Models;

public static class ContactValidator
{
    private const int MaxPhoneLength = 15;

    private const string EmailPattern =
        @"^[A-Za-z0-9_%+-]+(\.[A-Za-z0-9_%+-]+)*@([A-Za-z0-9]([A-Za-z0-9-]*[A-Za-z0-9])?\.)+[A-Za-z]{2,}$";

    // Returns a warning message, or null if everything is valid.
    public static string? Validate(string? name, string? email, List<PhoneEntry> phones)
    {
        if (string.IsNullOrWhiteSpace(name))
            return "Please enter a name.";

        if (phones.Count == 0)
            return "Please enter at least one phone number.";

        foreach (var phone in phones)
        {
            if (!phone.Number.All(char.IsAsciiDigit))
                return "Phone numbers can contain digits only.";

            if (phone.Number.Length > MaxPhoneLength)
                return $"A phone number can have at most {MaxPhoneLength} digits.";
        }

        if (phones.Select(p => p.Number).Distinct().Count() != phones.Count)
            return "The same phone number was entered more than once.";

        // Email is optional, but it must be valid if it is entered.
        if (!string.IsNullOrWhiteSpace(email) && !IsValidEmail(email.Trim()))
            return "Please enter a valid email address (e.g., user@domain.com).";

        return null;
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            return Regex.IsMatch(email, EmailPattern, RegexOptions.None, TimeSpan.FromMilliseconds(250));
        }
        catch (RegexMatchTimeoutException)
        {
            return false;
        }
    }
}