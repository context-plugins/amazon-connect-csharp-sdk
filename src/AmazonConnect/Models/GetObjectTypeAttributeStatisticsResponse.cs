using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record GetObjectTypeAttributeStatisticsResponse
{
    [JsonPropertyName("Statistics")]
    public required GetObjectTypeAttributeStatisticsStats Statistics
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Time when this statistics was calculated.
    /// </summary>
    [JsonPropertyName("CalculatedAt")]
    public required DateTimeOffset CalculatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
