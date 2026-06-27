namespace BookStoreApp.Domain;

public class Customer : EntityBase
{
    public required string Name { get; set; }
    public required string Email { get; set; }
}
