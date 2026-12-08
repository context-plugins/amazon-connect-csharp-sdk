using AmazonConnect.Models;

namespace AmazonConnect.Requests.Tags;

/// <summary>
/// The inputs of the TagResource1 operation.
/// </summary>
public sealed record TagResource1Request
{
    public required string Arn { get; init; }

    public V2TagsRequest? Body { get; init; }
}
