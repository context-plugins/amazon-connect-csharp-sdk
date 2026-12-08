using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record PutSegmentSubscriptionResponse
{
    /// <summary>
    /// The current lifecycle status of the subscription. The following are valid values: STARTING: Initial snapshot is in progress. RUNNING: Notifications are active and running. STOPPED: Notifications have been stopped. FAILED: Notifications failed (for example, the Amazon Kinesis data stream became inaccessible).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAmazonConnectServiceSubscriptionsApi? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScheduleConfiguration")]
    public ScheduleConfiguration? ScheduleConfiguration { get; init; }

    /// <summary>
    /// The timestamp of when the subscription was started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartedAt")]
    public DateTimeOffset? StartedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
