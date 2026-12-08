using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SendChatIntegrationEvent operation.
/// </summary>
public sealed record SendChatIntegrationEventRequest
{
    public ChatIntegrationEventRequest? Body { get; init; }
}
