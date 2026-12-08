using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CreateExtractionDefinitionResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the extraction definition.
    /// </summary>
    [JsonPropertyName("ExtractionDefinitionArn")]
    public required string ExtractionDefinitionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the extraction definition.
    /// </summary>
    [JsonPropertyName("ExtractionDefinitionId")]
    public required string ExtractionDefinitionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
