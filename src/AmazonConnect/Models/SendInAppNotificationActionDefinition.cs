using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record SendInAppNotificationActionDefinition
{
    /// <summary>
    /// Notification content. Supports variable injection. For more information, see JSONPath reference in the Connect Customer Administrators Guide.
    /// </summary>
    [JsonPropertyName("Content")]
    public required IReadOnlyDictionary<string, string> Content
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonPropertyName("Recipient")]
    public required NotificationRecipientType Recipient
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Exclusion")]
    public NotificationRecipientType? Exclusion { get; init; }

    /// <summary>
    /// Notification priority.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Priority")]
    public PriorityAmazonConnectServiceRulesApi? Priority { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SendInAppNotificationActionDefinition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Content.ValueEquals(other.Content)
            && Recipient.ValueEquals(other.Recipient)
            && Exclusion.ValueEquals(other.Exclusion)
            && Priority.ValueEquals(other.Priority)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Content);
        hash.AddValue(Recipient);
        hash.AddValue(Exclusion);
        hash.AddValue(Priority);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
