using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ObservationSummary
{
    /// <summary>
    /// The total number of observations in the test case.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalObservations")]
    public int? TotalObservations { get; init; }

    /// <summary>
    /// The number of observations that passed during execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ObservationsPassed")]
    public int? ObservationsPassed { get; init; }

    /// <summary>
    /// The number of observations that failed during execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ObservationsFailed")]
    public int? ObservationsFailed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
