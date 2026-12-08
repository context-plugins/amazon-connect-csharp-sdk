using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EvaluationFormsDeactivateRequest
{
    /// <summary>
    /// A version of the evaluation form. If the version property is not provided, the latest version of the evaluation form is deactivated.
    /// </summary>
    [JsonPropertyName("EvaluationFormVersion")]
    public required int EvaluationFormVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
