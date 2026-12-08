using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CreateFieldResponse
{
    /// <summary>
    /// The unique identifier of a field.
    /// </summary>
    [JsonPropertyName("fieldId")]
    public required string FieldId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the field.
    /// </summary>
    [JsonPropertyName("fieldArn")]
    public required string FieldArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
