using Microsoft.EntityFrameworkCore;
using VCMessaging.Application.Contracts;
using VCMessaging.Domain.Entities;
using VCMessaging.Infrastructure.Persistence;

namespace VCMessaging.Infrastructure.Repositories;

public class MessageRepository(VCMessagingDbContext db) : IMessageRepository
{
    public Task<Message?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        db.Messages
            .Include(m => m.Customer)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

    public async Task AddAsync(Message message, CancellationToken cancellationToken)
    {
        db.Messages.Add(message);
        await db.SaveChangesAsync(cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        db.SaveChangesAsync(cancellationToken);
}