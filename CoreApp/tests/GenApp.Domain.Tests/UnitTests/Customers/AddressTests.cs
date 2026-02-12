using AwesomeAssertions;
using GenApp.Shared.Tests.Domain.Customers;

namespace GenApp.Domain.Tests.UnitTests.Customers;

public class AddressTests
{
    [Fact]
    public void Constructor_ShouldInitializeWithRequiredProperties()
    {
        var street = "123 Main St";

        var address = new AddressBuilder
        {
            Street = street
        }.Build();

        address.Street.Should().Be(street);
        address.City.Should().BeNull();
        address.State.Should().BeNull();
        address.ZipCode.Should().BeNull();
        address.Country.Should().BeNull();
    }

    [Fact]
    public void Properties_ShouldSetAndRetrieveValues()
    {
        var street = "123 Main St";
        var city = "Metropolis";
        var state = "NY";
        var zipCode = "10001";
        var country = "USA";

        var address = new AddressBuilder
        {
            Street = street,
            City = city,
            State = state,
            ZipCode = zipCode,
            Country = country
        }.Build();

        address.Street.Should().Be(street);
        address.City.Should().Be(city);
        address.State.Should().Be(state);
        address.ZipCode.Should().Be(zipCode);
        address.Country.Should().Be(country);
    }
}
