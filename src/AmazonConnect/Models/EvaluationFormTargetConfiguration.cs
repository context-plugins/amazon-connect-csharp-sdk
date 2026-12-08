using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record EvaluationFormTargetConfiguration
{
    /// <summary>
    /// The contact interaction type for this evaluation form.
    /// </summary>
    [JsonPropertyName("ContactInteractionType")]
    public required ContactInteractionType ContactInteractionType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
