using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CommunicationLimit
{
    /// <summary>
    /// Maximum number of contacts allowed for a given target within the given frequency.
    /// </summary>
    [JsonPropertyName("maxCountPerRecipient")]
    public required int MaxCountPerRecipient { get; init; }

    /// <summary>
    /// The number of days to consider with regards to this limit.
    /// </summary>
    [JsonPropertyName("frequency")]
    public required int Frequency { get; init; }

    [JsonPropertyName("unit")]
    public required string Unit
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
