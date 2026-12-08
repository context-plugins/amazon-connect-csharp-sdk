namespace AmazonConnect.Requests.Notifications;

/// <summary>
/// The inputs of the DeleteNotification operation.
/// </summary>
public sealed record DeleteNotificationRequest
{
    /// <summary>
    /// The identifier of the Amazon Connect instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The unique identifier for the notification to delete.
    /// </summary>
    public required string NotificationId { get; init; }
}
