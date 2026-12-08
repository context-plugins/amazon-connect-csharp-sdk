using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record QuestionPointsConfiguration
{
    /// <summary>
    /// The maximum point value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxPointValue")]
    public int? MaxPointValue { get; init; }

    /// <summary>
    /// The minimum point value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinPointValue")]
    public int? MinPointValue { get; init; }

    /// <summary>
    /// The flag to mark the question as a bonus question.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsBonus")]
    public bool? IsBonus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
