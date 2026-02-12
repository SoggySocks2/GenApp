namespace GenApp.Domain.Customers;

public class PersonName
{
    public string? Title { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }

    public string FullName => $"{FirstName?.Trim()} {LastName?.Trim()}".Trim();

    public PersonName(string? firstName, string? lastName, string? title = null)
    {
        if (string.IsNullOrWhiteSpace(firstName) && string.IsNullOrWhiteSpace(lastName))
        {
            throw new ArgumentException("At least one of the name properties must be provided.");
        }

        FirstName = firstName;
        LastName = lastName;
        Title = title;
    }
}