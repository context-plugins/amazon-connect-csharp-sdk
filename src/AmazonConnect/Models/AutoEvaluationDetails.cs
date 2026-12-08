using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record AutoEvaluationDetails
{
    /// <summary>
    /// Whether automated evaluation is enabled.
    /// </summary>
    [JsonPropertyName("AutoEvaluationEnabled")]
    public required bool AutoEvaluationEnabled { get; init; }

    /// <summary>
    /// The status of the contact auto-evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoEvaluationStatus")]
    public AutoEvaluationStatus? AutoEvaluationStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
