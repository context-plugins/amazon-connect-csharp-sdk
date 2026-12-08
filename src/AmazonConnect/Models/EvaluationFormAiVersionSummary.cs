using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EvaluationFormAiVersionSummary
{
    /// <summary>
    /// The name of the AI version.
    /// </summary>
    [JsonPropertyName("AIVersionName")]
    public required string AiVersionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("AIVersionLifecycle")]
    public required EvaluationFormAiVersionLifecycle AiVersionLifecycle
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
