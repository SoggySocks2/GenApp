using AwesomeAssertions;
using GenApp.Domain.Vehicles.Enums;
using GenApp.Shared.Tests.Domain.Vehicles;

namespace GenApp.Domain.Tests.UnitTests.Vehicles;

public class VehicleTests
{
    private readonly Guid _validCustomerId = Guid.NewGuid();
    private readonly string _validMake = "Toyota";
    private readonly string _validModel = "Corolla";

    [Fact]
    public void Constructor_ShouldInitialize_WhenArgumentsAreValid()
    {
        var sut = new VehicleBuilder
        {
            CustomerId = _validCustomerId,
            Make = _validMake,
            Model = _validModel,
            Year = 2022,
            Vin = "123VIN",
            VRM = "VRM123",
            Color = "Blue",
            TrimLevel = "Standard",
            FuelType = FuelType.Petrol,
            TransmissionType = TransmissionType.Automatic,
            BodyType = BodyType.Saloon,
            PurchasePrice = 20000m,
            PurchaseDate = new DateOnly(2022, 1, 1),
            LastServiceDate = new DateOnly(2022, 6, 1),
            RegistrationExpiry = new DateOnly(2023, 1, 1),
            IsActive = true
        }
        .Build();

        sut.Id.Should().NotBeEmpty();
        sut.CustomerId.Should().Be(_validCustomerId);
        sut.Make.Should().Be(_validMake);
        sut.Model.Should().Be(_validModel);
        sut.Year.Should().Be(2022);
        sut.Vin.Should().Be("123VIN");
        sut.VRM.Should().Be("VRM123");
        sut.Color.Should().Be("Blue");
        sut.TrimLevel.Should().Be("Standard");
        sut.FuelType.Should().Be(FuelType.Petrol);
        sut.TransmissionType.Should().Be(TransmissionType.Automatic);
        sut.BodyType.Should().Be(BodyType.Saloon);
        sut.PurchasePrice.Should().Be(20000m);
        sut.PurchaseDate.Should().Be(new DateOnly(2022, 1, 1));
        sut.LastServiceDate.Should().Be(new DateOnly(2022, 6, 1));
        sut.RegistrationExpiry.Should().Be(new DateOnly(2023, 1, 1));
        sut.IsActive.Should().BeTrue();
        sut.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        sut.LastModifiedAt.Should().Be(sut.CreatedAt);
        sut.MileageReadings.Should().BeEmpty();
    }

    [Fact]
    public void Constructor_ShouldThrowArgumentException_WhenCustomerIdIsEmpty()
    {
        var act = () => new VehicleBuilder { CustomerId = Guid.Empty }.Build();

        act.Should().Throw<ArgumentException>()
            .WithMessage("Customer ID is required. (Parameter 'customerId')");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_ShouldThrowArgumentException_WhenMakeIsInvalid(string? invalidMake)
    {
        var act = () => new VehicleBuilder { Make = invalidMake! }.Build();

        act.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_ShouldThrowArgumentException_WhenModelIsInvalid(string? invalidModel)
    {
        var act = () => new VehicleBuilder { Model = invalidModel! }.Build();

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void SetMake_ShouldUpdateMake_WhenValid()
    {
        var sut = new VehicleBuilder().Build();
        var newMake = "Honda";

        sut.SetMake(newMake);

        sut.Make.Should().Be(newMake);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void SetMake_ShouldThrowArgumentException_WhenInvalid(string? invalidMake)
    {
        var sut = new VehicleBuilder().Build();

        var act = () => sut.SetMake(invalidMake!);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void SetModel_ShouldUpdateModel_WhenValid()
    {
        var sut = new VehicleBuilder().Build();
        var newModel = "Civic";

        sut.SetModel(newModel);

        sut.Model.Should().Be(newModel);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void SetModel_ShouldThrowArgumentException_WhenInvalid(string? invalidModel)
    {
        var sut = new VehicleBuilder().Build();

        var act = () => sut.SetModel(invalidModel!);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Setters_ShouldUpdateProperties()
    {
        var sut = new VehicleBuilder().Build();

        sut.SetYear(2020);
        sut.SetVin("VIN456");
        sut.SetVRM("VRM456");
        sut.SetColor("Red");
        sut.SetTrimLevel("Sport");
        sut.SetFuelType(FuelType.Diesel);
        sut.SetTransmissionType(TransmissionType.Manual);
        sut.SetBodyType(BodyType.Hatchback);
        sut.SetPurchasePrice(15000m);
        sut.SetPurchaseDate(new DateOnly(2020, 1, 1));
        sut.SetLastServiceDate(new DateOnly(2020, 6, 1));
        sut.SetRegistrationExpiry(new DateOnly(2021, 1, 1));
        sut.SetIsActive(false);

        sut.Year.Should().Be(2020);
        sut.Vin.Should().Be("VIN456");
        sut.VRM.Should().Be("VRM456");
        sut.Color.Should().Be("Red");
        sut.TrimLevel.Should().Be("Sport");
        sut.FuelType.Should().Be(FuelType.Diesel);
        sut.TransmissionType.Should().Be(TransmissionType.Manual);
        sut.BodyType.Should().Be(BodyType.Hatchback);
        sut.PurchasePrice.Should().Be(15000m);
        sut.PurchaseDate.Should().Be(new DateOnly(2020, 1, 1));
        sut.LastServiceDate.Should().Be(new DateOnly(2020, 6, 1));
        sut.RegistrationExpiry.Should().Be(new DateOnly(2021, 1, 1));
        sut.IsActive.Should().BeFalse();
    }

    [Fact]
    public void AddMileageReading_ShouldAddReading_WhenValid()
    {
        var sut = new VehicleBuilder().Build();
        var reading = new MileageReadingBuilder().Build();

        sut.AddMileageReading(reading);

        sut.MileageReadings.Should().ContainSingle().Which.Should().Be(reading);
    }

    [Fact]
    public void AddMileageReading_ShouldThrowArgumentNullException_WhenReadingIsNull()
    {
        var sut = new VehicleBuilder().Build();

        var act = () => sut.AddMileageReading(null!);

        act.Should().Throw<ArgumentNullException>();
    }
}
