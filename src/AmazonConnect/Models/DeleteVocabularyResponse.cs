using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record DeleteVocabularyResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the custom vocabulary.
    /// </summary>
    [JsonPropertyName("VocabularyArn")]
    public required string VocabularyArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the custom vocabulary.
    /// </summary>
    [JsonPropertyName("VocabularyId")]
    public required string VocabularyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current state of the custom vocabulary.
    /// </summary>
    [JsonPropertyName("State")]
    public required StateCreationinprogress State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
