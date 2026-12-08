using System.Collections.Generic;

namespace AmazonConnect.Requests.Tags;

/// <summary>
/// The inputs of the UntagResourceAmazonConnectServiceTagsApi operation.
/// </summary>
public sealed record UntagResourceAmazonConnectServiceTagsApiRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN)
    /// </summary>
    public required string Arn { get; init; }

    /// <summary>
    /// List of tag keys.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
