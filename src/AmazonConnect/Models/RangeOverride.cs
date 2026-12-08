using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record RangeOverride
{
    /// <summary>
    /// The start time of when to include objects.
    /// </summary>
    [JsonPropertyName("Start")]
    public required int Start { get; init; }

    /// <summary>
    /// The end time of when to include objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("End")]
    public int? End { get; init; }

    /// <summary>
    /// The unit for start and end.
    /// </summary>
    [JsonPropertyName("Unit")]
    public string Unit { get; } = "DAYS";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
