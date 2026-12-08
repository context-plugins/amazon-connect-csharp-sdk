namespace AmazonConnect.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResourceAmazonConnectServiceTagsApi operation.
/// </summary>
public sealed record ListTagsForResourceAmazonConnectServiceTagsApiRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN)
    /// </summary>
    public required string Arn { get; init; }
}
