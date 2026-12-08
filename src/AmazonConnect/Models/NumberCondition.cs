using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record NumberCondition
{
    /// <summary>
    /// The name of the field in the number condition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldName")]
    public string? FieldName { get; init; }

    /// <summary>
    /// The minValue to be used while evaluating the number condition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinValue")]
    public int? MinValue { get; init; }

    /// <summary>
    /// The maxValue to be used while evaluating the number condition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxValue")]
    public int? MaxValue { get; init; }

    /// <summary>
    /// The type of comparison to be made when evaluating the number condition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComparisonType")]
    public ComparisonTypeNumberCondition? ComparisonType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
