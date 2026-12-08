using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record BooleanCondition
{
    /// <summary>
    /// A name of the property to be searched.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldName")]
    public string? FieldName { get; init; }

    /// <summary>
    /// Boolean property comparison type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComparisonType")]
    public ComparisonTypeBooleanCondition? ComparisonType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
