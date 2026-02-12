using GenApp.Domain.Customers;

namespace GenApp.Shared.Tests.Domain.Customers;

public record PersonNameBuilder
{
    public string? FirstName { get; init; } = "John";
    public string? LastName { get; init; } = "Doe";
    public string? Title { get; init; }

    public PersonName Build()
    {
        return new PersonName(FirstName, LastName, Title);
    }
}
