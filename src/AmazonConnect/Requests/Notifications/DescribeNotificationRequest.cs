namespace AmazonConnect.Requests.Notifications;

/// <summary>
/// The inputs of the DescribeNotification operation.
/// </summary>
public sealed record DescribeNotificationRequest
{
    /// <summary>
    /// The identifier of the Amazon Connect instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The unique identifier for the notification.
    /// </summary>
    public required string NotificationId { get; init; }
}
