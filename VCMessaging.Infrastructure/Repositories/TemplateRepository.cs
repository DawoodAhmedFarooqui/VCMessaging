using Microsoft.EntityFrameworkCore;
using VCMessaging.Application.Contracts;
using VCMessaging.Domain.Entities;
using VCMessaging.Infrastructure.Persistence;

namespace VCMessaging.Infrastructure.Repositories;

public class TemplateRepository(VCMessagingDbContext db) : ITemplateRepository
{
    public Task<List<Template>> GetAsync(CancellationToken cancellationToken) =>
        db.Templates.AsNoTracking().ToListAsync(cancellationToken);
}