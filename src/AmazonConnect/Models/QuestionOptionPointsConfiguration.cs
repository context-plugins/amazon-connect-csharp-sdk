using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record QuestionOptionPointsConfiguration
{
    /// <summary>
    /// The point value assigned to the answer option.
    /// </summary>
    [JsonPropertyName("PointValue")]
    public required int PointValue { get; init; }

    /// <summary>
    /// The flag to mark the option as a bonus option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsBonus")]
    public bool? IsBonus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
