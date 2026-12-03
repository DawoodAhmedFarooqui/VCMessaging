using VCMessaging.Domain.Enums;

namespace VCMessaging.Application.Models;

public class MessageDTO
{
    public int Id { get; set; }
    public string CreditNumber { get; set; } = string.Empty;
    public int TemplateId { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public MessageStatus Status { get; set; }
    public string? ProviderMessageId { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime CreatedAt { get; set; }
}