using System.ComponentModel.DataAnnotations;

namespace VCMessaging.Application.Models;

public class SendingMessageDTO
{
    [Required]
    public string CreditNumber { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int TemplateId { get; set; }
}