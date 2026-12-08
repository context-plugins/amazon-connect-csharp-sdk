using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record MarketoSourceProperties
{
    /// <summary>
    /// The object specified in the Marketo flow source.
    /// </summary>
    [JsonPropertyName("Object")]
    public required string Object
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
