using VCMessaging.Domain.Enums;

namespace VCMessaging.Domain.Entities;

public class Template
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public TemplateType Type { get; set; }
    public required string Message { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime? ModifiedAt { get; set; }
}