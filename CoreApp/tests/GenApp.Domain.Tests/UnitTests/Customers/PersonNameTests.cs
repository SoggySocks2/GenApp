using AwesomeAssertions;
using GenApp.Shared.Tests.Domain.Customers;

namespace GenApp.Domain.Tests.UnitTests.Customers;

public class PersonNameTests
{
    [Fact]
    public void Constructor_ShouldInitialize_WhenValidNamesProvided()
    {
        var firstName = "John";
        var lastName = "Doe";
        var title = "Mr.";

        var sut = new PersonNameBuilder
        {
            FirstName = firstName,
            LastName = lastName,
            Title = title
        }
        .Build();

        sut.FirstName.Should().Be(firstName);
        sut.LastName.Should().Be(lastName);
        sut.Title.Should().Be(title);
    }

    [Theory]
    [InlineData("John", "Doe", "John Doe")]
    [InlineData("John", null, "John")]
    [InlineData("", "Doe", "Doe")]
    [InlineData("  John  ", "  Doe  ", "John Doe")]
    public void FullName_ShouldFormatCorrectly(string? first, string? last, string expected)
    {
        var sut = new PersonNameBuilder
        {
            FirstName = first!,
            LastName = last!
        }
        .Build();

        sut.FullName.Should().Be(expected);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("", "")]
    [InlineData("   ", "   ")]
    [InlineData(null, "   ")]
    [InlineData("   ", null)]
    public void Constructor_ShouldThrowArgumentException_WhenBothNamesAreEmptyOrNull(string? first, string? last)
    {
        var builder = new PersonNameBuilder
        {
            FirstName = first!,
            LastName = last!
        };

        var act = () => builder.Build();

        act.Should().Throw<ArgumentException>()
            .WithMessage("At least one of the name properties must be provided.");
    }

    [Fact]
    public void FullName_ShouldTrimOuterWhitespace()
    {
        var sut = new PersonNameBuilder
        {
            FirstName = " John ",
            LastName = " Doe "
        }
        .Build();

        var result = sut.FullName;

        result.Should().Be("John Doe");
    }
}
