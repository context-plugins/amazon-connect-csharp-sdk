using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.WatchlistApi;

/// <summary>
/// The inputs of the DescribeWatchlist operation.
/// </summary>
public sealed record DescribeWatchlistOperationRequest
{
    public required XAmzTargetDescribeWatchlist XAmzTarget { get; init; }
}
