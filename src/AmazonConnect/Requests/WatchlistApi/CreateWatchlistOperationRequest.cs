using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.WatchlistApi;

/// <summary>
/// The inputs of the CreateWatchlist operation.
/// </summary>
public sealed record CreateWatchlistOperationRequest
{
    public required XAmzTargetAmazonConnectServiceWatchlistApi XAmzTarget { get; init; }
}
