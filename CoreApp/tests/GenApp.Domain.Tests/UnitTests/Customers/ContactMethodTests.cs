using AwesomeAssertions;
using GenApp.Domain.Customers.Enums;
using GenApp.Shared.Tests.Domain.Customers;

namespace GenApp.Domain.Tests.UnitTests.Customers;

public class ContactMethodTests
{
    [Theory]
    [InlineData("test@example.com")]
    [InlineData("user.name@domain.co.uk")]
    public void Constructor_ShouldInitialize_WhenEmailIsValid(string email)
    {
        var type = ContactMethodType.Email;

        var sut = new ContactMethodBuilder
        {
            Type = type,
            Value = email
        }
        .Build();

        sut.Type.Should().Be(type);
        sut.Value.Should().Be(email);
    }

    [Theory]
    [InlineData("1234567890")]
    [InlineData("+1-555-0199")]
    [InlineData("(555) 123-4567")]
    [InlineData("123 456 7890")]
    public void Constructor_ShouldInitialize_WhenPhoneIsValid(string phone)
    {
        var type = ContactMethodType.MobilePhone;

        var sut = new ContactMethodBuilder
        {
            Type = type,
            Value = phone
        }
        .Build();

        sut.Type.Should().Be(type);
        sut.Value.Should().Be(phone);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Constructor_ShouldThrowArgumentException_WhenValueIsMissing(string? value)
    {
        var builder = new ContactMethodBuilder
        {
            Type = ContactMethodType.Email,
            Value = value!
        };

        var act = () => builder.Build();

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Constructor_ShouldThrowArgumentException_WhenEmailFormatIsInvalid()
    {
        var builder = new ContactMethodBuilder
        {
            Type = ContactMethodType.Email,
            Value = "invalid-email-format"
        };

        var act = () => builder.Build();

        act.Should().Throw<ArgumentException>()
            .WithMessage("*invalid for the contact type*");
    }

    [Fact]
    public void Constructor_ShouldThrowArgumentException_WhenPhoneFormatIsInvalid()
    {
        var builder = new ContactMethodBuilder
        {
            Type = ContactMethodType.HomePhone,
            Value = "123-abc-456"
        };

        var act = () => builder.Build();

        act.Should().Throw<ArgumentException>()
            .WithMessage("*invalid for the contact type*");
    }

    [Fact]
    public void Constructor_ShouldSkipValidation_ForUnknownTypes()
    {
        var type = (ContactMethodType)999;
        var value = "Any string value";

        var sut = new ContactMethodBuilder
        {
            Type = type,
            Value = value
        }
        .Build();

        sut.Type.Should().Be(type);
        sut.Value.Should().Be(value);
    }
}
