using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record DomainObjectTypeField
{
    /// <summary>
    /// The expression that defines how to extract the field value from the source object.&gt;
    /// </summary>
    [JsonPropertyName("Source")]
    public required string Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The expression that defines where the field value should be placed in the standard domain object.
    /// </summary>
    [JsonPropertyName("Target")]
    public required string Target
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The content type of the field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContentType")]
    public ContentType? ContentType { get; init; }

    /// <summary>
    /// The semantic meaning of the field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FeatureType")]
    public FeatureType? FeatureType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
