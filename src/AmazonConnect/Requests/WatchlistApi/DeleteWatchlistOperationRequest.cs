using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.WatchlistApi;

/// <summary>
/// The inputs of the DeleteWatchlist operation.
/// </summary>
public sealed record DeleteWatchlistOperationRequest
{
    public required XAmzTargetDeleteWatchlist XAmzTarget { get; init; }
}
