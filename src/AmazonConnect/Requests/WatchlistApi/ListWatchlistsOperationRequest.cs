using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.WatchlistApi;

/// <summary>
/// The inputs of the ListWatchlists operation.
/// </summary>
public sealed record ListWatchlistsOperationRequest
{
    public required XAmzTargetListWatchlists XAmzTarget { get; init; }
}
