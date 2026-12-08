using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DisassociateFraudsterRequest
{
    /// <summary>
    /// The identifier of the domain that contains the fraudster.
    /// </summary>
    [JsonPropertyName("DomainId")]
    public required string DomainId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the watchlist that you want to disassociate from the fraudster.
    /// </summary>
    [JsonPropertyName("WatchlistId")]
    public required string WatchlistId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the fraudster to be disassociated from the watchlist.
    /// </summary>
    [JsonPropertyName("FraudsterId")]
    public required string FraudsterId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
