using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record WatchlistDetails
{
    /// <summary>
    /// The identifier of the default watchlist.
    /// </summary>
    [JsonPropertyName("DefaultWatchlistId")]
    public required string DefaultWatchlistId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
