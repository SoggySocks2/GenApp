using GenApp.Domain.Customers;
using GenApp.Domain.Customers.Enums;

namespace GenApp.Shared.Tests.Domain.Customers;

public record ContactBuilder
{
    public ContactType Type { get; init; } = ContactType.Email;
    public DateTime Date { get; init; } = DateTime.UtcNow;
    public string? Notes { get; init; } = "Default note";

    public Contact Build()
    {
        return new Contact(Type, Date, Notes);
    }
}