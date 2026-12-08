using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record AppIntegrationsScheduleConfiguration
{
    /// <summary>
    /// The start date for objects to import in the first flow run as an Unix/epoch timestamp in milliseconds or in ISO-8601 format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstExecutionFrom")]
    public string? FirstExecutionFrom { get; init; }

    /// <summary>
    /// The name of the object to pull from the data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Object")]
    public string? Object { get; init; }

    /// <summary>
    /// How often the data should be pulled from data source.
    /// </summary>
    [JsonPropertyName("ScheduleExpression")]
    public required string ScheduleExpression
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
