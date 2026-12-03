using Microsoft.Extensions.Logging;
using VCMessaging.Application.Contracts;
using VCMessaging.Application.Models;

namespace VCMessaging.Infrastructure.Messaging;

public class FakeMessageProvider(ILogger<FakeMessageProvider> logger) : IMessageProvider
{
    public Task<MessageResult> SendAsync(string phoneNumber, string body, CancellationToken cancellationToken)
    {
        var id = $"fake-{Guid.NewGuid():N}";
        logger.LogInformation("Fake message sent: {MessageId}", id);

        return Task.FromResult(new MessageResult
        {
            IsSuccess = true,
            ProviderMessageId = id,
            Raw = $"{{\"id\":\"{id}\",\"provider\":\"fake\",\"status\":\"sent\"}}"
        });
    }
}