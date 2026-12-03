using Microsoft.EntityFrameworkCore;
using VCMessaging.Domain.Entities;

namespace VCMessaging.Infrastructure.Persistence;

public class VCMessagingDbContext(DbContextOptions<VCMessagingDbContext> options)
    : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Template> Templates => Set<Template>();
    public DbSet<Message> Messages => Set<Message>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(VCMessagingDbContext).Assembly);
    }
}