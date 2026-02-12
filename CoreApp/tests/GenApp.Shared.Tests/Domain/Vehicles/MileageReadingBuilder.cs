using GenApp.Domain.Vehicles;

namespace GenApp.Shared.Tests.Domain.Vehicles;

public record MileageReadingBuilder
{
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public int Mileage { get; set; } = 1000;

    public MileageReading Build()
    {
        return new MileageReading(Date, Mileage);
    }
}
