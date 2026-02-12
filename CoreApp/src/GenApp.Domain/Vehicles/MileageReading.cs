namespace GenApp.Domain.Vehicles;

public class MileageReading
{
    public DateOnly Date { get; private set; }
    public int Mileage { get; private set; }

    public MileageReading(DateOnly date, int mileage)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(date, DateOnly.FromDateTime(DateTime.UtcNow));
        ArgumentOutOfRangeException.ThrowIfNegative(mileage);

        Date = date;
        Mileage = mileage;
    }
}