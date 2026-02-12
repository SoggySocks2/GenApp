using AwesomeAssertions;
using GenApp.Domain.Customers.Enums;
using GenApp.Shared.Tests.Domain.Customers;

namespace GenApp.Domain.Tests.UnitTests.Customers;

public class ContactTests
{
    [Fact]
    public void Constructor_ShouldInitialize_WhenArgumentsAreValid()
    {
        var type = ContactType.Email;
        var date = DateTime.UtcNow;
        var notes = "Discussed new contract";

        var sut = new ContactBuilder
        {
            Type = type,
            Date = date,
            Notes = notes
        }
        .Build();

        sut.Type.Should().Be(type);
        sut.Date.Should().Be(date);
        sut.Notes.Should().Be(notes);
    }

    [Fact]
    public void Constructor_ShouldInitialize_WhenNotesAreNull()
    {
        var sut = new ContactBuilder
        {
            Notes = null
        }
        .Build();

        sut.Notes.Should().BeNull();
    }

    [Fact]
    public void Constructor_ShouldThrowArgumentOutOfRangeException_WhenDateIsFuture()
    {
        var futureDate = DateTime.UtcNow.AddSeconds(10); // Adding a small buffer to ensure it's definitely in the future

        var builder = new ContactBuilder
        {
            Date = futureDate
        };

        var act = () => builder.Build();

        act.Should().Throw<ArgumentOutOfRangeException>()
            .WithMessage("Contact date cannot be in the future. (Parameter 'date')");
    }
}