using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ValueRange
{
    /// <summary>
    /// The start time of when to include objects. Use positive numbers to indicate that the starting point is in the past, and negative numbers to indicate it is in the future.
    /// </summary>
    [JsonPropertyName("Start")]
    public required int Start { get; init; }

    /// <summary>
    /// The end time of when to include objects. Use positive numbers to indicate that the starting point is in the past, and negative numbers to indicate it is in the future.
    /// </summary>
    [JsonPropertyName("End")]
    public required int End { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
