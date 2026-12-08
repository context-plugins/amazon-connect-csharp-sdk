using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record GetObjectTypeAttributeStatisticsPercentiles
{
    /// <summary>
    /// The 5th percentile value of the attribute.
    /// </summary>
    [JsonPropertyName("P5")]
    public required double P5 { get; init; }

    /// <summary>
    /// The 25th percentile value of the attribute.
    /// </summary>
    [JsonPropertyName("P25")]
    public required double P25 { get; init; }

    /// <summary>
    /// The 50th percentile (median) value of the attribute.
    /// </summary>
    [JsonPropertyName("P50")]
    public required double P50 { get; init; }

    /// <summary>
    /// The 75th percentile value of the attribute.
    /// </summary>
    [JsonPropertyName("P75")]
    public required double P75 { get; init; }

    /// <summary>
    /// The 95th percentile value of the attribute.
    /// </summary>
    [JsonPropertyName("P95")]
    public required double P95 { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
