using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CalculatedAttributeValue
{
    /// <summary>
    /// The unique name of the calculated attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CalculatedAttributeName")]
    public string? CalculatedAttributeName { get; init; }

    /// <summary>
    /// The display name of the calculated attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisplayName")]
    public string? DisplayName { get; init; }

    /// <summary>
    /// Indicates whether the calculated attribute's value is based on partial data. If the data is partial, it is set to true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsDataPartial")]
    public string? IsDataPartial { get; init; }

    /// <summary>
    /// The profile id belonging to this calculated attribute value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProfileId")]
    public string? ProfileId { get; init; }

    /// <summary>
    /// The value of the calculated attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Value")]
    public string? Value { get; init; }

    /// <summary>
    /// The timestamp of the newest object included in the calculated attribute calculation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastObjectTimestamp")]
    public DateTimeOffset? LastObjectTimestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
