namespace VCMessaging.Application.Models;

public class MessageResult
{
    public bool IsSuccess { get; set; }
    public string? ProviderMessageId { get; set; }
    public string? Raw { get; set; }
    public string? ErrorMsg { get; set; }
}