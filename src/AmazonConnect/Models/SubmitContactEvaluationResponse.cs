using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record SubmitContactEvaluationResponse
{
    /// <summary>
    /// A unique identifier for the contact evaluation.
    /// </summary>
    [JsonPropertyName("EvaluationId")]
    public required string EvaluationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the contact evaluation resource.
    /// </summary>
    [JsonPropertyName("EvaluationArn")]
    public required string EvaluationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
