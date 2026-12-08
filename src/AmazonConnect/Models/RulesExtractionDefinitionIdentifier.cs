using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record RulesExtractionDefinitionIdentifier
{
    /// <summary>
    /// The identifier of the extraction definition.
    /// </summary>
    [JsonPropertyName("Identifier")]
    public required string Identifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
