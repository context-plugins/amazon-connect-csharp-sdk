using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record ProfileThreshold
{
    /// <summary>
    /// The value of the threshold.
    /// </summary>
    [JsonPropertyName("Value")]
    public required string Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The operator of the threshold.
    /// </summary>
    [JsonPropertyName("Operator")]
    public required Operator Operator
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
