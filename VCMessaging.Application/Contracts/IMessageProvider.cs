using VCMessaging.Application.Models;

namespace VCMessaging.Application.Contracts;

public interface IMessageProvider
{
    Task<MessageResult> SendAsync(string phoneNumber, string body, CancellationToken cancellationToken);
}