using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SearchNotifications operation.
/// </summary>
public sealed record SearchNotificationsOperationRequest
{
    public SearchNotificationsRequest? Body { get; init; }
}
