using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EvaluationFormItemEnablementSource
{
    /// <summary>
    /// A type of source item.
    /// </summary>
    [JsonPropertyName("Type")]
    public string Type { get; } = "QUESTION_REF_ID";

    /// <summary>
    /// A referenceId of the source item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RefId")]
    public string? RefId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
