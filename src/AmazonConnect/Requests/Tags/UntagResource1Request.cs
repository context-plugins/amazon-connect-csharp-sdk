using System.Collections.Generic;

namespace AmazonConnect.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource1 operation.
/// </summary>
public sealed record UntagResource1Request
{
    public required string Arn { get; init; }

    public required IReadOnlyList<string> TagKeys { get; init; }
}
