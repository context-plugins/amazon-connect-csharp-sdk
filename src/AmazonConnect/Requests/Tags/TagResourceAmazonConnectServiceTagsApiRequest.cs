using AmazonConnect.Models;

namespace AmazonConnect.Requests.Tags;

/// <summary>
/// The inputs of the TagResourceAmazonConnectServiceTagsApi operation.
/// </summary>
public sealed record TagResourceAmazonConnectServiceTagsApiRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN)
    /// </summary>
    public required string Arn { get; init; }

    public TagsRequestTagResource? Body { get; init; }
}
