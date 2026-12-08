using AmazonConnect.Models;

namespace AmazonConnect.Requests.Notifications;

/// <summary>
/// The inputs of the CreateNotification operation.
/// </summary>
public sealed record CreateNotificationRequest
{
    /// <summary>
    /// The identifier of the Amazon Connect instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public NotificationsRequest? Body { get; init; }
}
