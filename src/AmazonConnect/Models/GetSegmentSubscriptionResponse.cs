using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record GetSegmentSubscriptionResponse
{
    /// <summary>
    /// The current lifecycle status of the subscription. The following are valid values: STARTING: Initial snapshot is in progress. RUNNING: Notifications are active and running. STOPPED: Notifications have been stopped. FAILED: Notifications failed (for example, the Amazon Kinesis data stream became inaccessible).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAmazonConnectServiceSubscriptionsApi? Status { get; init; }

    /// <summary>
    /// A status message providing additional context, such as a failure reason.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Message")]
    public string? Message { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScheduleConfiguration")]
    public ScheduleConfiguration? ScheduleConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScheduledExecutions")]
    public ScheduledExecutions? ScheduledExecutions { get; init; }

    /// <summary>
    /// The timestamp of when the subscription was first started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartedAt")]
    public DateTimeOffset? StartedAt { get; init; }

    /// <summary>
    /// The timestamp of the most recent configuration change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedAt")]
    public DateTimeOffset? LastUpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
