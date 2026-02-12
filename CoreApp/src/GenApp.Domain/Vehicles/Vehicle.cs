using GenApp.Domain.Customers;
using GenApp.Domain.Vehicles.Enums;

namespace GenApp.Domain.Vehicles;

public class Vehicle
{
    private readonly List<MileageReading> _mileageReadings = [];

    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid CustomerId { get; private set; }

    public Customer? Customer { get; private set; } = default!;

    public string Make { get; private set; } = default!;

    public string Model { get; private set; } = default!;

    public int? Year { get; private set; }

    public string? Vin { get; private set; }

    public string? VRM { get; private set; }

    public string? Color { get; private set; }

    public string? TrimLevel { get; private set; }

    public FuelType? FuelType { get; private set; }

    public TransmissionType? TransmissionType { get; private set; }

    public BodyType? BodyType { get; private set; }

    public decimal? PurchasePrice { get; private set; }

    public DateOnly? PurchaseDate { get; private set; }

    public DateOnly? LastServiceDate { get; private set; }

    public DateOnly? RegistrationExpiry { get; private set; }

    public bool IsActive { get; private set; } = true;

    public DateTime CreatedAt { get; private set; }

    public DateTime? LastModifiedAt { get; private set; }

    public IEnumerable<MileageReading> MileageReadings => _mileageReadings.AsReadOnly();

    public Vehicle(Guid customerId, string make, string model)
    {
        if (customerId == Guid.Empty)
        {
            throw new ArgumentException("Customer ID is required.", nameof(customerId));
        }

        CustomerId = customerId;
        SetMake(make);
        SetModel(model);

        CreatedAt = DateTime.UtcNow;
        LastModifiedAt = CreatedAt;
    }

    public void SetMake(string make)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(make);
        Make = make;
    }

    public void SetModel(string model)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(model);
        Model = model;
    }

    public void SetYear(int? year)
    {
        Year = year;
    }

    public void SetVin(string? vin)
    {
        Vin = vin;
    }

    public void SetVRM(string? vrm)
    {
        VRM = vrm;
    }

    public void SetColor(string? color)
    {
        Color = color;
    }

    public void SetTrimLevel(string? trimLevel)
    {
        TrimLevel = trimLevel;
    }

    public void SetFuelType(FuelType? fuelType)
    {
        FuelType = fuelType;
    }

    public void SetTransmissionType(TransmissionType? transmissionType)
    {
        TransmissionType = transmissionType;
    }

    public void SetBodyType(BodyType? bodyType)
    {
        BodyType = bodyType;
    }

    public void SetPurchasePrice(decimal? purchasePrice)
    {
        PurchasePrice = purchasePrice;
    }

    public void SetPurchaseDate(DateOnly? purchaseDate)
    {
        PurchaseDate = purchaseDate;
    }

    public void SetLastServiceDate(DateOnly? lastServiceDate)
    {
        LastServiceDate = lastServiceDate;
    }

    public void SetRegistrationExpiry(DateOnly? registrationExpiry)
    {
        RegistrationExpiry = registrationExpiry;
    }

    public void SetIsActive(bool isActive)
    {
        IsActive = isActive;
    }

    public void AddMileageReading(MileageReading mileageReading)
    {
        ArgumentNullException.ThrowIfNull(mileageReading);
        _mileageReadings.Add(mileageReading);
    }
}