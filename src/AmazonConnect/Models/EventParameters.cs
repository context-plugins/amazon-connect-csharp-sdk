using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EventParameters
{
    /// <summary>
    /// The type of event being tracked (e.g., 'click', 'purchase', 'view').
    /// </summary>
    [JsonPropertyName("EventType")]
    public required string EventType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The minimum value threshold that an event must meet to be considered valid.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventValueThreshold")]
    public double? EventValueThreshold { get; init; }

    /// <summary>
    /// The weight of the event type. A higher weight means higher importance of the event type for the created solution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventWeight")]
    public double? EventWeight { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
