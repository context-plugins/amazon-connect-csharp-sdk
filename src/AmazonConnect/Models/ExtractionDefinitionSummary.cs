using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ExtractionDefinitionSummary
{
    /// <summary>
    /// The name of the extraction definition.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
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
    /// The timestamp when the extraction definition was created.
    /// </summary>
    [JsonPropertyName("CreatedTime")]
    public required DateTimeOffset CreatedTime { get; init; }

    /// <summary>
    /// The timestamp when the extraction definition was last updated.
    /// </summary>
    [JsonPropertyName("LastUpdatedTime")]
    public required DateTimeOffset LastUpdatedTime { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user who last updated the extraction definition.
    /// </summary>
    [JsonPropertyName("LastUpdatedBy")]
    public required string LastUpdatedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
