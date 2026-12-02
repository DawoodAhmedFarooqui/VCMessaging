namespace VCMessaging.Domain.Entities;

public class Customer
{
    public int Id { get; set; }
    public required string CreditNumber { get; set; }
    public required string Name { get; set; }
    public required string PhoneNumber { get; set; }
    public decimal Amount { get; set; }
    public DateOnly DueDate { get; set; }
}