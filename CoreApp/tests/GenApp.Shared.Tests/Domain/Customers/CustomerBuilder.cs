using GenApp.Domain.Customers;
using GenApp.Domain.Customers.Enums;
using GenApp.Domain.Vehicles;

namespace GenApp.Shared.Tests.Domain.Customers;

public record CustomerBuilder
{
    public PersonName Name { get; set; } = new PersonNameBuilder().Build();
    public Address Address { get; set; } = new AddressBuilder().Build();
    public CustomerStatus Status { get; set; } = CustomerStatus.Active;
    public DateOnly? DateOfBirth { get; set; }
    public List<ContactMethod> ContactMethods { get; set; } = [];
    public List<Vehicle> Vehicles { get; set; } = [];

    public Customer Build()
    {
        var customer = new Customer(Name, Address, Status);

        if (DateOfBirth.HasValue)
        {
            customer.SetDateOfBirth(DateOfBirth.Value);
        }

        foreach (var method in ContactMethods)
        {
            customer.AddContactMethod(method);
        }

        foreach (var vehicle in Vehicles)
        {
            customer.AddVehicle(vehicle);
        }

        return customer;
    }
}
