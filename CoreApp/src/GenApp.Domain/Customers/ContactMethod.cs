using GenApp.Domain.Customers.Enums;
using System.Text.RegularExpressions;

namespace GenApp.Domain.Customers;

public partial class ContactMethod
{
    public ContactMethodType Type { get; }

    public string Value { get; }

    public ContactMethod(ContactMethodType type, string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value must be provided.", nameof(value));
        }

        Validate(type, value);

        Type = type;
        Value = value;
    }

    private static void Validate(ContactMethodType type, string value)
    {
        bool isValid = type switch
        {
            ContactMethodType.Email => EmailRegex().IsMatch(value),
            ContactMethodType.HomePhone or ContactMethodType.MobilePhone => PhoneRegex().IsMatch(value),
            _ => true
        };

        if (!isValid)
        {
            throw new ArgumentException($"The value '{value}' is invalid for the contact type {type}.", nameof(value));
        }
    }

    // Basic email validation
    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();

    // Allows +, -, (, ), spaces, and digits. Adjust pattern as needed for specific locale requirements.
    [GeneratedRegex(@"^[\d\+\-\(\)\s]+$")]
    private static partial Regex PhoneRegex();
}