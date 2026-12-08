using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record EvaluationScore
{
    /// <summary>
    /// The score percentage for an item in a contact evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Percentage")]
    public double? Percentage { get; init; }

    /// <summary>
    /// The flag to mark the item as not applicable for scoring.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotApplicable")]
    public bool? NotApplicable { get; init; }

    /// <summary>
    /// The flag that marks the item as automatic fail. If the item or a child item gets an automatic fail answer, this flag will be true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutomaticFail")]
    public bool? AutomaticFail { get; init; }

    /// <summary>
    /// Weight applied to this evaluation score.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppliedWeight")]
    public double? AppliedWeight { get; init; }

    /// <summary>
    /// The points earned for the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EarnedPoints")]
    public int? EarnedPoints { get; init; }

    /// <summary>
    /// The maximum base points possible for the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxBasePoint")]
    public int? MaxBasePoint { get; init; }

    /// <summary>
    /// The performance category for the score.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PerformanceCategory")]
    public PerformanceCategory? PerformanceCategory { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
