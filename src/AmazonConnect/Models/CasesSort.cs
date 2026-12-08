using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CasesSort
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

    /// <summary>
    /// Whether results should be sorted in ascending or descending order.
    /// </summary>
    [JsonPropertyName("sortOrder")]
    public required string SortOrder
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
