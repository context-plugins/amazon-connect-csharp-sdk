using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EvaluationFormItemEnablementSourceValue
{
    /// <summary>
    /// A type of source item value.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("Type")]
    public string Type { get; private init; } = "OPTION_REF_ID";

    /// <summary>
    /// A referenceId of the source value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RefId")]
    public string? RefId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
