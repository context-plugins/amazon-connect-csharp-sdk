using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record FieldValueInput
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("fieldIdentifier")]
    public required FieldIdentifierUnion FieldIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("value")]
    public required CasesFieldValueUnion Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
