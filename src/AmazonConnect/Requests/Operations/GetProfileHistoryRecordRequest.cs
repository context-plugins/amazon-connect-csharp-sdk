namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the GetProfileHistoryRecord operation.
/// </summary>
public sealed record GetProfileHistoryRecordRequest
{
    /// <summary>
    /// The unique name of the domain for which to return a profile history record.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The unique identifier of the profile for which to return a history record.
    /// </summary>
    public required string ProfileId { get; init; }

    /// <summary>
    /// The unique identifier of the profile history record to return.
    /// </summary>
    public required string Id { get; init; }
}
