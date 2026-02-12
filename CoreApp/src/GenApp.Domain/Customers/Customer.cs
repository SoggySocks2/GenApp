using GenApp.Domain.Customers.Enums;
using GenApp.Domain.Vehicles;

namespace GenApp.Domain.Customers;

public class Customer
{
    private readonly List<ContactMethod> _contactMethods = [];
    private readonly List<Vehicle> _vehicles = [];
    private readonly List<Contact> _contacts = [];

    public Address Address { get; private set; } = default!;

    public DateTime CreatedAt { get; private set; }

    public DateOnly? DateOfBirth { get; private set; } = default!;

    public Guid Id { get; private set; } = Guid.NewGuid();

    public DateTime? LastModifiedAt { get; private set; }

    public PersonName Name { get; private set; } = default!;

    public CustomerStatus Status { get; private set; }

    public IEnumerable<ContactMethod> ContactMethods => _contactMethods.AsReadOnly();

    public IEnumerable<Vehicle> Vehicles => _vehicles.AsReadOnly();

    public IEnumerable<Contact> Contacts => _contacts.AsReadOnly();

    public Customer(PersonName name, Address address, CustomerStatus status)
    {
        SetName(name);
        SetAddress(address);
        SetStatus(status);

        CreatedAt = DateTime.UtcNow;
        LastModifiedAt = CreatedAt;
    }

    public void AddContact(Contact contact)
    {
        ArgumentNullException.ThrowIfNull(contact);
        _contacts.Add(contact);
    }

    public void AddContactMethod(ContactMethod contactMethod)
    {
        ArgumentNullException.ThrowIfNull(contactMethod);
        _contactMethods.Add(contactMethod);
    }

    public void AddVehicle(Vehicle vehicle)
    {
        ArgumentNullException.ThrowIfNull(vehicle);
        _vehicles.Add(vehicle);
    }

    public void SetAddress(Address address)
    {
        ArgumentNullException.ThrowIfNull(address);
        Address = address;
    }

    public void SetDateOfBirth(DateOnly dateOfBirth)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(dateOfBirth, DateOnly.FromDateTime(DateTime.UtcNow));
        DateOfBirth = dateOfBirth;
    }

    public void SetName(PersonName name)
    {
        ArgumentNullException.ThrowIfNull(name);
        Name = name;
    }

    public void SetStatus(CustomerStatus status)
    {
        Status = status;
    }
}