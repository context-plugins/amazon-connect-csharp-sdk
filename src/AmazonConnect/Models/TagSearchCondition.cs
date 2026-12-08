using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record TagSearchCondition
{
    /// <summary>
    /// The tag key used in the tag search condition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tagKey")]
    public string? TagKey { get; init; }

    /// <summary>
    /// The tag value used in the tag search condition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tagValue")]
    public string? TagValue { get; init; }

    /// <summary>
    /// The type of comparison to be made when evaluating the tag key in tag search condition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tagKeyComparisonType")]
    public TagKeyComparisonType? TagKeyComparisonType { get; init; }

    /// <summary>
    /// The type of comparison to be made when evaluating the tag value in tag search condition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tagValueComparisonType")]
    public TagValueComparisonType? TagValueComparisonType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
