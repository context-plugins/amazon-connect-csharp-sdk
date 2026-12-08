using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record ContactMetricInfo
{
    /// <summary>
    /// The name of the metric to retrieve. Supported values are POSITION_IN_QUEUE (returns the contact's current position in the queue) and ESTIMATED_WAIT_TIME (returns the predicted wait time in seconds).
    /// </summary>
    [JsonPropertyName("Name")]
    public required Name Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
