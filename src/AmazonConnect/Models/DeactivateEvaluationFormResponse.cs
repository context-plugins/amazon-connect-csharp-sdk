using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DeactivateEvaluationFormResponse
{
    /// <summary>
    /// The unique identifier for the evaluation form.
    /// </summary>
    [JsonPropertyName("EvaluationFormId")]
    public required string EvaluationFormId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the evaluation form resource.
    /// </summary>
    [JsonPropertyName("EvaluationFormArn")]
    public required string EvaluationFormArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the deactivated evaluation form resource.
    /// </summary>
    [JsonPropertyName("EvaluationFormVersion")]
    public required int EvaluationFormVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
