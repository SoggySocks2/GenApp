using GenApp.Domain.Customers;
using GenApp.Domain.Customers.Enums;

namespace GenApp.Shared.Tests.Domain.Customers;

public record ContactMethodBuilder
{
    public ContactMethodType Type { get; init; } = ContactMethodType.Email;
    public string Value { get; init; } = "test@example.com";

    public ContactMethod Build()
    {
        return new ContactMethod(Type, Value);
    }
}
