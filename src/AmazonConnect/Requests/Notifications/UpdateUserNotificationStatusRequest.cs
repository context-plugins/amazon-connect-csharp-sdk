using System;
using AmazonConnect.Models;

namespace AmazonConnect.Requests.Notifications;

/// <summary>
/// The inputs of the UpdateUserNotificationStatus operation.
/// </summary>
public sealed record UpdateUserNotificationStatusRequest
{
    /// <summary>
    /// The identifier of the Amazon Connect instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The unique identifier for the notification.
    /// </summary>
    public required string NotificationId { get; init; }

    /// <summary>
    /// The identifier of the user whose notification status is being updated.
    /// </summary>
    public required string UserId { get; init; }

    /// <summary>
    /// The timestamp when the notification status was last modified. Used for cross-region replication and optimistic locking.
    /// </summary>
    public DateTimeOffset? XAmzLastModifiedTime { get; init; }

    /// <summary>
    /// The AWS Region where the notification status was last modified. Used for cross-region replication.
    /// </summary>
    public string? XAmzLastModifiedRegion { get; init; }

    public UsersNotificationsNotificationIdRequest? Body { get; init; }
}
