using AwesomeAssertions;
using GenApp.Shared.Tests.Domain.Vehicles;

namespace GenApp.Domain.Tests.UnitTests.Vehicles;

public class MileageReadingTests
{
    [Fact]
    public void Constructor_ShouldInitialize_WhenArgumentsAreValid()
    {
        var date = DateOnly.FromDateTime(DateTime.UtcNow);
        var mileage = 15000;

        var sut = new MileageReadingBuilder
        {
            Date = date,
            Mileage = mileage
        }
        .Build();

        sut.Date.Should().Be(date);
        sut.Mileage.Should().Be(mileage);
    }

    [Fact]
    public void Constructor_ShouldThrowArgumentOutOfRangeException_WhenDateIsFuture()
    {
        var futureDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1));
        var mileage = 1000;

        var builder = new MileageReadingBuilder
        {
            Date = futureDate,
            Mileage = mileage
        };

        var act = () => builder.Build();

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Constructor_ShouldThrowArgumentOutOfRangeException_WhenMileageIsNegative()
    {
        var date = DateOnly.FromDateTime(DateTime.UtcNow);
        var mileage = -1;

        var builder = new MileageReadingBuilder
        {
            Date = date,
            Mileage = mileage
        };

        var act = () => builder.Build();

        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
