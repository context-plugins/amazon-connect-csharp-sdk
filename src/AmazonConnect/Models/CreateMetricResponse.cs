using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CreateMetricResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the metric.
    /// </summary>
    [JsonPropertyName("MetricArn")]
    public required string MetricArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the metric.
    /// </summary>
    [JsonPropertyName("MetricId")]
    public required string MetricId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
