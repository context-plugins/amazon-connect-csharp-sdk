using AmazonConnect.Models;

namespace AmazonConnect.Requests.Notifications;

/// <summary>
/// The inputs of the UpdateNotificationContent operation.
/// </summary>
public sealed record UpdateNotificationContentRequest
{
    /// <summary>
    /// The identifier of the Amazon Connect instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The unique identifier for the notification to update.
    /// </summary>
    public required string NotificationId { get; init; }

    public NotificationsRequestUpdateNotificationContent? Body { get; init; }
}
