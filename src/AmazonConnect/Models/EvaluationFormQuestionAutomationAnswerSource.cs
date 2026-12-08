using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record EvaluationFormQuestionAutomationAnswerSource
{
    /// <summary>
    /// The automation answer source type.
    /// </summary>
    [JsonPropertyName("SourceType")]
    public required SourceType SourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
