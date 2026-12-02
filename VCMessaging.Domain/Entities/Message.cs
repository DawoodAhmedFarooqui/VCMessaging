using VCMessaging.Domain.Enums;

namespace VCMessaging.Domain.Entities;

public class Message
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }

    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public int TemplateId { get; set; }
    public Template Template { get; set; } = null!;

    public required string PhoneNumber { get; set; }
    public required string Body { get; set; }
    public MessageStatus Status { get; set; } = MessageStatus.Pending;
    public string? ProviderMessageId { get; set; }
    public string? ProviderResponse { get; set; }
    public string? ErrorMessage { get; set; }
    
}