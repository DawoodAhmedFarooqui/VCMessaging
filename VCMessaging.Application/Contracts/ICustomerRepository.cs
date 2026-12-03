using VCMessaging.Domain.Entities;

namespace VCMessaging.Application.Contracts;

public interface ICustomerRepository
{
    Task<Customer?> GetByCreditNumberAsync(string creditNumber, CancellationToken cancellationToken);
}