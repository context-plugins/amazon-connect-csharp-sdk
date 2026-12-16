using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record SendNotificationActionDefinition
{
    /// <summary>
    /// Notification delivery method.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("DeliveryMethod")]
    public string DeliveryMethod { get; private init; } = "EMAIL";

    /// <summary>
    /// The subject of the email if the delivery method is EMAIL. Supports variable injection. For more information, see JSONPath reference in the Connect Customer Administrators Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Subject")]
    public string? Subject { get; init; }

    /// <summary>
    /// Notification content. Supports variable injection. For more information, see JSONPath reference in the Connect Customer Administrators Guide.
    /// </summary>
    [JsonPropertyName("Content")]
    public required string Content
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Content type format.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("ContentType")]
    public string ContentType { get; private init; } = "PLAIN_TEXT";

    [JsonPropertyName("Recipient")]
    public required NotificationRecipientType Recipient
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Exclusion")]
    public NotificationRecipientType? Exclusion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
