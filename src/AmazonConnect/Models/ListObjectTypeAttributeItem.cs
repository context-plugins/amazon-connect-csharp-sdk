using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ListObjectTypeAttributeItem
{
    /// <summary>
    /// Name of the attribute.
    /// </summary>
    [JsonPropertyName("AttributeName")]
    public required string AttributeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When the attribute was last updated.
    /// </summary>
    [JsonPropertyName("LastUpdatedAt")]
    public required DateTimeOffset LastUpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
