using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record UsersNotificationsNotificationIdRequest
{
    /// <summary>
    /// The new status for the notification. Valid values are READ, UNREAD, and HIDDEN.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusAmazonConnectServiceNotificationsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
