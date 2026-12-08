namespace AmazonConnect.Requests.Participant;

/// <summary>
/// The inputs of the DescribeView operation.
/// </summary>
public sealed record DescribeViewRequest
{
    /// <summary>
    /// An encrypted token originating from the interactive message of a ShowView block operation. Represents the desired view.
    /// </summary>
    public required string ViewToken { get; init; }

    /// <summary>
    /// The connection token.
    /// </summary>
    public required string XAmzBearer { get; init; }
}
