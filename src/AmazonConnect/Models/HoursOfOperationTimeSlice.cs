using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record HoursOfOperationTimeSlice
{
    /// <summary>
    /// The hours.
    /// </summary>
    [JsonPropertyName("Hours")]
    public required int Hours { get; init; }

    /// <summary>
    /// The minutes.
    /// </summary>
    [JsonPropertyName("Minutes")]
    public required int Minutes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
