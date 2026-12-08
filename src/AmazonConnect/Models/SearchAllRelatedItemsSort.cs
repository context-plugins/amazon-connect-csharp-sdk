using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record SearchAllRelatedItemsSort
{
    /// <summary>
    /// Whether related items should be sorted in ascending or descending order.
    /// </summary>
    [JsonPropertyName("sortProperty")]
    public required string SortProperty
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether related items should be sorted by association time or case ID.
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
