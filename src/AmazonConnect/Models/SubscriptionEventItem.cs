using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record SubscriptionEventItem
{
    /// <summary>
    /// The unique identifier of a customer profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProfileId")]
    public string? ProfileId { get; init; }

    /// <summary>
    /// The timestamp of when the membership change was detected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// The type of event that triggered the membership change. The following are valid values: LIVE: Real-time event triggered by a profile or calculated attribute change (Classic segments only). SCHEDULE: Event generated during a scheduled execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventType")]
    public EventType? EventType { get; init; }

    /// <summary>
    /// Whether the profile joined or left the segment. The following are valid values: JOINED: The profile joined the segment. LEFT: The profile left the segment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Event")]
    public Event? Event { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
