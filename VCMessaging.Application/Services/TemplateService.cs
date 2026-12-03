using VCMessaging.Application.Contracts;
using VCMessaging.Application.Models;

namespace VCMessaging.Application.Services;

public class TemplateService(ITemplateRepository templateRepository)
{
    public async Task<List<TemplateResponseDTO>> GetAsync(CancellationToken cancellationToken)
    {
        var templates = await templateRepository.GetAsync(cancellationToken);
        return templates.Select(t => new TemplateResponseDTO(t.Id, t.Name, t.Type, t.Body, t.IsActive)).ToList();
    }
}