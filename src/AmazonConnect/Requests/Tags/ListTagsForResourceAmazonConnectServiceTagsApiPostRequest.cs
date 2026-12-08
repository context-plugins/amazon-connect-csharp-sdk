using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResourceAmazonConnectServiceTagsApiPost operation.
/// </summary>
public sealed record ListTagsForResourceAmazonConnectServiceTagsApiPostRequest
{
    public required XAmzTargetAmazonConnectServiceTagsApi XAmzTarget { get; init; }
}
