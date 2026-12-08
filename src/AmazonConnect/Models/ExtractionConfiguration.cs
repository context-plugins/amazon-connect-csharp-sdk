using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ExtractionConfiguration
{
    /// <summary>
    /// The prompt hint that guides the extraction. This text tells the generative AI model what data to look for in the customer interaction.
    /// </summary>
    [JsonPropertyName("PromptHint")]
    public required string PromptHint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotFoundBehavior")]
    public ExtractionDefinitionNotFoundBehavior? NotFoundBehavior { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
