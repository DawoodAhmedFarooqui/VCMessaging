using VCMessaging.Application.Contracts;
using VCMessaging.Application.Exceptions;
using VCMessaging.Application.Models;
using VCMessaging.Domain.Entities;
using VCMessaging.Domain.Enums;

namespace VCMessaging.Application.Services;

public class MessageService(
    ICustomerRepository customers,
    ITemplateRepository templates,
    IMessageRepository messages,
    IMessageProvider provider,
    TimeProvider clock)
{
    public async Task<MessageDTO> SendAsync(SendingMessageDTO request, CancellationToken cancellationToken)
    {
        var customer = await customers.GetByCreditNumberAsync(request.CreditNumber, cancellationToken)
            ?? throw new NotFoundException($"Customer '{request.CreditNumber}' not found.");

        var template = await templates.GetByIdAsync(request.TemplateId, cancellationToken);
        if (template is null || !template.IsActive)
            throw new NotFoundException($"Template {request.TemplateId} not found.");

        var message = new Message
        {
            CustomerId = customer.Id,
            TemplateId = template.Id,
            PhoneNumber = customer.PhoneNumber,
            Body = TemplateProcessor.Process(template.Body, customer),
            Status = MessageStatus.Pending,
            CreatedAt = clock.GetUtcNow().UtcDateTime
        };

        await messages.AddAsync(message, cancellationToken);

        var result = await provider.SendAsync(message.PhoneNumber, message.Body, cancellationToken);

        message.Status = result.IsSuccess ? MessageStatus.Sent : MessageStatus.Failed;
        message.ProviderMessageId = result.ProviderMessageId;
        message.ProviderResponse = result.Raw;
        message.ErrorMessage = result.ErrorMsg;
        await messages.SaveChangesAsync(CancellationToken.None);

        return ToDto(message, customer.CreditNumber);
    }

    public async Task<MessageDTO> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var message = await messages.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Message {id} not found.");

        return ToDto(message, message.Customer.CreditNumber);
    }

    private static MessageDTO ToDto(Message message, string creditNumber) => new()
    {
        Id = message.Id,
        CreditNumber = creditNumber,
        TemplateId = message.TemplateId,
        PhoneNumber = message.PhoneNumber,
        Body = message.Body,
        Status = message.Status,
        ProviderMessageId = message.ProviderMessageId,
        ErrorMessage = message.ErrorMessage,
        CreatedAt = message.CreatedAt
    };
}