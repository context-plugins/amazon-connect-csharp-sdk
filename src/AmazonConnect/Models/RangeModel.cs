using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record RangeModel
{
    /// <summary>
    /// The minimum proficiency level of the range.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinProficiencyLevel")]
    public double? MinProficiencyLevel { get; init; }

    /// <summary>
    /// The maximum proficiency level of the range.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxProficiencyLevel")]
    public double? MaxProficiencyLevel { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
