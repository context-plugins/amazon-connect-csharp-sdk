using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.WatchlistApi;

/// <summary>
/// The inputs of the UpdateWatchlist operation.
/// </summary>
public sealed record UpdateWatchlistOperationRequest
{
    public required XAmzTargetUpdateWatchlist XAmzTarget { get; init; }
}
