using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record UserNotificationSummary
{
    /// <summary>
    /// The unique identifier for the notification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotificationId")]
    public string? NotificationId { get; init; }

    /// <summary>
    /// The status of the notification for this user. Valid values are READ, UNREAD, and HIDDEN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotificationStatus")]
    public NotificationStatus? NotificationStatus { get; init; }

    /// <summary>
    /// The identifier of the Amazon Connect instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceId")]
    public string? InstanceId { get; init; }

    /// <summary>
    /// The identifier of the recipient user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecipientId")]
    public string? RecipientId { get; init; }

    /// <summary>
    /// The localized content of the notification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Content")]
    public IReadOnlyDictionary<string, string>? Content
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The priority level of the notification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Priority")]
    public PriorityUserNotificationSummary? Priority { get; init; }

    /// <summary>
    /// The source that created the notification. Valid values are CUSTOMER, RULES, and SYSTEM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Source")]
    public SourceAmazonConnectServiceNotificationsApi? Source { get; init; }

    /// <summary>
    /// The timestamp when the notification was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the notification expires.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpiresAt")]
    public DateTimeOffset? ExpiresAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UserNotificationSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NotificationId.ValueEquals(other.NotificationId)
            && NotificationStatus.ValueEquals(other.NotificationStatus)
            && InstanceId.ValueEquals(other.InstanceId)
            && RecipientId.ValueEquals(other.RecipientId)
            && Content.ValueEquals(other.Content)
            && Priority.ValueEquals(other.Priority)
            && Source.ValueEquals(other.Source)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && ExpiresAt.ValueEquals(other.ExpiresAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NotificationId);
        hash.AddValue(NotificationStatus);
        hash.AddValue(InstanceId);
        hash.AddValue(RecipientId);
        hash.AddValue(Content);
        hash.AddValue(Priority);
        hash.AddValue(Source);
        hash.AddValue(CreatedAt);
        hash.AddValue(ExpiresAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
