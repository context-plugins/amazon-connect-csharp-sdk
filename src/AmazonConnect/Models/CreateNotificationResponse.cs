using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CreateNotificationResponse
{
    /// <summary>
    /// The unique identifier assigned to the created notification.
    /// </summary>
    [JsonPropertyName("NotificationId")]
    public required string NotificationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the created notification.
    /// </summary>
    [JsonPropertyName("NotificationArn")]
    public required string NotificationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
