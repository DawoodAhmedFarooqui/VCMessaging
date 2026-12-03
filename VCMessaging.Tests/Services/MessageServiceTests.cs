using NSubstitute;
using VCMessaging.Application.Contracts;
using VCMessaging.Application.Exceptions;
using VCMessaging.Application.Models;
using VCMessaging.Application.Services;
using VCMessaging.Domain.Entities;
using VCMessaging.Domain.Enums;

namespace VCMessaging.Tests.Services;

public class MessageServiceTests
{
    private readonly ICustomerRepository _customers = Substitute.For<ICustomerRepository>();
    private readonly ITemplateRepository _templates = Substitute.For<ITemplateRepository>();
    private readonly IMessageRepository _messages = Substitute.For<IMessageRepository>();
    private readonly IMessageProvider _provider = Substitute.For<IMessageProvider>();
    private readonly MessageService _service;

    public MessageServiceTests()
    {
        _service = new MessageService(_customers, _templates, _messages, _provider, TimeProvider.System);
    }

    [Fact]
    public async Task Send_ValidRequest_ReturnsSent()
    {
        _customers.GetByCreditNumberAsync("CUS-1", Arg.Any<CancellationToken>())
            .Returns(new Customer
            {
                Id = 1,
                CreditNumber = "CUS-1",
                Name = "Dawood",
                PhoneNumber = "+15005550006",
                Amount = 50m,
                DueDate = new DateOnly(2026, 12, 15)
            });

        _templates.GetByIdAsync(1, Arg.Any<CancellationToken>())
            .Returns(new Template
            {
                Id = 1,
                Name = "Reminder",
                Type = TemplateType.Reminder,
                Body = "Dear {Name}, pay {Amount}."
            });

        _provider.SendAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(new MessageResult { IsSuccess = true, ProviderMessageId = "test" });

        var result = await _service.SendAsync(new SendingMessageDTO { CreditNumber = "CUS-1", TemplateId = 1 }, default);

        Assert.Equal(MessageStatus.Sent, result.Status);
        Assert.Equal("Dear Dawood, pay 50,00 €.", result.Body);
    }

    [Fact]
    public async Task Send_UnknownCustomer_DoesNotSend()
    {
        await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.SendAsync(new SendingMessageDTO { CreditNumber = "NOPE", TemplateId = 1 }, default));

        await _provider.DidNotReceive().SendAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }
}