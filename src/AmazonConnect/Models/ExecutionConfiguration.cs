using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record ExecutionConfiguration
{
    /// <summary>
    /// The mode for data import/export execution.
    /// </summary>
    [JsonPropertyName("ExecutionMode")]
    public required ExecutionMode ExecutionMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnDemandConfiguration")]
    public OnDemandConfiguration? OnDemandConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScheduleConfiguration")]
    public AppIntegrationsScheduleConfiguration? ScheduleConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
