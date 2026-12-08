namespace AmazonConnect.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource1 operation.
/// </summary>
public sealed record ListTagsForResource1Request
{
    public required string Arn { get; init; }
}
