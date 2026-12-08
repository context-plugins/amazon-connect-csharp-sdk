using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record OverrideHour
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Start")]
    public OverrideTimeSlice? Start { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("End")]
    public OverrideTimeSlice? End { get; init; }

    /// <summary>
    /// Unique identifier name for the override.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OverrideName")]
    public string? OverrideName { get; init; }

    /// <summary>
    /// Indicates whether the status is open or closed during the override period. This status determines how the override modifies the base hours of operation schedule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperationalStatus")]
    public OperationalStatus? OperationalStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
