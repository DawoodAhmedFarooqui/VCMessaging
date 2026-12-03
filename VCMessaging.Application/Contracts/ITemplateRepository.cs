using VCMessaging.Domain.Entities;

namespace VCMessaging.Application.Contracts;

public interface ITemplateRepository
{
    Task<List<Template>> GetAsync(CancellationToken cancellationToken);
}