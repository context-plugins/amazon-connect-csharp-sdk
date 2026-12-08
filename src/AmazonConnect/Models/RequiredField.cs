using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record RequiredField
{
    /// <summary>
    /// Unique identifier of a field.
    /// </summary>
    [JsonPropertyName("fieldId")]
    public required string FieldId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
