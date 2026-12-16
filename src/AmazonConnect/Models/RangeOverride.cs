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
    [JsonInclude]
    [JsonPropertyName("Unit")]
    public string Unit { get; private init; } = "DAYS";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
