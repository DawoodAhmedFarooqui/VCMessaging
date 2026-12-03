using Microsoft.EntityFrameworkCore;
using VCMessaging.Domain.Entities;
using VCMessaging.Domain.Enums;

namespace VCMessaging.Infrastructure.Persistence;

public static class SeedingData
{
    public static async Task SeedAsync(VCMessagingDbContext db)
    {
        if (await db.Templates.AnyAsync())
            return;

        var now = DateTime.UtcNow;

       db.Templates.AddRange(
            new Template
            {
                Name = "Reminder",
                Type = TemplateType.Reminder,
                CreatedAt = now,
                Body = "Dear {Name}, your payment of {Amount} for credit {CreditNumber} is due by {DueDate}. Thank you, VEXCASH."
            },
            new Template
            {
                Name = "Warning",
                Type = TemplateType.Warning,
                CreatedAt = now,
                Body = "Dear {Name}, we have not received your payment of {Amount} for credit {CreditNumber}, due on {DueDate}. Please arrange payment soon. VEXCASH."
            },
            new Template
            {
                Name = "Termination",
                Type = TemplateType.Termination,
                CreatedAt = now,
                Body = "Dear {Name}, please contact VEXCASH regarding the outstanding payment of {Amount} for credit {CreditNumber}, due on {DueDate}. Kind regards, VEXCASH."
            }
        );
        db.Customers.AddRange(
            new Customer { CreditNumber = "CUS-10001", Name = "Dawood Ahmed", PhoneNumber = "+4915259532519", Amount = 10.00m, DueDate = new DateOnly(2026, 12, 10) },
            new Customer { CreditNumber = "CUS-10002", Name = "John Smith", PhoneNumber = "+4915259532519", Amount = 200.10m, DueDate = new DateOnly(2026, 12, 1) },
            new Customer { CreditNumber = "CUS-10003", Name = "Paul Walker", PhoneNumber = "+4915259532519", Amount = 3000.90m, DueDate = new DateOnly(2026, 10, 5) });

        await db.SaveChangesAsync();
    }
}