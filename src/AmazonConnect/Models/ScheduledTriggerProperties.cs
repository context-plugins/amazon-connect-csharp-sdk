using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record ScheduledTriggerProperties
{
    /// <summary>
    /// The scheduling expression that determines the rate at which the schedule will run, for example rate (5 minutes).
    /// </summary>
    [JsonPropertyName("ScheduleExpression")]
    public required string ScheduleExpression
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether a scheduled flow has an incremental data transfer or a complete data transfer for each flow run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataPullMode")]
    public DataPullMode? DataPullMode { get; init; }

    /// <summary>
    /// Specifies the scheduled start time for a scheduled-trigger flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScheduleStartTime")]
    public DateTimeOffset? ScheduleStartTime { get; init; }

    /// <summary>
    /// Specifies the scheduled end time for a scheduled-trigger flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScheduleEndTime")]
    public DateTimeOffset? ScheduleEndTime { get; init; }

    /// <summary>
    /// Specifies the time zone used when referring to the date and time of a scheduled-triggered flow, such as America/New_York.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timezone")]
    public string? Timezone { get; init; }

    /// <summary>
    /// Specifies the optional offset that is added to the time interval for a schedule-triggered flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScheduleOffset")]
    public int? ScheduleOffset { get; init; }

    /// <summary>
    /// Specifies the date range for the records to import from the connector in the first flow run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstExecutionFrom")]
    public DateTimeOffset? FirstExecutionFrom { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
