namespace domain.models;

public record CompanyDetails
{
    public string Name { get; } = "Some company name";
    public string Address { get; } = "Company address";
}