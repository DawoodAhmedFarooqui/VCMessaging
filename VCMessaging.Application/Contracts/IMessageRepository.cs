using VCMessaging.Domain.Entities;

namespace VCMessaging.Application.Contracts;

public interface IMessageRepository
{
    Task<Message?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task AddAsync(Message message, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}