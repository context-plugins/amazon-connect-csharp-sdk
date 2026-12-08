using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record ExtractionDefinitionNotFoundBehavior
{
    /// <summary>
    /// The behavior type. USE_DEFAULT_VALUE returns the specified default value. OMIT excludes the field from the output.
    /// </summary>
    [JsonPropertyName("Behavior")]
    public required BehaviorAmazonConnectServiceExtractionDefinitionsApi Behavior
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The default value to use when the behavior is USE_DEFAULT_VALUE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultValue")]
    public string? DefaultValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
