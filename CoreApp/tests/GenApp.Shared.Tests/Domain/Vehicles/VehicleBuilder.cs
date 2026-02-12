using GenApp.Domain.Vehicles;
using GenApp.Domain.Vehicles.Enums;

namespace GenApp.Shared.Tests.Domain.Vehicles;

public record VehicleBuilder
{
    public Guid CustomerId { get; set; } = Guid.NewGuid();
    public string Make { get; set; } = "Toyota";
    public string Model { get; set; } = "Corolla";
    public int? Year { get; set; } = 2023;
    public string? Vin { get; set; } = "ABC1234567890";
    public string? VRM { get; set; } = "VRM123";
    public string? Color { get; set; } = "Blue";
    public string? TrimLevel { get; set; } = "LE";
    public FuelType? FuelType { get; set; }
    public TransmissionType? TransmissionType { get; set; }
    public BodyType? BodyType { get; set; }
    public decimal? PurchasePrice { get; set; }
    public DateOnly? PurchaseDate { get; set; }
    public DateOnly? LastServiceDate { get; set; }
    public DateOnly? RegistrationExpiry { get; set; }
    public bool IsActive { get; set; } = true;
    public List<MileageReading> MileageReadings { get; set; } = [];

    public Vehicle Build()
    {
        var vehicle = new Vehicle(CustomerId, Make, Model);

        vehicle.SetYear(Year);
        vehicle.SetVin(Vin);
        vehicle.SetVRM(VRM);
        vehicle.SetColor(Color);
        vehicle.SetTrimLevel(TrimLevel);
        vehicle.SetFuelType(FuelType);
        vehicle.SetTransmissionType(TransmissionType);
        vehicle.SetBodyType(BodyType);
        vehicle.SetPurchasePrice(PurchasePrice);
        vehicle.SetPurchaseDate(PurchaseDate);
        vehicle.SetLastServiceDate(LastServiceDate);
        vehicle.SetRegistrationExpiry(RegistrationExpiry);
        vehicle.SetIsActive(IsActive);

        foreach (var reading in MileageReadings)
        {
            vehicle.AddMileageReading(reading);
        }

        return vehicle;
    }
}
