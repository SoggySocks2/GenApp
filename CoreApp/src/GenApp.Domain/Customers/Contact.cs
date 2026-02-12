using GenApp.Domain.Customers.Enums;

namespace GenApp.Domain.Customers;

public class Contact
{
    public ContactType Type { get; private set; }
    public DateTime Date { get; private set; }
    public string? Notes { get; private set; }

    public Contact(ContactType type, DateTime date, string? notes = null)
    {
        if (date > DateTime.UtcNow)
            throw new ArgumentOutOfRangeException(nameof(date), "Contact date cannot be in the future.");

        Type = type;
        Date = date;
        Notes = notes;
    }
}