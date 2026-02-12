using GenApp.Domain.Customers;

namespace GenApp.Shared.Tests.Domain.Customers;

public record AddressBuilder
{
    public string Street { get; init; } = "123 Default St";
    public string? City { get; init; }
    public string? State { get; init; }
    public string? ZipCode { get; init; }
    public string? Country { get; init; }

    public Address Build()
    {
        return new Address
        {
            Street = Street,
            City = City,
            State = State,
            ZipCode = ZipCode,
            Country = Country
        };
    }
}
