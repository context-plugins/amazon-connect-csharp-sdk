using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record GetObjectTypeAttributeStatisticsStats
{
    /// <summary>
    /// The maximum value found in the attribute dataset.
    /// </summary>
    [JsonPropertyName("Maximum")]
    public required double Maximum { get; init; }

    /// <summary>
    /// The minimum value found in the attribute dataset.
    /// </summary>
    [JsonPropertyName("Minimum")]
    public required double Minimum { get; init; }

    /// <summary>
    /// The arithmetic mean of the attribute values.
    /// </summary>
    [JsonPropertyName("Average")]
    public required double Average { get; init; }

    /// <summary>
    /// The standard deviation of the attribute values, measuring their spread around the mean.
    /// </summary>
    [JsonPropertyName("StandardDeviation")]
    public required double StandardDeviation { get; init; }

    [JsonPropertyName("Percentiles")]
    public required GetObjectTypeAttributeStatisticsPercentiles Percentiles
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
