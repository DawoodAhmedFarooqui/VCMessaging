using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using VCMessaging.Application.Contracts;
using VCMessaging.Application.Models;

namespace VCMessaging.Infrastructure.Messaging;

public class MessageBirdProvider(
    HttpClient httpClient,
    IConfiguration configuration,
    ILogger<MessageBirdProvider> logger) : IMessageProvider
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<MessageResult> SendAsync(string phoneNumber, string body, CancellationToken cancellationToken)
    {
        var request = new
        {
            to = phoneNumber,
            from = configuration["MessageBird:Originator"],
            text = body,
            category = configuration["MessageBird:Category"]
        };

        try
        {
            using var response = await httpClient.PostAsJsonAsync("v1/sms/messages", request, cancellationToken);
            var content = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("MessageBird rejected the message with HTTP {StatusCode}", (int)response.StatusCode);
                return new MessageResult
                {
                    IsSuccess = false,
                    ErrorMsg = $"MessageBird returned HTTP {(int)response.StatusCode}.",
                    Raw = content
                };
            }

            var message = JsonSerializer.Deserialize<BirdMessageResponse>(content, JsonOptions);

            if (string.IsNullOrWhiteSpace(message?.Id))
            {
                return new MessageResult
                {
                    IsSuccess = false,
                    ErrorMsg = "Bird response did not contain a message id.",
                    Raw = content
                };
            }

            logger.LogInformation("MessageBird accepted message {MessageId}", message.Id);
            return new MessageResult { IsSuccess = true, ProviderMessageId = message.Id, Raw = content };
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException
            || (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested))
        {
            logger.LogError(ex, "Sending message through MessageBird failed");
            return new MessageResult { IsSuccess = false, ErrorMsg = ex.Message };
        }
    }

    private record BirdMessageResponse(string Id);
}