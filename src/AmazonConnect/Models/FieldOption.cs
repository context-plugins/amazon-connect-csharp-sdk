using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record FieldOption
{
    /// <summary>
    /// FieldOptionName has max length 100 and disallows trailing spaces.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// FieldOptionValue has max length 100 and must be alphanumeric with hyphens and underscores.
    /// </summary>
    [JsonPropertyName("value")]
    public required string Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Describes whether the FieldOption is active (displayed) or inactive.
    /// </summary>
    [JsonPropertyName("active")]
    public required bool Active { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
