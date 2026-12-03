using VCMessaging.Domain.Enums;

namespace VCMessaging.Application.Models;

public record TemplateResponseDTO(
                        int Id,
                        string Name,
                        TemplateType Type,
                        string Body,
                        bool IsActive);