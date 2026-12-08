using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CreateWatchlistResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Watchlist")]
    public Watchlist? Watchlist { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
