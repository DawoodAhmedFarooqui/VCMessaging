using Microsoft.EntityFrameworkCore;
using VCMessaging.Application.Contracts;
using VCMessaging.Domain.Entities;
using VCMessaging.Infrastructure.Persistence;

namespace VCMessaging.Infrastructure.Repositories;

public class CustomerRepository(VCMessagingDbContext db) : ICustomerRepository
{
    public Task<Customer?> GetByCreditNumberAsync(string creditNumber, CancellationToken cancellationToken) =>
        db.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CreditNumber == creditNumber, cancellationToken);
}