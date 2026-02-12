using AwesomeAssertions;
using GenApp.Domain.Customers;
using GenApp.Domain.Customers.Enums;
using GenApp.Shared.Tests.Domain.Customers;
using GenApp.Shared.Tests.Domain.Vehicles;

namespace GenApp.Domain.Tests.UnitTests.Customers;

public class CustomerTests
{
    private readonly PersonName _validName = new PersonNameBuilder().Build();
    private readonly Address _validAddress = new AddressBuilder().Build();
    private readonly CustomerStatus _validStatus = CustomerStatus.Active;

    [Fact]
    public void Constructor_ShouldInitialize_WhenArgumentsAreValid()
    {
        var sut = new CustomerBuilder
        {
            Name = _validName,
            Address = _validAddress,
            Status = _validStatus
        }
        .Build();

        sut.Id.Should().NotBeEmpty();
        sut.Name.Should().Be(_validName);
        sut.Address.Should().Be(_validAddress);
        sut.Status.Should().Be(_validStatus);

        sut.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        sut.LastModifiedAt.Should().Be(sut.CreatedAt);

        sut.DateOfBirth.Should().BeNull();
        sut.ContactMethods.Should().BeEmpty();
        sut.Vehicles.Should().BeEmpty();
        sut.Contacts.Should().BeEmpty();
    }

    [Fact]
    public void Constructor_ShouldThrowArgumentNullException_WhenNameIsNull()
    {
        var builder = new CustomerBuilder
        {
            Name = null!,
            Address = _validAddress,
            Status = _validStatus
        };

        var act = () => builder.Build();

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Constructor_ShouldThrowArgumentNullException_WhenAddressIsNull()
    {
        var builder = new CustomerBuilder
        {
            Name = _validName,
            Address = null!,
            Status = _validStatus
        };

        var act = () => builder.Build();

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void AddContact_ShouldAddContact_WhenValid()
    {
        var sut = new CustomerBuilder().Build();
        var contact = new ContactBuilder().Build();

        sut.AddContact(contact);

        sut.Contacts.Should().ContainSingle()
            .Which.Should().Be(contact);
    }

    [Fact]
    public void AddContact_ShouldThrowArgumentNullException_WhenNull()
    {
        var sut = new CustomerBuilder().Build();

        var act = () => sut.AddContact(null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void AddContactMethod_ShouldAddMethod_WhenValid()
    {
        var sut = new CustomerBuilder().Build();
        var method = new ContactMethodBuilder
        {
            Type = ContactMethodType.Email,
            Value = "test@example.com"
        }
        .Build();

        sut.AddContactMethod(method);

        sut.ContactMethods.Should().ContainSingle()
            .Which.Should().Be(method);
    }

    [Fact]
    public void AddContactMethod_ShouldThrowArgumentNullException_WhenNull()
    {
        var sut = new CustomerBuilder().Build();

        var act = () => sut.AddContactMethod(null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void AddVehicle_ShouldAddVehicle_WhenValid()
    {
        var sut = new CustomerBuilder().Build();
        var vehicle = new VehicleBuilder
        {
            Make = "Toyota",
            Model = "Corolla",
            Vin = "12345ABC",
            Year = 2022
        }
        .Build();

        sut.AddVehicle(vehicle);

        sut.Vehicles.Should().ContainSingle()
            .Which.Should().Be(vehicle);
    }

    [Fact]
    public void AddVehicle_ShouldThrowArgumentNullException_WhenNull()
    {
        var sut = new CustomerBuilder().Build();

        var act = () => sut.AddVehicle(null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void SetAddress_ShouldUpdateAddress_WhenValid()
    {
        var sut = new CustomerBuilder().Build();
        var newAddress = new AddressBuilder { Street = "456 New St" }.Build();

        sut.SetAddress(newAddress);

        sut.Address.Should().Be(newAddress);
    }

    [Fact]
    public void SetAddress_ShouldThrowArgumentNullException_WhenNull()
    {
        var sut = new CustomerBuilder().Build();

        var act = () => sut.SetAddress(null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void SetDateOfBirth_ShouldUpdateDate_WhenValidPastDate()
    {
        var sut = new CustomerBuilder().Build();
        var dob = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-30));

        sut.SetDateOfBirth(dob);

        sut.DateOfBirth.Should().Be(dob);
    }

    [Fact]
    public void SetDateOfBirth_ShouldThrowArgumentOutOfRangeException_WhenFutureDate()
    {
        var sut = new CustomerBuilder().Build();
        var futureDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1));

        var act = () => sut.SetDateOfBirth(futureDate);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void SetName_ShouldUpdateName_WhenValid()
    {
        var sut = new CustomerBuilder().Build();
        var newName = new PersonNameBuilder
        {
            FirstName = "Jane",
            LastName = "Smith"
        }
        .Build();

        sut.SetName(newName);

        sut.Name.Should().Be(newName);
    }

    [Fact]
    public void SetName_ShouldThrowArgumentNullException_WhenNull()
    {
        var sut = new CustomerBuilder().Build();

        var act = () => sut.SetName(null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void SetStatus_ShouldUpdateStatus()
    {
        var sut = new CustomerBuilder().Build();
        var newStatus = CustomerStatus.Inactive;

        sut.SetStatus(newStatus);

        sut.Status.Should().Be(newStatus);
    }
}
