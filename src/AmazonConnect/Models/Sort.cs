using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record Sort
{
    /// <summary>
    /// The name of the field on which to sort.
    /// </summary>
    [JsonPropertyName("FieldName")]
    public required FieldName FieldName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An ascending or descending sort.
    /// </summary>
    [JsonPropertyName("Order")]
    public required Order Order
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
